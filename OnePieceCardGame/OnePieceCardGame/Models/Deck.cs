namespace OnePieceCardGame.Models;

public class Deck
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public List<string> CardIds { get; set; } = new();
}