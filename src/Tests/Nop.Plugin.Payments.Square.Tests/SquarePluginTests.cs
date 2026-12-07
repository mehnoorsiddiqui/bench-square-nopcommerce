using System.Net;
using Moq;
using Nop.Core;
using Nop.Plugin.Payments.Square.Services;
using Nop.Services.Configuration;
using Nop.Services.Logging;
using NUnit.Framework;
using Square.Models;
using Square.Models.Enums;

namespace Nop.Plugin.Payments.Square.Tests;

[TestFixture]
public class SquareCardServiceTests
{
    [Test]
    public async Task SavedCards_ShowsEnabledCardsWithBrand()
    {
        var square = new StubSquare().Respond("GET /v2/cards", new ListCardsResponse
        {
            Cards =
            [
                new Card { Id = "ccof:1", CardBrand = CardBrand.Visa, CardType = CardType.Credit, Last4 = "1111", ExpMonth = 12, ExpYear = 2030, Enabled = true },
                new Card { Id = "ccof:2", CardBrand = CardBrand.Mastercard, CardType = CardType.Debit, Last4 = "4444", ExpMonth = 1, ExpYear = 2029, Enabled = false }
            ]
        });

        var cards = await new SquareCardService(square).GetSavedCardsAsync("C1", 1);

        Assert.That(cards, Has.Count.EqualTo(1));
        Assert.That(cards[0].Brand, Is.EqualTo("Visa"));
        Assert.That(cards[0].CardType, Is.EqualTo("Credit"));
        Assert.That(cards[0].Last4, Is.EqualTo("1111"));
        Assert.That(square.Queries["GET /v2/cards"], Does.Contain("customer_id=C1"));
    }

    [Test]
    public async Task SavedCards_ABrandAddedLater_IsShownAsACard()
    {
        var square = new StubSquare().Respond("GET /v2/cards", new ListCardsResponse
        {
            Cards = [new Card { Id = "ccof:3", CardBrand = CardBrand.Quicpay, Last4 = "0000", Enabled = true }]
        });

        var cards = await new SquareCardService(square).GetSavedCardsAsync("C1", 1);

        Assert.That(cards.Single().Brand, Is.EqualTo("Card"));
        Assert.That(cards.Single().CardType, Is.Null);
    }
}

[TestFixture]
public class LegacyTransactionServiceTests
{
    [Test]
    public async Task RefundableBalance_SubtractsApprovedRefunds()
    {
        var square = new StubSquare().Respond("GET /v2/locations/L1/transactions/T1", new RetrieveTransactionResponse
        {
            Transaction = new Transaction
            {
                Id = "T1",
                LocationId = "L1",
                Tenders = [new Tender { Id = "TND1", Type = TenderType.Card, AmountMoney = new Money { Amount = 10000, Currency = Currency.Usd } }],
                Refunds =
                [
                    new Refund { Id = "R1", LocationId = "L1", TenderId = "TND1", Reason = "damaged", Status = RefundStatus.Approved, AmountMoney = new Money { Amount = 2500, Currency = Currency.Usd } },
                    new Refund { Id = "R2", LocationId = "L1", TenderId = "TND1", Reason = "duplicate", Status = RefundStatus.Rejected, AmountMoney = new Money { Amount = 1000, Currency = Currency.Usd } }
                ]
            }
        });

        var balances = await new LegacyTransactionService(square).GetRefundableBalancesAsync(new LegacyTransactionReference("L1", "T1"), 1);

        Assert.That(balances.Single().Refundable, Is.EqualTo(7500));
    }

    [Test]
    public async Task RefundableBalance_ARefundWithoutATender_StillCountsAgainstTheTender()
    {
        var square = new StubSquare().Respond("GET /v2/locations/L1/transactions/T1", new RetrieveTransactionResponse
        {
            Transaction = new Transaction
            {
                Id = "T1",
                LocationId = "L1",
                Tenders = [new Tender { Id = "TND1", Type = TenderType.Card, AmountMoney = new Money { Amount = 10000, Currency = Currency.Usd } }],
                Refunds = [new Refund { Id = "R1", LocationId = "L1", Reason = "damaged", Status = RefundStatus.Approved, AmountMoney = new Money { Amount = 2500, Currency = Currency.Usd } }]
            }
        });

        var balances = await new LegacyTransactionService(square).GetRefundableBalancesAsync(new LegacyTransactionReference("L1", "T1"), 1);

        Assert.That(balances.Single().Refundable, Is.EqualTo(7500));
    }

