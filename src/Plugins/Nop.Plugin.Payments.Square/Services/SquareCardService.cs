using Nop.Core;
using Square.Models;
using Square.Models.Enums;
using Square.Requests.Cards;

namespace Nop.Plugin.Payments.Square.Services;

/// <summary>
/// A card a customer saved on file, as shown in the store
/// </summary>
/// <param name="Id">Square card identifier</param>
/// <param name="Brand">Display name of the card brand</param>
/// <param name="CardType">Display name of the card type (credit, debit); null when Square does not know it</param>
/// <param name="Last4">Last four digits of the card number</param>
/// <param name="ExpMonth">Expiration month</param>
/// <param name="ExpYear">Expiration year</param>
public record SavedCardInfo(string Id, string Brand, string CardType, string Last4, long? ExpMonth, long? ExpYear);

/// <summary>
/// Reads and removes the cards customers saved on file
/// </summary>
public class SquareCardService
{
    #region Fields

    private readonly ISquareClientFactory _squareClientFactory;

    #endregion

    #region Ctor

    public SquareCardService(ISquareClientFactory squareClientFactory)
    {
        _squareClientFactory = squareClientFactory;
    }

    #endregion

    #region Utilities

    /// <summary>
    /// Upper bound on ListCards pages read for one customer (25 cards per page)
    /// </summary>
    private const int MaxCardPages = 40;

    private static string GetBrandName(CardBrand brand)
    {
        if (brand == CardBrand.Visa)
            return "Visa";
        if (brand == CardBrand.Mastercard)
            return "Mastercard";
        if (brand == CardBrand.AmericanExpress)
            return "American Express";
        if (brand == CardBrand.Discover)
            return "Discover";
        if (brand == CardBrand.DiscoverDiners)
            return "Diners Club";
        if (brand == CardBrand.Jcb)
            return "JCB";
        if (brand == CardBrand.ChinaUnionpay)
            return "UnionPay";
        if (brand == CardBrand.SquareGiftCard)
            return "Square Gift Card";
        if (brand == CardBrand.Interac)
            return "Interac";
        if (brand == CardBrand.Eftpos)
            return "EFTPOS";

        return "Card";
    }

    private static string GetCardTypeName(CardType cardType)
    {
        if (cardType == CardType.Credit)
            return "Credit";
        if (cardType == CardType.Debit)
            return "Debit";

        return null;
    }

    private static SavedCardInfo ToSavedCard(Card card)
    {
        var brand = card.CardBrand is { } cardBrand ? GetBrandName(cardBrand) : "Card";
        var cardType = card.CardType is { } type ? GetCardTypeName(type) : null;

        return new SavedCardInfo(card.Id, brand, cardType, card.Last4, card.ExpMonth, card.ExpYear);
    }

    #endregion

    #region Methods

    /// <summary>
    /// Gets the enabled cards a customer saved on file
    /// </summary>
    /// <param name="squareCustomerId">Square customer identifier</param>
    /// <param name="storeId">Store identifier</param>
    /// <returns>The asynchronous task whose result contains the saved cards</returns>
    public async Task<IList<SavedCardInfo>> GetSavedCardsAsync(string squareCustomerId, int storeId)
    {
        if (string.IsNullOrEmpty(squareCustomerId))
            return new List<SavedCardInfo>();

        //cards on file are listed by the Cards API (Customer.Cards is gone); it returns at most 25 cards per page
        var client = await _squareClientFactory.CreateAsync(storeId);
        var cards = new List<Card>();
        string cursor = null;
        var pages = 0;
        do
        {
            if (++pages > MaxCardPages)
                throw new NopException($"Square returned more than {MaxCardPages} pages of cards for customer {squareCustomerId}");

            var response = await client.Cards.ListCards(new ListCardsRequest { CustomerId = squareCustomerId, Cursor = cursor })
                ?? throw new NopException("No service response");

            SquareResponse.ThrowIfErrors(response.Errors);

            cards.AddRange(response.Cards ?? []);

            //a cursor that does not advance would repeat the same page forever
            if (!string.IsNullOrEmpty(response.Cursor) && response.Cursor == cursor)
                throw new NopException($"Square repeated the card list cursor for customer {squareCustomerId}");

            cursor = response.Cursor;
        }
        while (!string.IsNullOrEmpty(cursor));

        return cards
            .Where(card => card.Enabled != false)
            .Select(ToSavedCard)
            .ToList();
    }

    /// <summary>
    /// Disables (removes) a card the customer saved on file
    /// </summary>
    /// <param name="squareCustomerId">Square customer identifier</param>
    /// <param name="cardId">Square card identifier</param>
    /// <param name="storeId">Store identifier</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public async Task DisableCardAsync(string squareCustomerId, string cardId, int storeId)
    {
        //a customer may only remove their own cards
        var cards = await GetSavedCardsAsync(squareCustomerId, storeId);
        if (!cards.Any(card => card.Id == cardId))
            throw new NopException("The card is not saved for this customer");

        var client = await _squareClientFactory.CreateAsync(storeId);
        var response = await client.Cards.DisableCard(new DisableCardRequest { CardId = cardId })
            ?? throw new NopException("No service response");

        SquareResponse.ThrowIfErrors(response.Errors);
    }

    #endregion
}
