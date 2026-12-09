using CombatExtended.Framework.Data.Damage;
using CombatExtended.Framework.Util;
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
        Color? color = null;
        if (!data.Color.StartsWith("-1"))
        {
            color = Utility.GetColor(data.Color);
            if (color is null)
                Log.Warn($"Cannot parse color data for damage type {data.DisplayName}, defaulting to physical damage color.");
        }
        var parsedColor = color ?? new Color(byte.MaxValue, 130, 0);
        var displayName = TokenParser.ParseText(data.DisplayName);
        var description = TokenParser.ParseText(data.Description);
        var texture = Helper.GameContent.Load<Texture2D>(data.Texture);
        return new DamageType(type, displayName, description, parsedColor, texture, data.SpriteIndex);
    }
}