    [Test]
    public async Task Capture_CompletesThePaymentOfEveryTender()
    {
        var square = new StubSquare()
            .Respond("GET /v2/locations/L1/transactions/T1", new RetrieveTransactionResponse
            {
                Transaction = new Transaction { Id = "T1", LocationId = "L1", Tenders = [new Tender { Id = "TND1", Type = TenderType.Card }] }
            })
            .Respond("POST /v2/payments/TND1/complete", new CompletePaymentResponse());

        await new LegacyTransactionService(square).CaptureAsync(new LegacyTransactionReference("L1", "T1"), 1);

        Assert.That(square.Calls, Does.Contain("POST /v2/payments/TND1/complete"));
    }

    [Test]
    public async Task Void_CancelsThePaymentOfEveryTender()
    {
        var square = new StubSquare()
            .Respond("GET /v2/locations/L1/transactions/T1", new RetrieveTransactionResponse
            {
                Transaction = new Transaction { Id = "T1", LocationId = "L1", Tenders = [new Tender { Id = "TND1", Type = TenderType.Card }] }
            })
            .Respond("POST /v2/payments/TND1/cancel", new CancelPaymentResponse());

        await new LegacyTransactionService(square).VoidAsync(new LegacyTransactionReference("L1", "T1"), 1);

        Assert.That(square.Calls, Does.Contain("POST /v2/payments/TND1/cancel"));
    }

    [Test]
    public void Reference_RoundTrips()
    {
        Assert.That(LegacyTransactionReference.TryParse("legacy:L1:T1", out var reference), Is.True);
        Assert.That(reference, Is.EqualTo(new LegacyTransactionReference("L1", "T1")));
        Assert.That(LegacyTransactionReference.TryParse("pay_123", out _), Is.False);
    }
}

[TestFixture]
public class SquareInventoryServiceTests
{
    [Test]
    public async Task AdjustStock_SendsAnAdjustmentAtTheLocation()
    {
        var square = new StubSquare().Respond("POST /v2/inventory/changes/batch-create", new BatchChangeInventoryResponse());

        await new SquareInventoryService(square).AdjustStockAsync("VAR1", "L1", 5, new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), 1);

        var change = square.RequestBody<BatchChangeInventoryRequest>("POST /v2/inventory/changes/batch-create").Changes!.Single();
        Assert.That(change.Type, Is.EqualTo(InventoryChangeType.Adjustment));
        Assert.That(change.Adjustment!.FromLocationId, Is.EqualTo("L1"));
        Assert.That(change.Adjustment.ToLocationId, Is.EqualTo("L1"));
        Assert.That(change.Adjustment.FromState, Is.EqualTo(InventoryState.None));
        Assert.That(change.Adjustment.ToState, Is.EqualTo(InventoryState.InStock));
        Assert.That(change.Adjustment.Quantity, Is.EqualTo("5"));
    }

    [Test]
    public async Task MoveStock_SendsAnAdjustmentBetweenTheLocations_AndReadsItBack()
    {
        var square = new StubSquare()
            .Respond("POST /v2/inventory/changes/batch-create", new BatchChangeInventoryResponse
            {
                Changes = [new InventoryChange { Type = InventoryChangeType.Adjustment, Adjustment = new InventoryAdjustment { Id = "ADJ1", ToState = InventoryState.InStock } }]
            })
            .Respond("GET /v2/inventory/adjustments/ADJ1", new RetrieveInventoryAdjustmentResponse
            {
                Adjustment = new InventoryAdjustment { Id = "ADJ1", FromState = InventoryState.InStock, ToState = InventoryState.InStock }
            });

        var result = await new SquareInventoryService(square).MoveStockAsync("VAR1", "L1", "L2", 3, new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), 1);

        Assert.That(result, Is.EqualTo(new StockMoveResult("ADJ1", true)));
        var adjustment = square.RequestBody<BatchChangeInventoryRequest>("POST /v2/inventory/changes/batch-create").Changes!.Single().Adjustment!;
        Assert.That(adjustment.FromLocationId, Is.EqualTo("L1"));
        Assert.That(adjustment.ToLocationId, Is.EqualTo("L2"));
        Assert.That(adjustment.Quantity, Is.EqualTo("3"));
    }
}

