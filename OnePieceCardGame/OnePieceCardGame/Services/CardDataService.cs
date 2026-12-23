
using System.Text.Json;
using System.Text.Json.Serialization;
using OnePieceCardGame.Models;

namespace OnePieceCardGame.Services;

// Loads the card catalogue: every card that exists in the game.
public class CardDataService
{
    public List<CardDefinition> LoadCards(string filePath)
    {
        // Read the whole file. This throws an error if the file is missing.
        string json = File.ReadAllText(filePath);

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            // Lets the JSON use "Rare" instead of a number for enums.
            Converters = { new JsonStringEnumConverter() }
        };

        // Turn the JSON text into C# objects. Use an empty list if it is "null".
        var cards = JsonSerializer.Deserialize<List<CardDefinition>>(json, options) ?? new();

        // Two cards must never share an Id.
        var duplicate = cards.GroupBy(card => card.Id)
                             .FirstOrDefault(group => group.Count() > 1);

        if (duplicate != null)
        {
            throw new InvalidDataException($"Duplicate card Id: {duplicate.Key}");
        }

        return cards;
    }
}