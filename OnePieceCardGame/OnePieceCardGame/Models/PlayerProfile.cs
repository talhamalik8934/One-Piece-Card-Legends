namespace OnePieceCardGame.Models;

public class PlayerProfile
{
    public string Name { get; set; } = "";
    public int Coins { get; set; }
    public int Level { get; set; } = 1;
    public int Experience { get; set; }
}