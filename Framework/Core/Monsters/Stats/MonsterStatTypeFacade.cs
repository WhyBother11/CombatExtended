using CombatExtended.Framework.Data.Monsters;
using CombatExtended.Framework.Util;
using StardewValley.Monsters;

namespace CombatExtended.Framework.Core.Monsters.Stats;

public static class MonsterStatTypeFacade
{

    public static void ForEach(Action<MonsterStatType> action)
    {
        action(MonsterStatType.Attack);
        action(MonsterStatType.Resilience);
        action(MonsterStatType.Health);
        action(MonsterStatType.MaxHealth);
        action(MonsterStatType.MissChance);
        action(MonsterStatType.StunTime);
        action(MonsterStatType.Speed);
        action(MonsterStatType.ArmorClass);
        action(MonsterStatType.Weight);
        action(MonsterStatType.HitMissRate);
    }

    public static bool IsExtra(this MonsterStatType statType) => statType is MonsterStatType.ArmorClass or 
        MonsterStatType.HitMissRate or MonsterStatType.Weight;

    public static object? GetValue(Monster monster, MonsterStatType statType)
    {
        object? result = statType switch
        {
            MonsterStatType.Attack => monster.DamageToFarmer,
            MonsterStatType.Resilience => monster.resilience.Value,
            MonsterStatType.Health => monster.Health,
            MonsterStatType.MaxHealth => monster.MaxHealth,
            MonsterStatType.MissChance => Math.Clamp(
                MonsterStats.MissChanceWithArmourClassDelta(monster, -monster.GetArmourClass()), 0f, 1f),
            MonsterStatType.StunTime => monster.stunTime.Value,
            MonsterStatType.Speed => monster.Speed + monster.addedSpeed,
            MonsterStatType.ArmorClass => monster.GetArmourClass(),
            MonsterStatType.Weight => monster.GetWeight(),
            MonsterStatType.HitMissRate => monster.GetHitMissRate(),
            _ => null
        };
        return result;
    }

    public static string? GetStatString(Monster monster, MonsterStatType statType)
    {
        var statTranslationKey = statType switch
        {
            MonsterStatType.Attack => "attack",
            MonsterStatType.Resilience => "resilience",
            MonsterStatType.Health => "hp",
            MonsterStatType.MaxHealth => "max-hp",
            MonsterStatType.MissChance => "miss-chance",
            MonsterStatType.StunTime => "stun-time",
            MonsterStatType.Speed => "speed",
            MonsterStatType.ArmorClass => "armor-class",
            MonsterStatType.Weight => "weight",
            MonsterStatType.HitMissRate => "hit-miss-rate",
            _ => null
        };
        var statValue = GetValue(monster, statType);
        if (statTranslationKey is null || statValue is null) return null;
        statValue = statType switch
        {
            MonsterStatType.MissChance or MonsterStatType.HitMissRate => (float)statValue * 100,
            MonsterStatType.StunTime => ((int)statValue).MillisToSec(),
            _ => statValue
        };
        var statValueStr = statValue is float statValueFloat
            ? statValueFloat.ToString("0.##")
            : statValue.ToString();
        return string.Format(Helper.Translation.Get($"string.mi-menu.stats.{statTranslationKey}"), statValueStr);
    }
    
    /// <summary>
    /// Check if <see cref="MonsterExtensionDataAsset"/> contains given <paramref name="statType"/> value for <paramref name="monsterName"/>
    /// </summary>
    /// <param name="statType">The <see cref="MonsterStatType"/>.</param>
    /// <param name="monsterName">The name of monster that should be checked for defined monster stat.</param>
    /// <returns>Whether given <paramref name="statType"/> is defined for <paramref name="monsterName"/>.</returns>
    /// <exception cref="ArgumentException">Unknown <paramref name="statType"/>.</exception>
    public static bool Defined(this MonsterStatType statType, string monsterName)
    {
        return statType switch
        {
            MonsterStatType.ArmorClass => MonsterExtensionDataAsset.Data[monsterName].ExtraArmorClass is not null,
            MonsterStatType.Weight => MonsterExtensionDataAsset.Data[monsterName].ExtraWeight is not null,
            MonsterStatType.HitMissRate => MonsterExtensionDataAsset.Data[monsterName].ExtraHitMissRate is not null,
            _ => throw new ArgumentException($"Unsupported stat type: {statType.ToString()}.")
        };
    }

    /// <summary>
    /// Get stat value for <paramref name="statType"/> and <paramref name="monsterName"/>, assuming it is defined for
    /// given monster name.
    /// </summary>
    /// <param name="statType">The <see cref="MonsterStatType"/>.</param>
    /// <param name="monsterName">The name of monster whose monster stat to get.</param>
    /// <returns>The stat value.</returns>
    /// <exception cref="ArgumentException">Unknown <paramref name="statType"/>.</exception>
    public static object GetDataValue(this MonsterStatType statType, string monsterName)
    {
        switch (statType)
        {
            case MonsterStatType.ArmorClass:
                return MonsterExtensionDataAsset.ExtraArmourClasses[monsterName];
            case MonsterStatType.Weight:
                return MonsterExtensionDataAsset.ExtraWeights[monsterName];
            case MonsterStatType.HitMissRate:
                return MonsterExtensionDataAsset.ExtraHitMissRates[monsterName];
        }
        throw new ArgumentException($"Unsupported stat type: {statType.ToString()}.");
    }
}
