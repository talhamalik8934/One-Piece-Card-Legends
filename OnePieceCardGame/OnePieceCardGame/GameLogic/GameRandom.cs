// GameRandom gives real random numbers during a game.
namespace OnePieceCardGame.GameLogic;

public class GameRandom : IRandomSource
{
    private readonly Random _random = new();

    public int Next(int maxExclusive) => _random.Next(maxExclusive);
}