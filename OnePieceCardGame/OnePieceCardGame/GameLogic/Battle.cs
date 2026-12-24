namespace OnePieceCardGame.GameLogic;

// Battle stores the current state of one match.

public class Battle
{
    public Fighter Player {get;}
    public Fighter Computer {get;}
    public Fighter Attacker {get; set;}
    public Fighter? Winner {get; set;} // Null while battle is running.
    public List<string> Log { get; } = new();

     // The defender is whoever isn't attacking.
    public Fighter Defender => Attacker == Player ? Computer : Player;

    public Battle (Fighter player, Fighter computer, Fighter firstAttacker)
    {
        Player=player;
        Computer=computer;
        Attacker= firstAttacker;
    }
}