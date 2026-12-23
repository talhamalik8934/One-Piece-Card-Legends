

// Groups this file inside the "Models" folder/category of our game
// so other files know where to find it.
namespace OnePieceCardGame.Models;

// A blueprint representing a special ability on a character card.
// "public" means other files in the game are allowed to use this class.
public class Ability
{
    // Properties: these are the pieces of information every Ability stores.
    // "get" lets other code read the value; "set" lets other code change it.

    // Unique internal ID for the computer (e.g. "ABL_001") so no two abilities get mixed up.
    public string Id { get; set; }

    // The display name shown to the player (e.g. "Gear 2").
    public string Name { get; set; }

    // Short text explaining what the ability does.
    public string Description { get; set; }

    // How much energy the player must spend to use this ability (0 if it's free/passive).
    public int EnergyCost { get; set; }

    // How the ability works (Passive, Active, Defensive, or Special).
    // Using the AbilityType enum prevents typos.
    public AbilityType Type { get; set; }

    // Constructor: a special setup method that runs automatically when you
    // create a new Ability with "new Ability(...)".
    // It forces you to provide all 5 values up front so no Ability is left incomplete.
    public Ability(string id, string name, string description, int energyCost, AbilityType type)
    {
        // Left side (Capitalized) = this object's property.
        // Right side (lowercase)  = the value passed in when creating the Ability.
        Id = id;
        Name = name;
        Description = description;
        EnergyCost = energyCost;
        Type = type;
    }
}
