// Groups this file inside the "Models" folder/category of our game
// so other files know where to find it.
namespace OnePieceCardGame.Models;

// A blueprint representing a single attack that a character card can use.
// "public" means other files in the game are allowed to use this class.
public class Attack
{
    // Properties: these are the pieces of information every Attack stores.
    // "get" lets other code read the value; "set" lets other code change it.

    // Unique internal ID for the computer (e.g. "ATK_001") so no two attacks get mixed up.
    public string Id { get; set; }

    // The display name shown to the player (e.g. "Jet Pistol").
    public string Name { get; set; }

    // Short text explaining what the attack does.
    public string Description { get; set; }

    // How much HP this attack removes when it hits (whole number).
    public int Damage { get; set; }

    // How much energy the player must spend to use this attack.
    public int EnergyCost { get; set; }

    // The category of the attack (Physical, Ranged, Elemental, or Special).
    // Using the AttackType enum prevents typos.
    public AttackType Type { get; set; }

    // Constructor: a special setup method that runs automatically when you
    // create a new Attack with "new Attack(...)".
    // It forces you to provide all 6 values up front so no Attack is left incomplete.
    public Attack(string id, string name, string description, int damage, int energyCost, AttackType type)
    {
        // Left side (Capitalized) = this object's property.
        // Right side (lowercase)  = the value passed in when creating the Attack.
        Id = id;
        Name = name;
        Description = description;
        Damage = damage;
        EnergyCost = energyCost;
        Type = type;
    }
}

