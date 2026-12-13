using CombatExtended.Framework.Data.Damage;
using Microsoft.Xna.Framework.Graphics;
using StardewValley.TokenizableStrings;

namespace CombatExtended.Framework.Core.Damage;

public class DamageType
{
    public string Type { get; set; }
    
    public string DisplayName { get; set; }
    
    public string Description { get; set; }
    
    public Color Color;

    public Texture2D Texture;

    public int SpriteIndex;
    
    
    public DamageType(string type, string displayName, string description, Color color, Texture2D texture, int spriteIndex)
    {
        Type = type;
        DisplayName = displayName;
        Description = description;
        Color = color;
        Texture = texture;
        SpriteIndex = spriteIndex;
    }

    public static DamageType Create(string type)
    {
        if (!DamageTypeDataAsset.Data.TryGetValue(type, out var data))
            throw new ArgumentException($"Unknown damage type: '{type}'.");
        return Create(type, data);
    }

    public static DamageType Create(string type, DamageTypeData data)
    {
        var color = SUtility.StringToColor(data.Color) ?? new Color(255, 130, 0);
        var displayName = TokenParser.ParseText(data.DisplayName);
        var description = TokenParser.ParseText(data.Description);
        var texture = Helper.GameContent.Load<Texture2D>(data.Texture);
        return new DamageType(type, displayName, description, color, texture, data.SpriteIndex);
    }
}
