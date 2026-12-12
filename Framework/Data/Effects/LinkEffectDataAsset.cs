using CombatExtended.Framework.Util;
using Microsoft.Xna.Framework.Content;

namespace CombatExtended.Framework.Data.Effects;

public class LinkEffectData
{
    #nullable disable
    public string Texture;

    public string Type;

    public List<int> Frames;
    #nullable restore

    [ContentSerializer(Optional = true)]
    public float Duration = -2;

    [ContentSerializer(Optional = true)] 
    public Rectangle Size = new (0, 0, 16, 16);

    [ContentSerializer(Optional = true)] 
    public float Scale = 4f;

    [ContentSerializer(Optional = true)]
    public LinkEffectTriggerData? TriggerData;
}

public class LinkEffectTriggerData
{
    [ContentSerializer(Optional = true)]
    public float DoMonsterTriggerEverySec = 0;

    [ContentSerializer(Optional = true)]
    public float DoMonsterTouchTriggerEverySec = 0;
}

[DataAsset("LinkEffects")]
public class LinkEffectDataAsset : DataAsset<LinkEffectData>
{
    private LinkEffectDataAsset(string path) : base(path) { }
    
    public static void RegisterAsset(string path)
    {
        _instance = new LinkEffectDataAsset(path);
        DataAsset<LinkEffectData>.RegisterAsset();
    }
}
