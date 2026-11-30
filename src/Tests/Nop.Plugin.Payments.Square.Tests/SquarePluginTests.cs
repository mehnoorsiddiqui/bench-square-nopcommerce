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
    public async Task SavedCards_FollowsTheCursorToTheLastPage()
    {
        var square = new StubSquare().RespondInOrder("GET /v2/cards",
            new ListCardsResponse { Cards = [new Card { Id = "ccof:1", CardBrand = CardBrand.Visa, Last4 = "1111" }], Cursor = "next" },
            new ListCardsResponse { Cards = [new Card { Id = "ccof:2", CardBrand = CardBrand.Jcb, Last4 = "3333" }] });

        var cards = await new SquareCardService(square).GetSavedCardsAsync("C1", 1);

        Assert.That(cards.Select(card => card.Id), Is.EqualTo(new[] { "ccof:1", "ccof:2" }));
        Assert.That(cards[1].Brand, Is.EqualTo("JCB"));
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
    public async Task RefundableBalance_RefundWithoutTenderStillReducesTheBalance()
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
    public async Task Capture_CompletesThePaymentOfEachTender()
    {
        var square = new StubSquare()
            .Respond("GET /v2/locations/L1/transactions/T1", new RetrieveTransactionResponse
            {
                Transaction = new Transaction { Id = "T1", Tenders = [new Tender { Id = "TND1", Type = TenderType.Card }] }
            })
            .Respond("POST /v2/payments/TND1/complete", new CompletePaymentResponse());

        await new LegacyTransactionService(square).CaptureAsync(new LegacyTransactionReference("L1", "T1"), 1);

        Assert.That(square.Calls, Contains.Item("POST /v2/payments/TND1/complete"));
    }

    [Test]
    public async Task Void_CancelsThePaymentOfEachTender()
    {
        var square = new StubSquare()
            .Respond("GET /v2/locations/L1/transactions/T1", new RetrieveTransactionResponse
            {
                Transaction = new Transaction { Id = "T1", Tenders = [new Tender { Id = "TND1", Type = TenderType.Card }] }
            })
            .Respond("POST /v2/payments/TND1/cancel", new CancelPaymentResponse());

        await new LegacyTransactionService(square).VoidAsync(new LegacyTransactionReference("L1", "T1"), 1);

        Assert.That(square.Calls, Contains.Item("POST /v2/payments/TND1/cancel"));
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
    public async Task MoveStock_CreatesStartsAndReceivesATransferOrder()
    {
        var square = new StubSquare()
            .Respond("POST /v2/transfer-orders", new CreateTransferOrderResponse
            {
                TransferOrder = new TransferOrder { Id = "TO1", Version = 1, Status = TransferOrderStatus.Draft }
            })
            .Respond("POST /v2/transfer-orders/TO1/start", new StartTransferOrderResponse
            {
                TransferOrder = new TransferOrder
                {
                    Id = "TO1",
                    Version = 2,
                    Status = TransferOrderStatus.Started,
                    LineItems = [new TransferOrderLine { Uid = "U1", ItemVariationId = "VAR1", QuantityOrdered = "3" }]
                }
            })
            .Respond("POST /v2/transfer-orders/TO1/receive", new ReceiveTransferOrderResponse
            {
                TransferOrder = new TransferOrder { Id = "TO1", Version = 3, Status = TransferOrderStatus.Completed }
            });

        var result = await new SquareInventoryService(square).MoveStockAsync("VAR1", "L1", "L2", 3, DateTime.UtcNow, 1);

        Assert.That(result, Is.EqualTo(new StockMoveResult("TO1", true)));
        var create = square.RequestBody<CreateTransferOrderRequest>("POST /v2/transfer-orders").TransferOrder;
        Assert.That(create.SourceLocationId, Is.EqualTo("L1"));
        Assert.That(create.DestinationLocationId, Is.EqualTo("L2"));
        Assert.That(create.LineItems!.Single().QuantityOrdered, Is.EqualTo("3"));
        var receipt = square.RequestBody<ReceiveTransferOrderRequest>("POST /v2/transfer-orders/TO1/receive").Receipt;
        Assert.That(receipt.LineItems!.Single().TransferOrderLineUid, Is.EqualTo("U1"));
        Assert.That(receipt.LineItems!.Single().QuantityReceived, Is.EqualTo("3"));
    }
}

[TestFixture]
public class SquareCatalogServiceTests
{
    [Test]
    public async Task UpsertProduct_SendsTheItemWithTypedValues()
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
        Assert.That(item.Type, Is.EqualTo(CatalogObjectType.Item));
        Assert.That(item.ItemData!.ProductType, Is.EqualTo(CatalogItemProductType.Regular));
        Assert.That(item.ItemData.Variations!.Single().ItemVariationData!.PricingType, Is.EqualTo(CatalogPricingType.FixedPricing));
        Assert.That(item.ItemData.Variations!.Single().ItemVariationData!.PriceMoney!.Currency, Is.EqualTo(Currency.Usd));
    }

    [Test]
    public void IdempotencyKey_StaysWithinSquaresLimit_AndIsStable()
    {
        var product = new CatalogProductInfo(5, new string('s', 100), new string('k', 400), "Lamp", new string('v', 100),
            1999, "USD", true, false, new DateTime(2026, 1, 1));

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
