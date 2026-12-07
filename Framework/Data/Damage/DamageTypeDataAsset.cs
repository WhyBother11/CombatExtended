using CombatExtended.Framework.Util;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI.Events;
using Utility = CombatExtended.Framework.Util.Utility;

namespace CombatExtended.Framework.Data.Damage;

#nullable disable
public class DamageTypeData
{

    public string DisplayName;

    public string Color;

    public string Texture;

    public int SpriteIndex;

}
#nullable restore

[DataAsset("DamageTypes")]
public class DamageTypeDataAsset : DataAsset<DamageTypeData>
{
    
    private Dictionary<string, Color>? _damageTypeColors;
    private Dictionary<string, Color> InstanceDamageTypeColors => 
        _damageTypeColors ??= Data.ToDictionary(
            entry => entry.Key,
            entry => GetColor(entry.Value));
    public static Dictionary<string, Color> DamageTypeColors =>
        ((DamageTypeDataAsset)_instance).InstanceDamageTypeColors;
    
    private Dictionary<string, Texture2D>? _textures;
    private Dictionary<string, Texture2D> InstanceTextures => 
        _textures ??= Data.ToDictionary(
            entry => entry.Key,
            entry => Helper.GameContent.Load<Texture2D>(entry.Value.Texture));
    public static Dictionary<string, Texture2D> Textures =>
        ((DamageTypeDataAsset)_instance).InstanceTextures;
    
    private DamageTypeDataAsset(string path) : base(path) {}
    
    public static void RegisterAsset(string path)
    {
        _instance = new DamageTypeDataAsset(path);
        DataAsset<DamageTypeData>.RegisterAsset();
    }
    
    public static bool Exists(string damageTypeId)
    {
        return Data.ContainsKey(damageTypeId);
    }

    protected override void Load(AssetRequestedEventArgs e)
    {
        e.LoadFromModFile<Dictionary<string, DamageTypeData>>("assets/damage_types.json", AssetLoadPriority.Exclusive);
    }

    protected override void OnInvalidated()
    {
        base.OnInvalidated();
        _damageTypeColors = null;
        _textures = null;
    }

    private static Color GetColor(DamageTypeData data)
    {
        Color? color = null;
        if (!data.Color.StartsWith("-1"))
        {
            color = Utility.GetColor(data.Color);
            if (color is null)
                Log.Warn($"Cannot parse color data for damage type {data.DisplayName}, defaulting to physical damage color.");
        }
        return color ?? new Color(byte.MaxValue, 130, 0);
    }
}