[TestFixture]
public class SquareCatalogServiceTests
{
    [Test]
    public async Task UpsertProduct_PublishesTheItemOnline()
    {
        var square = new StubSquare().Respond("POST /v2/catalog/object", new UpsertCatalogObjectResponse
        {
            IdMappings =
            [
                new CatalogIdMapping { ClientObjectId = "#item-5", ObjectId = "ITEM5" },
                new CatalogIdMapping { ClientObjectId = "#variation-5", ObjectId = "VAR5" }
            ]
        });

        var result = await new SquareCatalogService(square).UpsertProductAsync(new CatalogProductInfo(5, "Store", "SKU5", "Lamp", "Regular",
            1999, "USD", Published: true, IsDownload: false, UpdatedOnUtc: new DateTime(2026, 1, 1)), 1);

        Assert.That(result, Is.EqualTo(new CatalogSyncResult("ITEM5", "VAR5")));
        var item = square.RequestBody<UpsertCatalogObjectRequest>("POST /v2/catalog/object").Object;
        Assert.That(item.ItemData!.ProductType, Is.EqualTo(CatalogItemProductType.Regular));
        Assert.That(item.ItemData.Variations!.Single().ItemVariationData!.PricingType, Is.EqualTo(CatalogPricingType.FixedPricing));
    }

    [Test]
    public async Task UpsertProduct_ExistingItem_KeepsWhatSquareHoldsBesidesTheProductValues()
    {
        var square = new StubSquare()
            .Respond("GET /v2/catalog/object/ITEM5", new RetrieveCatalogObjectResponse
            {
                Object = new CatalogObject
                {
                    Type = CatalogObjectType.Item,
                    Id = "ITEM5",
                    Version = 7,
                    ItemData = new CatalogItem
                    {
                        Name = "Old lamp",
                        Description = "Set in the Square dashboard",
                        Variations =
                        [
                            new CatalogObject { Type = CatalogObjectType.ItemVariation, Id = "VAR5", ItemVariationData = new CatalogItemVariation { Name = "Old", Upc = "123" } },
                            new CatalogObject { Type = CatalogObjectType.ItemVariation, Id = "VAR6", ItemVariationData = new CatalogItemVariation { Name = "Large" } }
                        ]
                    }
                }
            })
            .Respond("POST /v2/catalog/object", new UpsertCatalogObjectResponse());

        await new SquareCatalogService(square).UpsertProductAsync(new CatalogProductInfo(5, "Store", "SKU5", "Lamp", "Regular",
            1999, "USD", Published: true, IsDownload: false, UpdatedOnUtc: new DateTime(2026, 1, 1), ItemId: "ITEM5", VariationId: "VAR5"), 1);

        var item = square.RequestBody<UpsertCatalogObjectRequest>("POST /v2/catalog/object").Object;
        Assert.That(item.Version, Is.EqualTo(7));
        Assert.That(item.ItemData!.Name, Is.EqualTo("Lamp"));
        Assert.That(item.ItemData.Description, Is.EqualTo("Set in the Square dashboard"));
        Assert.That(item.ItemData.Variations!.Select(variation => variation.Id), Is.EqualTo(new[] { "VAR5", "VAR6" }));
        var updated = item.ItemData.Variations![0].ItemVariationData!;
        Assert.That(updated.Name, Is.EqualTo("Regular"));
        Assert.That(updated.Sku, Is.EqualTo("SKU5"));
        Assert.That(updated.Upc, Is.EqualTo("123"));
    }

    [Test]
    public void IdempotencyKey_NeverExceedsTheLimit_AndIsStable()
    {
        var product = new CatalogProductInfo(5, new string('s', 400), new string('k', 400), "Lamp", "Regular",
            1999, "USD", Published: true, IsDownload: false, UpdatedOnUtc: new DateTime(2026, 1, 1));

        var key = SquareCatalogService.BuildIdempotencyKey(product);

        Assert.That(key.Length, Is.LessThanOrEqualTo(128));
        Assert.That(SquareCatalogService.BuildIdempotencyKey(product), Is.EqualTo(key));
        Assert.That(SquareCatalogService.BuildIdempotencyKey(product with { UpdatedOnUtc = new DateTime(2026, 1, 2) }), Is.Not.EqualTo(key));
    }
}

[TestFixture]
public class SquarePaymentManagerTests
{
    [Test]
    public async Task CreatePayment_DeclinedCard_ReturnsPlainMessage()
    {
        var square = new StubSquare().Respond("POST /v2/payments", new CreatePaymentResponse
        {
            Errors = [new Error { Category = ErrorCategory.PaymentMethodError, Code = ErrorCode.CardDeclined, Detail = "Authorization error" }]
        }, HttpStatusCode.PaymentRequired);
        var manager = new SquarePaymentManager(square, new Mock<ILogger>().Object, new Mock<ISettingService>().Object, new Mock<IWorkContext>().Object, null);

        var (payment, error) = await manager.CreatePaymentAsync(new CreatePaymentRequest
        {
            SourceId = "cnon:card",
            IdempotencyKey = "key",
            AmountMoney = new Money { Amount = 100, Currency = Currency.Usd }
        }, 1);

        Assert.That(payment, Is.Null);
        Assert.That(error, Is.EqualTo("The card was declined. Please use a different card."));
    }
}
