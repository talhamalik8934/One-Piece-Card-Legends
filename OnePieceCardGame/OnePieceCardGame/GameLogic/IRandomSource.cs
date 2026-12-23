// IRandomSource is anything that can give the game a random number.
namespace OnePieceCardGame.GameLogic;

public interface IRandomSource
{
    // Returns a number from 0 up to, but not including, maxExclusive.
    int Next(int maxExclusive);
}