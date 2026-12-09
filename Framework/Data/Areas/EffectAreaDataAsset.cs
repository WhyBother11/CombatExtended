using CombatExtended.Framework.Data.Effects;
using CombatExtended.Framework.Util;
using Microsoft.Xna.Framework.Content;

namespace CombatExtended.Framework.Data.Areas;

public class EffectAreaData
{
    #nullable disable
    public int Duration;

    public string RangeId;
    #nullable restore

    [ContentSerializer(Optional = true)]
    public Dictionary<string, CombatTemporaryAnimatedSpriteData>? Tiles;
    
    [ContentSerializer(Optional = true)]
    public int DoEffectEverySec = 0;

    [ContentSerializer(Optional = true)]
    public List<string> MonsterStatuses = new ();
}

[DataAsset("EffectAreas")]
public class EffectAreaDataAsset : DataAsset<EffectAreaData>
{
    private EffectAreaDataAsset(string path) : base(path) { }
    
    public static void RegisterAsset(string path)
    {
        _instance = new EffectAreaDataAsset(path);
        DataAsset<EffectAreaData>.RegisterAsset();
    }
}
