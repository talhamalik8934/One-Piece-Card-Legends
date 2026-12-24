using OnePieceCardGame.GameLogic;
using OnePieceCardGame.Models;

// BattleManagerTests checks damage, energy, defence and winning.
namespace OnePieceCardGame.Tests;

public class BattleManagerTests
{
    // Returns the numbers we give it, in order.
    private class FakeRandom : IRandomSource
    {
        private readonly Queue<int> _values;
        public FakeRandom(params int[] values) => _values = new Queue<int>(values);
        public int Next(int maxExclusive) => _values.Dequeue();
    }

    private static CardDefinition MakeCard(int hp = 150, int damage = 40, int cost = 2)
    {
        var card = new CardDefinition("TEST", "Test Fighter", "Base", "test.png", hp, Rarity.Common);
        card.Attacks.Add(new Attack("HIT", "Hit", "A test hit.", damage, cost, AttackType.Physical));
        return card;
    }

    // Starts a battle and attacks once. The first random 0 makes the player start.
    private static Battle AttackOnce(DefenceChoice choice, CardDefinition card, params int[] rolls)
    {
        var manager = new BattleManager(new FakeRandom(new[] { 0 }.Concat(rolls).ToArray()));
        var battle = manager.StartBattle(card, MakeCard());
        manager.PerformAttack(battle, card.Attacks[0], choice);
        return battle;
    }

    [Fact]
    public void Attack_ReducesHpAndUsesEnergy()
    {
        var battle = AttackOnce(DefenceChoice.None, MakeCard());

        Assert.Equal(110, battle.Computer.CurrentHP);
        Assert.Equal(4, battle.Player.Energy); // 3 - 2 + 3
    }

    [Fact]
    public void Defend_HalvesDamageAndCostsEnergy()
    {
        var battle = AttackOnce(DefenceChoice.Defend, MakeCard());

        Assert.Equal(130, battle.Computer.CurrentHP);
        Assert.Equal(2, battle.Computer.Energy);
    }

    [Theory]
    [InlineData(29, 150)] // dodge works
    [InlineData(30, 110)] // dodge fails
    public void Dodge_DependsOnRandomRoll(int roll, int expectedHp)
    {
        var battle = AttackOnce(DefenceChoice.Dodge, MakeCard(), roll);

        Assert.Equal(expectedHp, battle.Computer.CurrentHP);
    }

    [Fact]
    public void Attack_WithoutEnoughEnergy_Throws()
    {
        Assert.Throws<InvalidOperationException>(
            () => AttackOnce(DefenceChoice.None, MakeCard(cost: 5)));
    }

    [Fact]
    public void Attack_ThatEmptiesHp_SetsWinner()
    {
        var battle = AttackOnce(DefenceChoice.None, MakeCard(damage: 500));

        Assert.Equal(0, battle.Computer.CurrentHP);
        Assert.Same(battle.Player, battle.Winner);
    }
}