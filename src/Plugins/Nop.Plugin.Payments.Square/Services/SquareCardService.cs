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
    /// The most pages of cards read for one customer (Square returns at most 25 cards per page)
    /// </summary>
    private const int MaxCardPages = 40;

    private static SavedCardInfo ToSavedCard(Card card)
    {
        var brand = card.CardBrand switch
        {
            var b when b == CardBrand.Visa => "Visa",
            var b when b == CardBrand.Mastercard => "Mastercard",
            var b when b == CardBrand.AmericanExpress => "American Express",
            var b when b == CardBrand.Discover => "Discover",
            var b when b == CardBrand.DiscoverDiners => "Diners Club",
            var b when b == CardBrand.Jcb => "JCB",
            var b when b == CardBrand.ChinaUnionpay => "UnionPay",
            var b when b == CardBrand.SquareGiftCard => "Square Gift Card",
            var b when b == CardBrand.Interac => "Interac",
            var b when b == CardBrand.Eftpos => "EFTPOS",
            _ => "Card"
        };

        var cardType = card.CardType switch
        {
            var t when t == CardType.Credit => "Credit",
            var t when t == CardType.Debit => "Debit",
            _ => null
        };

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

        //the cards on file of a customer are listed by the Cards API (the customer profile no longer carries them)
        var client = await _squareClientFactory.CreateAsync(storeId);
        var cards = new List<Card>();
        string cursor = null;
        for (var page = 0; ; page++)
        {
            if (page >= MaxCardPages)
                throw new NopException($"Square returned more than {MaxCardPages} pages of cards for customer {squareCustomerId}");

            var response = await client.Cards.ListCards(new ListCardsRequest { CustomerId = squareCustomerId, Cursor = cursor })
                ?? throw new NopException("No service response");

            SquareResponse.ThrowIfErrors(response.Errors);

            cards.AddRange(response.Cards ?? []);

            //no cursor means the last page
            if (string.IsNullOrEmpty(response.Cursor))
                break;

            //a cursor that does not advance would never end, and stopping there would hide cards
            if (response.Cursor == cursor)
                throw new NopException($"Square did not advance the card list of customer {squareCustomerId}");

            cursor = response.Cursor;
        }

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
