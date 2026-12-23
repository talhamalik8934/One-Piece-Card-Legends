using OnePieceCardGame.Models;
using OnePieceCardGame.Services;

namespace OnePieceCardGame.Tests;

public class CardDataServiceTests
{
    // One small card, written the same way as in cards.json.
    private const string CardJson = """
        { "Id": "TEST_001", "CharacterName": "Test Fighter", "Form": "Base",
          "ArtworkPath": "test.png", "MaxHP": 150, "Rarity": "Epic" }
        """;

    [Fact]
    public void LoadCards_ReadsCardFromFile()
    {
        // Arrange: a temporary file, so the test doesn't depend on your real data.
        string path = Path.GetTempFileName();
        File.WriteAllText(path, $"[{CardJson}]");

        // Act
        var cards = new CardDataService().LoadCards(path);

        // Assert
        var card = Assert.Single(cards);
        Assert.Equal("TEST_001", card.Id);
        Assert.Equal(Rarity.Epic, card.Rarity);

        File.Delete(path);
    }

    [Fact]
    public void LoadCards_ThrowsOnDuplicateIds()
    {
        // Arrange: the same card twice.
        string path = Path.GetTempFileName();
        File.WriteAllText(path, $"[{CardJson},{CardJson}]");

        // Act and Assert
        Assert.Throws<InvalidDataException>(() => new CardDataService().LoadCards(path));

        File.Delete(path);
    }
}