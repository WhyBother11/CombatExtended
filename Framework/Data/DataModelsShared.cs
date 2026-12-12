using Microsoft.Xna.Framework.Content;
using StardewValley.GameData.Buffs;

namespace CombatExtended.Framework.Data;

public class DisplayableDataModel
{
    #nullable disable
    public string DisplayName;

    public string Description;

    public string Texture;
    
    public int SpriteIndex;
    #nullable restore
}

public class KeywordDisplayableDataModel : DisplayableDataModel
{
    [ContentSerializer(Optional = true)]
    public List<string> Keywords = new ();
}

public class MonsterAttributesData
{
    [ContentSerializer(Optional = true)]
    public float? Attack;

    [ContentSerializer(Optional = true)] 
    public float? Resilience;

    [ContentSerializer(Optional = true)] 
    public float? Health;

    [ContentSerializer(Optional = true)] 
    public float? MaxHealth;

    [ContentSerializer(Optional = true)] 
    public float? MissChance;

    [ContentSerializer(Optional = true)] 
    public float? StunTime;
    
    [ContentSerializer(Optional = true)] 
    public float? ArmorClass;

    [ContentSerializer(Optional = true)] 
    public float? Speed;
    
    [ContentSerializer(Optional = true)] 
    public float? Weight;
    
    [ContentSerializer(Optional = true)] 
    public float? HitMissRate;

    [ContentSerializer(Optional = true)] 
    public List<DamageAttributesData>? DamageData;

    [ContentSerializer(Optional = true)] 
    public List<ResistanceAttributesData>? ResistanceData;
    
    public class ResistanceAttributesData
    {
        #nullable disable
        public string Id;
        
        public string DamageType;

        public float Delta;
        #nullable restore
    }
    
    public class DamageAttributesData
    {
        #nullable disable
        public string Id;
        
        public string DamageType;

        public string Damage;
        #nullable restore

        [ContentSerializer(Optional = true)] 
        public string? MaxDamage;
    }
}

public class WearableExtensionData
{
    [ContentSerializer(Optional = true)] 
    public BuffAttributesData? BuffAttributes;
    
    [ContentSerializer(Optional = true)]
    public ExtraBuffAttributesData? ExtraBuffAttributes;
    
    [ContentSerializer(Optional = true)] 
    public List<string> ActionsOnEquip = new ();
    
    [ContentSerializer(Optional = true)] 
    public List<string> ActionsOnUnequip = new ();

    [ContentSerializer(Optional = true)] 
    public List<string> ActionsOnDayStart = new ();
    
    [ContentSerializer(Optional = true)] 
    public List<string> ActionsOnDayEnd = new ();
}

public class ExtraBuffAttributesData
{
    [ContentSerializer(Optional = true)] 
    public float ArmorClass = 0;

    [ContentSerializer(Optional = true)] 
    public float FlatCriticalChance = 0;
    
    [ContentSerializer(Optional = true)] 
    public float FlatCriticalMultiplier = 0;
}
