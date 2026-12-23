using OnePieceCardGame.GameLogic;

// CollectionManagerTests checks adding cards and counting duplicates.
namespace OnePieceCardGame.Tests;

public class CollectionManagerTests
{
    [Fact]
    public void AddCard_NewCard_HasQuantityOne()
    {
        var collection = new CollectionManager();

        collection.AddCard("TEST_001");

        Assert.Equal(1, collection.GetQuantity("TEST_001"));
    }

    [Fact]
    public void AddCard_Duplicate_RaisesQuantity()
    {
        var collection = new CollectionManager();

        collection.AddCard("TEST_001");
        collection.AddCard("TEST_001");

        // Still one entry, but with two copies.
        Assert.Single(collection.GetAll());
        Assert.Equal(2, collection.GetQuantity("TEST_001"));
    }

    [Fact]
    public void GetQuantity_UnknownCard_ReturnsZero()
    {
        var collection = new CollectionManager();

        Assert.Equal(0, collection.GetQuantity("MISSING"));
    }
}