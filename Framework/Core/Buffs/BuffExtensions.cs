using CombatExtended.Framework.Data;
using StardewValley;
using StardewValley.GameData.Buffs;

namespace CombatExtended.Framework.Core.Buffs;

public static class BuffExtensions
{
    public static void AddExtraBuffEffects(this Buff buff, ExtraBuffAttributesData data)
    {
        BuffExtensionEnabler.AddArmourClass(buff, (int) data.ArmorClass);
        BuffExtensionEnabler.AddFlatCritChance(buff, data.FlatCriticalChance);
        BuffExtensionEnabler.AddFlatCritMult(buff, data.FlatCriticalMultiplier);
    }

    public static void ForEachBuffAttribute(this BuffAttributesData data, Action<BuffType, float> action)
    {
        action(BuffType.Attack, data.Attack);
        action(BuffType.AttackMultiplier, data.AttackMultiplier);
        action(BuffType.CombatLevel, data.CombatLevel);
        action(BuffType.CriticalChanceMultiplier, data.CriticalChanceMultiplier);
        action(BuffType.CriticalPowerMultiplier, data.CriticalPowerMultiplier);
        action(BuffType.Defense, data.Defense);
        action(BuffType.FarmingLevel, data.FarmingLevel);
        action(BuffType.FishingLevel, data.FishingLevel);
        action(BuffType.Immunity, data.Immunity);
        action(BuffType.KnockbackMultiplier, data.KnockbackMultiplier);
        action(BuffType.LuckLevel, data.LuckLevel);
        action(BuffType.MagneticRadius, data.MagneticRadius);
        action(BuffType.MaxStamina, data.MaxStamina);
        action(BuffType.MiningLevel, data.MiningLevel);
        action(BuffType.Speed, data.Speed);
        action(BuffType.WeaponPrecisionMultiplier, data.WeaponPrecisionMultiplier);
        action(BuffType.WeaponSpeedMultiplier, data.WeaponSpeedMultiplier);
    }

    public static void ForEachBuffAttribute(this ExtraBuffAttributesData data, Action<BuffType, float> action)
    {
        action(BuffType.ArmourClass, data.ArmorClass);
        action(BuffType.FlatCritChanceMultiplier, data.FlatCriticalChance);
        action(BuffType.FlatCritPowerMultiplier, data.FlatCriticalMultiplier);
    }
}
