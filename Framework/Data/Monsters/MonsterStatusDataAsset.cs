using CombatExtended.Framework.Util;
using Microsoft.Xna.Framework.Content;

namespace CombatExtended.Framework.Data.Monsters;

public class MonsterStatusData
{
    #nullable disable
    public string DisplayName;

    public string Description;
    
    public string Texture;
    
    public int SpriteIndex;
    #nullable restore
    
    [ContentSerializer(Optional = true)]
    public string? Condition;
    
    [ContentSerializer(Optional = true)] 
    public float DoEffectEverySec;

    [ContentSerializer(Optional = true)]
    public float DoAnimationEverySec;
    
    [ContentSerializer(Optional = true)] 
    public List<string>? AnimationTemporaryAnimatedSprites;
    
    [ContentSerializer(Optional = true)] 
    public List<string>? TemporaryAnimatedSprites;
    
    [ContentSerializer(Optional = true)] 
    public List<string>? ContextTags;
    
    [ContentSerializer(Optional = true)] 
    public MonsterStatusAttributesData? Attributes;
    
    [ContentSerializer(Optional = true)] 
    public MonsterStatusAttributesData? Effects;
}

public class MonsterStatusAttributesData : MonsterAttributesData { }

[DataAsset("MonsterConditions")]
public class MonsterStatusDataAsset : DataAsset<MonsterStatusData>
{
    private Dictionary<string, List<string>>? _contextTags;
    private Dictionary<string, List<string>> InstanceContextTags => _contextTags ??= Data
        .Where(entry => entry.Value.ContextTags != null)
        .ToDictionary(
            entry => entry.Key, 
            entry => entry.Value.ContextTags!);
    public static Dictionary<string, List<string>> ContextTags => ((MonsterStatusDataAsset)_instance).InstanceContextTags;
    
    private MonsterStatusDataAsset(string path) : base(path) {}
    
    public static void RegisterAsset(string path)
    {
        _instance = new MonsterStatusDataAsset(path);
        DataAsset<MonsterStatusData>.RegisterAsset();
    }
    
    public static bool Exists(string monsterConditionId)
    {
        return Data.ContainsKey(monsterConditionId);
    }

    public static bool HasContextTag(string abilityId, string tag)
    {
        return ContextTags.TryGetValue(abilityId, out var contextTags) && contextTags.Contains(tag);
    }
}