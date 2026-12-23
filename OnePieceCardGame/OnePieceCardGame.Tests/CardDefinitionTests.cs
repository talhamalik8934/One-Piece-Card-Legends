using OnePieceCardGame.Models;

namespace OnePieceCardGame.Tests;

public class CardDefinitionTests
{
// Checks that a new card saves its given values and starts with an empty Attacks list
    [Fact]
    public void Constructor_SetsValues_AndStartsWithNoAttacks()
    {
        // Arrange and Act: create a test card
        var card = new CardDefinition("TEST_001", "Test Fighter", "Base",
            "Assets/Cards/test.png", 150, Rarity.Epic);

        // Assert: verify the saved values and that Attacks is empty (not null)
        Assert.Equal("TEST_001", card.Id);
        Assert.Equal(150, card.MaxHP);
        Assert.Equal(Rarity.Epic, card.Rarity);
        Assert.Empty(card.Attacks);
    }

    // Checks that an Attack can be added to a card's Attacks list
    [Fact]
    public void Attacks_CanBeAdded()
    {
        // Arrange: create a card and an attack
        var card = new CardDefinition("TEST_001", "Test Fighter", "Base",
            "Assets/Cards/test.png", 150, Rarity.Epic);
        var punch = new Attack("TEST_PUNCH", "Test Punch", "A simple punch.",
            40, 1, AttackType.Physical);

        // Act: add the attack to the card
        card.Attacks.Add(punch);

        // Assert: verify there is exactly 1 attack and its damage is 40
        var attack = Assert.Single(card.Attacks);
        Assert.Equal(40, attack.Damage);
    }
}