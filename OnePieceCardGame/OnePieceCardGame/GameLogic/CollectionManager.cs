using OnePieceCardGame.Models;

// CollectionManager keeps track of the cards the player owns. A duplicate card

// raises the quantity instead of adding the card a second time.
namespace OnePieceCardGame.GameLogic;

public class CollectionManager
{
    private readonly List<OwnedCard> _cards;

    // Start with an empty collection.
    public CollectionManager() : this(new List<OwnedCard>()) { }

    // Start with cards that already exist, for example from a save file.
    public CollectionManager(List<OwnedCard> cards)
    {
        _cards = cards;
    }

    public void AddCard(string cardId)
    {
        // Look for a card with the same Id. The result is null if there is none.
        var owned = _cards.FirstOrDefault(card => card.CardId == cardId);

        if (owned == null)
        {
            _cards.Add(new OwnedCard { CardId = cardId, Quantity = 1 });
        }
        else
        {
            owned.Quantity++;
        }
    }

    // Returns 0 if the player doesn't own the card.
    public int GetQuantity(string cardId)
    {
        return _cards.FirstOrDefault(card => card.CardId == cardId)?.Quantity ?? 0;
    }

    // Read-only, so other classes can't add or remove cards directly.
    public IReadOnlyList<OwnedCard> GetAll() => _cards;
}