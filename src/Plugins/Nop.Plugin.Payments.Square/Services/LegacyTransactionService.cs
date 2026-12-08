using System.Diagnostics.CodeAnalysis;
using Nop.Core;
using Square.Models;
using Square.Models.Enums;
using Square.Requests.Payments;
using Square.Requests.Refunds;
using Square.Requests.Transactions;

namespace Nop.Plugin.Payments.Square.Services;

/// <summary>
/// Reference to a payment taken with Square's legacy Transactions API (Charge endpoint).
/// Orders paid before the plugin moved to the Payments API store it as "legacy:{locationId}:{transactionId}"
/// in their authorization/capture transaction identifier.
/// </summary>
/// <param name="LocationId">Square location the transaction belongs to</param>
/// <param name="TransactionId">Square transaction identifier</param>
public record LegacyTransactionReference(string LocationId, string TransactionId)
{
    /// <summary>
    /// Prefix of a stored legacy transaction reference
    /// </summary>
    public const string Prefix = "legacy:";

    /// <summary>
    /// Parses a stored transaction identifier
    /// </summary>
    /// <param name="value">Stored transaction identifier</param>
    /// <param name="reference">The legacy reference, when the identifier is one</param>
    /// <returns>True when the identifier is a legacy transaction reference</returns>
    public static bool TryParse(string value, [NotNullWhen(true)] out LegacyTransactionReference reference)
    {
        reference = null;
        if (string.IsNullOrEmpty(value) || !value.StartsWith(Prefix, StringComparison.Ordinal))
            return false;

        var parts = value[Prefix.Length..].Split(':');
        if (parts.Length != 2 || parts.Any(string.IsNullOrEmpty))
            return false;

        reference = new LegacyTransactionReference(parts[0], parts[1]);
        return true;
    }

    public override string ToString() => $"{Prefix}{LocationId}:{TransactionId}";
}

/// <summary>
/// What is left to refund on one tender of a legacy transaction
/// </summary>
/// <param name="TenderId">Tender identifier</param>
/// <param name="Currency">Currency of the tender</param>
/// <param name="Paid">Amount paid with the tender, in the smallest currency unit</param>
/// <param name="Refundable">Amount that can still be refunded, in the smallest currency unit</param>
public record LegacyTenderBalance(string TenderId, string Currency, long Paid, long Refundable);

/// <summary>
/// Captures, voids and refunds orders paid with Square's legacy Transactions API
/// </summary>
public class LegacyTransactionService
{
    #region Fields

    private readonly ISquareClientFactory _squareClientFactory;

    #endregion

    #region Ctor

    public LegacyTransactionService(ISquareClientFactory squareClientFactory)
    {
        _squareClientFactory = squareClientFactory;
    }

    #endregion

    #region Utilities

