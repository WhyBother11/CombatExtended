using CombatExtended.Framework.Data.Misc;
using StardewValley.TokenizableStrings;

namespace CombatExtended.Framework.Core.Misc.Keywords;

public class Keyword
{
    public string Id { get; set; }
    
    public string DisplayName { get; set; }
    
    public string Description { get; set; }

    public Keyword(string id, string displayName, string description)
    {
        Id = id;
        DisplayName = displayName;
        Description = description;
    }

    public static Keyword Create(string id)
    {
        if (!KeywordDataAsset.Data.TryGetValue(id, out var data))
            throw new ArgumentException($"Unknown keyword ID: '{id}'.");
        return Create(id, data);
    }
    
    public static Keyword Create(string id, KeywordData data)
    {
        var displayName = TokenParser.ParseText(data.DisplayName);
        var description = TokenParser.ParseText(data.Description);
        return new Keyword(id, displayName, description);
    }
}
