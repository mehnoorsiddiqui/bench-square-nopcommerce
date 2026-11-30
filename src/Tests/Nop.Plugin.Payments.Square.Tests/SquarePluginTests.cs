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
    }

    [Test]
    public async Task SavedCards_BrandAddedInNewSdk_ShowsGenericCard()
    {
        var square = new StubSquare().Respond("GET /v2/cards", new ListCardsResponse
        {
            Cards = [new Card { Id = "ccof:3", CardBrand = CardBrand.Quicpay, Last4 = "0000", Enabled = true }]
        });

        var cards = await new SquareCardService(square).GetSavedCardsAsync("C1", 1);

        Assert.That(cards.Single().Brand, Is.EqualTo("Card"));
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
    public async Task RefundableBalance_SubtractsRefundsThatDoNotNameTheirTender()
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
                    new Refund { Id = "R1", LocationId = "L1", Reason = "damaged", Status = RefundStatus.Approved, AmountMoney = new Money { Amount = 2500, Currency = Currency.Usd } },
                    new Refund { Id = "R2", LocationId = "L1", TenderId = "TND1", Reason = "late", Status = RefundStatus.Pending, AmountMoney = new Money { Amount = 1000, Currency = Currency.Usd } }
                ]
            }
        });

        var balances = await new LegacyTransactionService(square).GetRefundableBalancesAsync(new LegacyTransactionReference("L1", "T1"), 1);

        Assert.That(balances.Single().Refundable, Is.EqualTo(6500));
    }

    [Test]
    public async Task RefundableBalance_RefundWithoutTender_CapsEveryTender()
    {
        var square = new StubSquare().Respond("GET /v2/locations/L1/transactions/T1", new RetrieveTransactionResponse
        {
            Transaction = new Transaction
            {
                Id = "T1",
                LocationId = "L1",
                Tenders =
                [
                    new Tender { Id = "TND1", Type = TenderType.Card, AmountMoney = new Money { Amount = 6000, Currency = Currency.Usd } },
                    new Tender { Id = "TND2", Type = TenderType.Card, AmountMoney = new Money { Amount = 4000, Currency = Currency.Usd } }
                ],
                Refunds = [new Refund { Id = "R1", LocationId = "L1", Reason = "damaged", Status = RefundStatus.Approved, AmountMoney = new Money { Amount = 7000, Currency = Currency.Usd } }]
            }
        });

        var balances = await new LegacyTransactionService(square).GetRefundableBalancesAsync(new LegacyTransactionReference("L1", "T1"), 1);

        Assert.That(balances.Select(balance => balance.Refundable), Is.EqualTo(new[] { 3000L, 3000L }));
    }

    [Test]
    public async Task Capture_CompletesThePaymentOfEachTender()
    {
        var square = new StubSquare()
            .Respond("GET /v2/locations/L1/transactions/T1", SingleTenderTransaction())
            .Respond("POST /v2/payments/TND1/complete", new CompletePaymentResponse());

        await new LegacyTransactionService(square).CaptureAsync(new LegacyTransactionReference("L1", "T1"), 1);

        Assert.That(square.Calls, Does.Contain("POST /v2/payments/TND1/complete"));
    }

    [Test]
    public async Task Void_CancelsThePaymentOfEachTender()
    {
        var square = new StubSquare()
            .Respond("GET /v2/locations/L1/transactions/T1", SingleTenderTransaction())
            .Respond("POST /v2/payments/TND1/cancel", new CancelPaymentResponse());

        await new LegacyTransactionService(square).VoidAsync(new LegacyTransactionReference("L1", "T1"), 1);

        Assert.That(square.Calls, Does.Contain("POST /v2/payments/TND1/cancel"));
    }

    private static RetrieveTransactionResponse SingleTenderTransaction() => new()
    {
        Transaction = new Transaction
        {
            Id = "T1",
            LocationId = "L1",
            Tenders = [new Tender { Id = "TND1", Type = TenderType.Card, AmountMoney = new Money { Amount = 10000, Currency = Currency.Usd } }]
        }
    };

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
    public async Task MoveStock_SendsAnAdjustmentBetweenLocationsAndReadsItBack()
    {
        var square = new StubSquare()
            .Respond("POST /v2/inventory/changes/batch-create", new BatchChangeInventoryResponse
            {
                Changes = [new InventoryChange { Type = InventoryChangeType.Adjustment, Adjustment = new InventoryAdjustment { Id = "ADJ1" } }]
            })
            .Respond("GET /v2/inventory/adjustments/ADJ1", new RetrieveInventoryAdjustmentResponse
            {
                Adjustment = new InventoryAdjustment { Id = "ADJ1", FromLocationId = "L1", ToLocationId = "L2", ToState = InventoryState.InTransit }
            });

        var result = await new SquareInventoryService(square).MoveStockAsync("VAR1", "L1", "L2", 3, new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), 1);

        Assert.That(result, Is.EqualTo(new StockMoveResult("ADJ1", false)));
        var change = square.RequestBody<BatchChangeInventoryRequest>("POST /v2/inventory/changes/batch-create").Changes!.Single();
        Assert.That(change.Type, Is.EqualTo(InventoryChangeType.Adjustment));
        Assert.That(change.Adjustment!.FromLocationId, Is.EqualTo("L1"));
        Assert.That(change.Adjustment.ToLocationId, Is.EqualTo("L2"));
        Assert.That(change.Adjustment.FromState, Is.EqualTo(InventoryState.InStock));
        Assert.That(change.Adjustment.ToState, Is.EqualTo(InventoryState.InStock));
        Assert.That(change.Adjustment.Quantity, Is.EqualTo("3"));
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
        Assert.That(item.ItemData!.Name, Is.EqualTo("Lamp"));
        Assert.That(item.ItemData.ProductType, Is.EqualTo(CatalogItemProductType.Regular));
        Assert.That(item.ItemData.Variations!.Single().ItemVariationData!.PricingType, Is.EqualTo(CatalogPricingType.FixedPricing));
    }

    [Test]
    public async Task UpsertProduct_UpdateKeepsWhatThePluginDoesNotManage()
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
                            new CatalogObject
                            {
                                Type = CatalogObjectType.ItemVariation,
                                Id = "VAR5",
                                ItemVariationData = new CatalogItemVariation { ItemId = "ITEM5", Name = "Regular", Sku = "SKU5", Upc = "012345678905" }
                            },
                            new CatalogObject
                            {
                                Type = CatalogObjectType.ItemVariation,
                                Id = "VAR6",
                                ItemVariationData = new CatalogItemVariation { ItemId = "ITEM5", Name = "Large" }
                            }
                        ]
                    }
                }
            })
            .Respond("POST /v2/catalog/object", new UpsertCatalogObjectResponse());

        var result = await new SquareCatalogService(square).UpsertProductAsync(new CatalogProductInfo(5, "Store", "SKU5", "Lamp", "Regular",
            2499, "USD", Published: true, IsDownload: false, UpdatedOnUtc: new DateTime(2026, 1, 2), ItemId: "ITEM5", VariationId: "VAR5"), 1);

        Assert.That(result, Is.EqualTo(new CatalogSyncResult("ITEM5", "VAR5")));
        var item = square.RequestBody<UpsertCatalogObjectRequest>("POST /v2/catalog/object").Object;
        Assert.That(item.Version, Is.EqualTo(7));
        Assert.That(item.ItemData!.Name, Is.EqualTo("Lamp"));
        Assert.That(item.ItemData.Description, Is.EqualTo("Set in the Square dashboard"));
        Assert.That(item.ItemData.Variations!.Select(v => v.Id), Is.EqualTo(new[] { "VAR5", "VAR6" }));
        var variation = item.ItemData.Variations![0].ItemVariationData!;
        Assert.That(variation.PriceMoney!.Amount, Is.EqualTo(2499));
        Assert.That(variation.Upc, Is.EqualTo("012345678905"));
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
