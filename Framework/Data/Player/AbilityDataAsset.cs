using CombatExtended.Framework.Util;
using Microsoft.Xna.Framework.Content;

namespace CombatExtended.Framework.Data.Player;

#pragma warning disable CS8618
public class AbilityData : KeywordDisplayableDataModel
{
    
    #nullable disable
    public string Type;

    public float Cooldown;
    #nullable restore
    
    [ContentSerializer(Optional = true)] 
    public string? HighlightRangeId;

    [ContentSerializer(Optional = true)] 
    public string? UseActionCondition;

    [ContentSerializer(Optional = true)] 
    public List<string>? ActionsOnUse;

    [ContentSerializer(Optional = true)]
    public string? CooldownEndActionCondition;
    
    [ContentSerializer(Optional = true)] 
    public List<string>? ActionsOnCooldownEnd;

    [ContentSerializer(Optional = true)] 
    public AbilityContinuousData? ContinuousAbilityData;
    
    [ContentSerializer(Optional = true)]
    public AbilityThrowData? ThrowAbilityData;
    
    [ContentSerializer(Optional = true)]
    public AbilityToggleableData? ToggleableAbilityData;
    
    [ContentSerializer(Optional = true)]
    public List<string>? ContextTags;
    
    public class AbilityContinuousData
    {
        public float Duration;
        
        [ContentSerializer(Optional = true)]
        public bool AttachedToWeapon = false;

        [ContentSerializer(Optional = true)]
        public int DoEffectEverySec = 0;

        [ContentSerializer(Optional = true)] 
        public string? EndActionCondition;
    
        [ContentSerializer(Optional = true)]
        public List<string>? ActionsOnEnd;
    
        [ContentSerializer(Optional = true)] 
        public string? TriggerActionCondition;
    
        [ContentSerializer(Optional = true)]
        public List<string>? ActionsOnTrigger;
    }
    
    public class AbilityThrowData
    {
        public string ProjectileId;
        
        [ContentSerializer(Optional = true)] 
        public bool Returnable = false;
    
        [ContentSerializer(Optional = true)] 
        public bool ReturnOnWarp = true;

        [ContentSerializer(Optional = true)] 
        public float? Angle;
    }
    
    public class AbilityToggleableData
    {
        public bool IsEnabled;
    }
}

[DataAsset("Abilities")]
public class AbilityDataAsset : DataAsset<AbilityData>
{
    private AbilityDataAsset(string path) : base(path) {}

    public static void RegisterAsset(string path)
    {
        _instance = new AbilityDataAsset(path);
        DataAsset<AbilityData>.RegisterAsset();
    }
    
    private Dictionary<string, List<string>>? _contextTags;
    private Dictionary<string, List<string>> InstanceContextTags => _contextTags ??= Data
        .Where(entry => entry.Value.ContextTags != null)
        .ToDictionary(
            entry => entry.Key, 
            entry => entry.Value.ContextTags!);

    public static Dictionary<string, List<string>> ContextTags => ((AbilityDataAsset)_instance).InstanceContextTags;
    
    public static bool Exists(string abilityId)
    {
        return Data.ContainsKey(abilityId);
    }

    public static bool HasContextTag(string abilityId, string tag)
    {
        return ContextTags.TryGetValue(abilityId, out var contextTags) && contextTags.Contains(tag);
    }

    protected override void OnInvalidated()
    {
        base.OnInvalidated();
        _contextTags = null;
    }
}