    /// <summary>
    /// Whether a refund counts against the tender (pending or approved; rejected and failed refunds returned nothing)
    /// </summary>
    private static bool IsActiveRefund(Refund refund)
    {
        return refund.Status == RefundStatus.Pending || refund.Status == RefundStatus.Approved;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Captures a legacy transaction created with delayed capture
    /// </summary>
    /// <param name="reference">Legacy transaction reference</param>
    /// <param name="storeId">Store identifier</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public async Task CaptureAsync(LegacyTransactionReference reference, int storeId)
    {
        ArgumentNullException.ThrowIfNull(reference);

        //the legacy capture endpoint is gone: a tender's identifier is the identifier of its payment in the
        //Payments API, so each payment of the transaction is completed there
        var client = await _squareClientFactory.CreateAsync(storeId);
        foreach (var tender in await GetTendersAsync(reference, storeId))
        {
            var response = await client.Payments.CompletePayment(new CompletePaymentOperationRequest
            {
                PaymentId = tender.Id,
                Body = new CompletePaymentRequest()
            }) ?? throw new NopException("No service response");

            SquareResponse.ThrowIfErrors(response.Errors);
        }
    }

    /// <summary>
    /// Voids a legacy transaction created with delayed capture
    /// </summary>
    /// <param name="reference">Legacy transaction reference</param>
    /// <param name="storeId">Store identifier</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public async Task VoidAsync(LegacyTransactionReference reference, int storeId)
    {
        ArgumentNullException.ThrowIfNull(reference);

        //the legacy void endpoint is gone: each payment of the transaction is canceled in the Payments API
        var client = await _squareClientFactory.CreateAsync(storeId);
        foreach (var tender in await GetTendersAsync(reference, storeId))
        {
            var response = await client.Payments.CancelPayment(new CancelPaymentRequest { PaymentId = tender.Id })
                ?? throw new NopException("No service response");

            SquareResponse.ThrowIfErrors(response.Errors);
        }
    }

    private async Task<IReadOnlyList<Tender>> GetTendersAsync(LegacyTransactionReference reference, int storeId)
    {
        var transaction = await RetrieveTransactionAsync(reference, storeId);

        return transaction.Tenders is { Count: > 0 } tenders
            ? tenders
            : throw new NopException($"Transaction {reference.TransactionId} has no tenders");
    }

    private async Task<Transaction> RetrieveTransactionAsync(LegacyTransactionReference reference, int storeId)
    {
        var client = await _squareClientFactory.CreateAsync(storeId);
        var response = await client.Transactions.RetrieveTransaction(new RetrieveTransactionRequest
        {
            LocationId = reference.LocationId,
            TransactionId = reference.TransactionId
        }) ?? throw new NopException("No service response");

        SquareResponse.ThrowIfErrors(response.Errors);

        return response.Transaction ?? throw new NopException($"Transaction {reference.TransactionId} was not found");
    }

    /// <summary>
    /// Gets what can still be refunded on each tender of a legacy transaction
    /// </summary>
    /// <param name="reference">Legacy transaction reference</param>
    /// <param name="storeId">Store identifier</param>
    /// <returns>The asynchronous task whose result contains the balance of each tender</returns>
    public async Task<IList<LegacyTenderBalance>> GetRefundableBalancesAsync(LegacyTransactionReference reference, int storeId)
    {
        ArgumentNullException.ThrowIfNull(reference);

        var transaction = await RetrieveTransactionAsync(reference, storeId);
        var tenders = transaction.Tenders ?? [];
        var refunds = transaction.Refunds ?? [];

        //a refund without a tender can only be attributed when the transaction has a single tender
        if (tenders.Count > 1 && refunds.Any(refund => refund.TenderId == null && IsActiveRefund(refund)))
            throw new NopException($"A refund of transaction {reference.TransactionId} does not name its tender, so the refundable amount of each tender cannot be told");

        return tenders
            .Select(tender =>
            {
                var paid = tender.AmountMoney?.Amount ?? 0;
                var refunded = refunds
                    .Where(refund => (refund.TenderId == tender.Id || refund.TenderId == null) && IsActiveRefund(refund))
                    .Sum(refund => refund.AmountMoney.Amount ?? 0);

                return new LegacyTenderBalance(tender.Id, tender.AmountMoney?.Currency?.Value, paid, paid - refunded);
            })
            .ToList();
    }

    /// <summary>
    /// Refunds part or all of a legacy transaction
    /// </summary>
    /// <param name="reference">Legacy transaction reference</param>
    /// <param name="amount">Amount to refund, in the smallest currency unit</param>
    /// <param name="currency">Currency code</param>
    /// <param name="storeId">Store identifier</param>
    /// <returns>The asynchronous task whose result contains the refund status reported by Square</returns>
    public async Task<string> RefundAsync(LegacyTransactionReference reference, long amount, string currency, int storeId)
    {
        ArgumentNullException.ThrowIfNull(reference);
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "The refund amount must be positive");

        //never refund more than is left on the tender
        var balances = await GetRefundableBalancesAsync(reference, storeId);
        var tender = balances.FirstOrDefault(balance => balance.Refundable >= amount)
            ?? throw new NopException($"The refund exceeds the refundable amount of transaction {reference.TransactionId} ({balances.Sum(balance => balance.Refundable)})");

        //a legacy tender's identifier is the identifier of its payment in the Payments API
        var client = await _squareClientFactory.CreateAsync(storeId);
        var response = await client.Refunds.RefundPayment(new RefundPaymentOperationRequest
        {
            Body = new RefundPaymentRequest
            {
                IdempotencyKey = Guid.NewGuid().ToString(),
                PaymentId = tender.TenderId,
                AmountMoney = new Money { Amount = amount, Currency = SquareCurrency.Resolve(currency ?? tender.Currency) },
                Reason = $"nopCommerce refund of legacy transaction {reference.TransactionId}"
            }
        }) ?? throw new NopException("No service response");

        SquareResponse.ThrowIfErrors(response.Errors);

        return response.Refund?.Status;
    }

    #endregion
}
