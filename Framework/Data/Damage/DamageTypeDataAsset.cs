using CombatExtended.Framework.Util;
using StardewModdingAPI.Events;

namespace CombatExtended.Framework.Data.Damage;

#nullable disable
public class DamageTypeData : DisplayableDataModel
{

    public string Color;

}
#nullable restore

[DataAsset("DamageTypes")]
public class DamageTypeDataAsset : DataAsset<DamageTypeData>
{
    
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
}
