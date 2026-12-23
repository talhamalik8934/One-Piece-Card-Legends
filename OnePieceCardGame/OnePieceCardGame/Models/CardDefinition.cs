namespace OnePieceCardGame.Models;

public class CardDefinition
{
    public string Id { get; set; }
    public string CharacterName { get; set; }
    public string Form { get; set; }
    public string ArtworkPath { get; set; }
    public int MaxHP { get; set; }
    public Rarity Rarity { get; set; }
    public List<Attack> Attacks { get; set; } = new();
    public List<Ability> Abilities { get; set; } = new();

    public CardDefinition(string id, string characterName, string form, string artworkPath, int maxHP, Rarity rarity)
    {
        Id = id;
        CharacterName = characterName;
        Form = form;
        ArtworkPath = artworkPath;
        MaxHP = maxHP;
        Rarity = rarity;
    }
}