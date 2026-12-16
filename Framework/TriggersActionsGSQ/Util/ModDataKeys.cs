using CombatExtended.Framework.Core.Monsters.Stats;
using CombatExtended.Framework.Util;

namespace CombatExtended.Framework.TriggersActionsGSQ.Util;

public static class ModDataKeys
{
    public static readonly string IsCritItemKey = "Damage_IsCrit".PrependId();
    public static readonly string DamageItemKey = "Damage_Amount".PrependId();
    public static string DamageByTypeItemKeyFactory(string damageType) => $"Damage_Type_{damageType}";
    
    public static readonly string MonsterNameItemKey = "Monster_Name".PrependId();
    public static readonly string MonsterTagsItemKey = "Monster_Tags".PrependId();
    public static readonly string MonsterBuffsItemKey = "Monster_Buffs".PrependId();
    public static readonly string MonsterBuffStacksItemKey = "Monster_Buffs_Stacks".PrependId();
    public static readonly string MonsterStatusesItemKey = "Monster_Statuses".PrependId();
    public static readonly string MonsterResistancesItemKey = "Monster_Resistances".PrependId();
    public static string MonsterStatItemKeyFactory(MonsterStatType statType) => $"Monster_Stat_{statType}".PrependId();

    public static readonly string ProjectileIdItemKey = "Projectile_Id".PrependId();
    public static readonly string ProjectilePiercesItemKey = "Projectile_Pierces".PrependId();
    public static readonly string ProjectileBouncesItemKey = "Projectile_Bounces".PrependId();
}
