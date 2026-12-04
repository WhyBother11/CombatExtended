using CombatExtended.Framework.Util;

namespace CombatExtended.Framework.TriggersActionsGSQ.Util;

public static class ModDataKeys
{
    public static readonly string IsCritItemKey = "Damage_IsCrit".PrependId();
    public static readonly string DamageItemKey = "Damage_Amount".PrependId();
    public static string DamageByTypeItemKeyFactory(string damageType) => $"Damage_Type_{damageType}";
}
