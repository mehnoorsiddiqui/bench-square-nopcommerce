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

    /// <summary>
    /// Gets the Payments API identifiers of the tenders of a legacy transaction
    /// (a tender without a payment identifier is identified by its own identifier, which is its payment's)
    /// </summary>
    private async Task<IList<string>> GetPaymentIdsAsync(LegacyTransactionReference reference, int storeId)
    {
        var client = await _squareClientFactory.CreateAsync(storeId);
        var response = await client.Transactions.RetrieveTransaction(new RetrieveTransactionRequest
        {
            LocationId = reference.LocationId,
            TransactionId = reference.TransactionId
        }) ?? throw new NopException("No service response");

        SquareResponse.ThrowIfErrors(response.Errors);

        var transaction = response.Transaction ?? throw new NopException($"Transaction {reference.TransactionId} was not found");

        return (transaction.Tenders ?? [])
            .Select(tender => tender.PaymentId ?? tender.Id)
            .Where(id => !string.IsNullOrEmpty(id))
            .ToList();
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

        //the Transactions API no longer captures: each tender is a payment of the Payments API, which is completed instead
        var paymentIds = await GetPaymentIdsAsync(reference, storeId);
        if (!paymentIds.Any())
            throw new NopException($"Transaction {reference.TransactionId} has no tender to capture");

        var client = await _squareClientFactory.CreateAsync(storeId);
        foreach (var paymentId in paymentIds)
        {
            var response = await client.Payments.CompletePayment(new CompletePaymentOperationRequest
            {
                PaymentId = paymentId,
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

        //the Transactions API no longer voids: each tender is a payment of the Payments API, which is canceled instead
        var paymentIds = await GetPaymentIdsAsync(reference, storeId);
        if (!paymentIds.Any())
            throw new NopException($"Transaction {reference.TransactionId} has no tender to void");

        var client = await _squareClientFactory.CreateAsync(storeId);
        foreach (var paymentId in paymentIds)
        {
            var response = await client.Payments.CancelPayment(new CancelPaymentRequest { PaymentId = paymentId })
                ?? throw new NopException("No service response");

            SquareResponse.ThrowIfErrors(response.Errors);
        }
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

        var client = await _squareClientFactory.CreateAsync(storeId);
        var response = await client.Transactions.RetrieveTransaction(new RetrieveTransactionRequest
        {
            LocationId = reference.LocationId,
            TransactionId = reference.TransactionId
        }) ?? throw new NopException("No service response");

        SquareResponse.ThrowIfErrors(response.Errors);

        var transaction = response.Transaction ?? throw new NopException($"Transaction {reference.TransactionId} was not found");
        var refunds = transaction.Refunds ?? [];

        var tenders = transaction.Tenders ?? [];
        var activeRefunds = refunds.Where(IsActiveRefund).ToList();

        //a refund that names no tender still reduces what is left: it is charged against the tenders in order
        var unattributed = activeRefunds
            .Where(refund => string.IsNullOrEmpty(refund.TenderId) || tenders.All(tender => tender.Id != refund.TenderId))
            .Sum(refund => refund.AmountMoney.Amount ?? 0);

        var balances = new List<LegacyTenderBalance>();
        foreach (var tender in tenders)
        {
            var paid = tender.AmountMoney?.Amount ?? 0;
            var refunded = activeRefunds
                .Where(refund => refund.TenderId == tender.Id)
                .Sum(refund => refund.AmountMoney.Amount ?? 0);

            var charged = Math.Min(unattributed, Math.Max(paid - refunded, 0));
            unattributed -= charged;

            balances.Add(new LegacyTenderBalance(tender.Id, tender.AmountMoney?.Currency?.Value, paid, paid - refunded - charged));
        }

        return balances;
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
                AmountMoney = new Money { Amount = amount, Currency = SquareValues.ToCurrency(currency ?? tender.Currency) },
                Reason = $"nopCommerce refund of legacy transaction {reference.TransactionId}"
            }
        }) ?? throw new NopException("No service response");

        SquareResponse.ThrowIfErrors(response.Errors);

        return response.Refund?.Status;
    }

    #endregion
}
