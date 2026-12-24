using OnePieceCardGame.Models;

namespace OnePieceCardGame.GameLogic;

// Figter is one card in battle. 
public class Fighter
{
    // Sets the starting values.
    public const int StartingEnergy = 3;
    public const int EnergyPerTurn = 3;
    public const int MaxEnergy = 10;


    public CardDefinition Card { get; }
    public int CurrentHP { get; private set; }
    public int Energy { get; private set; }
    public bool IsDefeated => CurrentHP == 0;

    public Fighter(CardDefinition card)
    {
        Card= card;
        CurrentHP= card.MaxHP;
        Energy= StartingEnergy;

    }

     // HP never goes below zero.
    public void TakeDamage(int damage) => CurrentHP = Math.Max(0, CurrentHP - damage);

    // Energy never goes above the maximum.
    public void GainEnergy(int amount) => Energy = Math.Min(MaxEnergy, Energy + amount);

    public void SpendEnergy(int amount)
    {
        if (amount > Energy)
        {
            throw new InvalidOperationException("Not enough energy.");
        }

        Energy -= amount;
    }
}