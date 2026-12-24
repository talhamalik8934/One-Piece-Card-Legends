using OnePieceCardGame.Models;

// ComputerPlayer chooses what the computer's fighter does.
namespace OnePieceCardGame.GameLogic;

public class ComputerPlayer
{
    private readonly IRandomSource _random;

    public ComputerPlayer(IRandomSource random)
    {
        _random = random;
    }

    // Returns null if no attack is affordable, which means the computer should pass.
    public Attack? ChooseAttack(Fighter fighter)
    {
        return fighter.Card.Attacks
            .Where(attack => attack.EnergyCost <= fighter.Energy)
            .OrderByDescending(attack => attack.Damage)
            .FirstOrDefault();
    }

    // Picks None, Defend or Dodge (values 0, 1 and 2).
    public DefenceChoice ChooseDefence() => (DefenceChoice)_random.Next(3);
}