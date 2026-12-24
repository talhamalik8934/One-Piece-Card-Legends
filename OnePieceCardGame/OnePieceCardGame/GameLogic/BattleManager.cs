using OnePieceCardGame.Models;

// BattleManager applies the battle rules to a Battle.
namespace OnePieceCardGame.GameLogic;

public class BattleManager
{
    private const int DefenceCost = 1;
    private const int DodgeChance = 30; // percent

    private readonly IRandomSource _random;

    public BattleManager(IRandomSource random)
    {
        _random = random;
    }

    public Battle StartBattle(CardDefinition playerCard, CardDefinition computerCard)
    {
        var player = new Fighter(playerCard);
        var computer = new Fighter(computerCard);

        // A coin flip decides who starts.
        var first = _random.Next(2) == 0 ? player : computer;

        return new Battle(player, computer, first);
    }

    public void PerformAttack(Battle battle, Attack attack, DefenceChoice choice)
    {
        CheckNotOver(battle);

        var attacker = battle.Attacker;
        var defender = battle.Defender;

        if (!attacker.Card.Attacks.Contains(attack))
        {
            throw new InvalidOperationException("This card doesn't have that attack.");
        }

        attacker.SpendEnergy(attack.EnergyCost);
        int damage = ApplyDefence(defender, attack.Damage, choice);
        defender.TakeDamage(damage);

        battle.Log.Add($"{attacker.Card.CharacterName} used {attack.Name}: {damage} damage.");

        if (defender.IsDefeated)
        {
            battle.Winner = attacker;
            battle.Log.Add($"{attacker.Card.CharacterName} wins!");
        }
        else
        {
            EndTurn(battle);
        }
    }

    // Used when the attacker can't afford any attack, or wants to save energy.
    public void Pass(Battle battle)
    {
        CheckNotOver(battle);
        battle.Log.Add($"{battle.Attacker.Card.CharacterName} waits.");
        EndTurn(battle);
    }

    private int ApplyDefence(Fighter defender, int damage, DefenceChoice choice)
    {
        // Without enough energy, the fighter can't defend or dodge.
        if (choice == DefenceChoice.None || defender.Energy < DefenceCost)
        {
            return damage;
        }

        defender.SpendEnergy(DefenceCost);

        if (choice == DefenceChoice.Defend)
        {
            return damage / 2;
        }

        // Dodge: either all of the damage is avoided or none of it.
        return _random.Next(100) < DodgeChance ? 0 : damage;
    }

    private void EndTurn(Battle battle)
    {
        // The fighter who just acted recharges, then the turn passes over.
        battle.Attacker.GainEnergy(Fighter.EnergyPerTurn);
        battle.Attacker = battle.Defender;
    }

    private void CheckNotOver(Battle battle)
    {
        if (battle.Winner != null)
        {
            throw new InvalidOperationException("The battle is already over.");
        }
    }
}