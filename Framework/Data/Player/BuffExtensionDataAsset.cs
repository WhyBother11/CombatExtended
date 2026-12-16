using CombatExtended.Framework.Util;
using Microsoft.Xna.Framework.Content;
using StardewValley.GameData.Buffs;

namespace CombatExtended.Framework.Data.Player;

public class BuffExtensionData
{

    [ContentSerializer(Optional = true)] 
    public BuffExtensionStackableData? StackableData;

    [ContentSerializer(Optional = true)] 
    public ExtraBuffAttributesData? ExtraAttributes;
    
    [ContentSerializer(Optional = true)]
    public float DoAnimationEverySec = 0;

    [ContentSerializer(Optional = true)] 
    public List<string>? AnimationTemporaryAnimatedSprites;

    [ContentSerializer(Optional = true)] 
    public List<string>? TemporaryAnimatedSprites;

    [ContentSerializer(Optional = true)] 
    public float DoTriggerEverySec = 0;

    [ContentSerializer(Optional = true)] 
    public List<string>? ActionsOnTrigger;

    [ContentSerializer(Optional = true)] 
    public int MaxTriggerAmount = -2;
}

public class BuffExtensionStackableData
{
    public int MaxStacks;
    
    [ContentSerializer(Optional = true)]
    public bool IndependentStacks = false;

    [ContentSerializer(Optional = true)] 
    public BuffAttributesData? AttributesPerStack;

    [ContentSerializer(Optional = true)] 
    public ExtraBuffAttributesData? ExtraAttributesPerStack;
}

[DataAsset("BuffExtensionData")]
public class BuffExtensionDataAsset : DataAsset<BuffExtensionData>
{
    private BuffExtensionDataAsset(string path) : base(path) {}
    
    public static void RegisterAsset(string path)
    {
        _instance = new BuffExtensionDataAsset(path);
        DataAsset<BuffExtensionData>.RegisterAsset();
    }
}
