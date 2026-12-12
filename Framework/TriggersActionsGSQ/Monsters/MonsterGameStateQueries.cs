using System.Text.Json;
using CombatExtended.Framework.Core.Damage;
using CombatExtended.Framework.Core.Monsters.Stats;
using CombatExtended.Framework.TriggersActionsGSQ.Util;
using static CombatExtended.Framework.TriggersActionsGSQ.Util.TriggerActionGSQTokenUtils;
using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.Delegates;

namespace CombatExtended.Framework.TriggersActionsGSQ.Monsters;

[TriggerActionGSQToken_Holder]
public static class MonsterGameStateQueries
{
    /// <summary>
    /// Check the value of provided monster stat (see <see cref="MonsterStats"/>).
    /// </summary>
    /// <param name="query">The game state query.</param>
    /// <param name="context">See <see cref="GameStateQueryContext"/>.</param>
    /// <returns>The GSQ evaluation result.</returns>
    [GSQ]
    private static bool MONSTER_STAT(string[] query, GameStateQueryContext context)
    {
        if (!ArgUtility.TryGet(query, 1, out var type, out var error)) 
            return GameStateQuery.Helpers.ErrorResult(query, error);
        if (!Enum.TryParse<MonsterStatType>(type, out var statType))
            return GameStateQuery.Helpers.ErrorResult(query, $"Cannot parse monster stat type: '{type}'.");
        float minValue = 0;
        if (!(statType is MonsterStatType.HitMissRate or MonsterStatType.MissChance or MonsterStatType.StunTime
              && query.Length is 2))
        {
            if (!ArgUtility.TryGetFloat(query, 2, out minValue, out error))
                return GameStateQuery.Helpers.ErrorResult(query, error);
            if (statType is not MonsterStatType.Resilience and not MonsterStatType.Weight && minValue <= 0)
                minValue = int.MinValue;
        }
        ArgUtility.TryGetOptionalFloat(query, 2, out var maxValue, out _, int.MaxValue);
        if (!RequireContextModData(context.TargetItem?.modData, ModDataKeys.MonsterStatItemKeyFactory(statType), 
                out var statStr, "Monster", out error))
            return GameStateQuery.Helpers.ErrorResult(query, error);
        var monsterStat = float.Parse(statStr);
        if (query.Length is 2 &&
            statType is MonsterStatType.HitMissRate or MonsterStatType.MissChance or MonsterStatType.StunTime)
            return monsterStat > 0;
        return monsterStat >= minValue && monsterStat <= maxValue;
    }
    
    /// <summary>
    /// Check the value of damage resistance to the provided damage type.
    /// </summary>
    /// <param name="query">The game state query.</param>
    /// <param name="context">See <see cref="GameStateQueryContext"/>.</param>
    /// <returns>The GSQ evaluation result.</returns>
    [GSQ]
    private static bool MONSTER_RESISTANCE(string[] query, GameStateQueryContext context)
    {
        if (!ArgUtility.TryGet(query, 1, out var damageType, out var error) ||
            !ArgUtility.TryGet(query, 2, out var resistanceMinStr, out error) ||
            !RequireContextModData(context.TargetItem?.modData, ModDataKeys.MonsterResistancesItemKey, out var resistances,
                "Monster", out error))
            return GameStateQuery.Helpers.ErrorResult(query, error);
        if (!Enum.TryParse<Resistance>(resistanceMinStr, out var minResistance))
            return GameStateQuery.Helpers.ErrorResult(query, $"Cannot parse min resistance: {minResistance}.");
        ArgUtility.TryGetOptional(query, 3, out var resistanceMaxStr, out _, resistanceMinStr);
        if (!Enum.TryParse<Resistance>(resistanceMaxStr, out var maxResistance))
        {
            Log.Warn($"Cannot parse max resistance: {resistanceMaxStr}, defaulting to min resistance.");
            maxResistance = minResistance;
        }
        var dict = JsonSerializer.Deserialize<Dictionary<string, int>>(resistances) 
                   ?? new Dictionary<string, int>();
        var monsterResistance = dict.GetValueOrDefault(damageType, 0);
        if (monsterResistance >= 1000) monsterResistance = 998;
        return monsterResistance >= minResistance.GetCode() && monsterResistance <= maxResistance.GetCode();
    }

    /// <summary>
    /// Check if monster has one of provided monster tags.
    /// </summary>
    /// <param name="query">The game state query.</param>
    /// <param name="context">See <see cref="GameStateQueryContext"/>.</param>
    /// <returns>The GSQ evaluation result.</returns>
    [GSQ]
    private static bool MONSTER_HAS_TAG(string[] query, GameStateQueryContext context)
    {
        if (!TryGetMultipleTillEnd(query, 1, out var tags, out var error) ||
            !RequireContextModData(context.TargetItem?.modData, ModDataKeys.MonsterTagsItemKey, out var monsterTagsStr,
                "Monster", out error))
        {
            return GameStateQuery.Helpers.ErrorResult(query, error);
        }
        var monsterTags = ArgUtility.SplitBySpace(monsterTagsStr);
        return tags.Any(monsterTags.Contains);
    }

    /// <summary>
    /// Check if monster's name matches one of provided arguments.
    /// </summary>
    /// <param name="query">The game state query.</param>
    /// <param name="context">See <see cref="GameStateQueryContext"/>.</param>
    /// <returns>The GSQ evaluation result.</returns>
    [GSQ]
    private static bool MONSTER_NAME(string[] query, GameStateQueryContext context)
    {
        if (!TryGetMultipleTillEnd(query, 1, out var monsterNames, out var error) ||
            !RequireContextModData(context.TargetItem?.modData, ModDataKeys.MonsterNameItemKey, out var monsterName,
                "Monster", out error))
        {
            return GameStateQuery.Helpers.ErrorResult(query, error);
        }
        return monsterNames.Contains(monsterName);
    }
    
    /// <summary>
    /// Check if monster has one of provided monster buffs.
    /// </summary>
    /// <param name="query">The game state query.</param>
    /// <param name="context">See <see cref="GameStateQueryContext"/>.</param>
    /// <returns>The GSQ evaluation result.</returns>
    [GSQ]
    private static bool MONSTER_HAS_BUFF(string[] query, GameStateQueryContext context)
    {
        if (!TryGetMultipleTillEnd(query, 1, out var buffs, out var error) ||
            !RequireContextModData(context.TargetItem?.modData, ModDataKeys.MonsterBuffsItemKey, out var monsterBuffsStr,
                "Monster", out error))
        {
            return GameStateQuery.Helpers.ErrorResult(query, error);
        }
        var itemMonsterBuffs = ArgUtility.SplitBySpace(monsterBuffsStr);
        return buffs.Any(itemMonsterBuffs.Contains);
    }

    /// <summary>
    /// Check if monster has specified amount of stacks for provided monster buff.
    /// </summary>
    /// <param name="query">The game state query.</param>
    /// <param name="context">See <see cref="GameStateQueryContext"/>.</param>
    /// <returns>The GSQ evaluation result.</returns>
    [GSQ]
    private static bool MONSTER_BUFF_STACKS(string[] query, GameStateQueryContext context)
    {
        if (!ArgUtility.TryGet(query, 1, out var monsterBuffId, out var error) ||
            !ArgUtility.TryGetInt(query, 2, out var min, out error))
            return GameStateQuery.Helpers.ErrorResult(query, error);
        ArgUtility.TryGetOptionalInt(query, 3, out var max, out _, int.MaxValue);
        if (!RequireContextModData(context.TargetItem?.modData, ModDataKeys.MonsterBuffStacksItemKey, out var monsterBuffsStacksStr,
                "Monster", out error)) return GameStateQuery.Helpers.ErrorResult(query, error);
        var itemMonsterBuffStacks = monsterBuffsStacksStr.Split(' ');
        for (var i = 0; i < itemMonsterBuffStacks.Length; i+=2)
        {
            var itemMonsterBuffId = itemMonsterBuffStacks[i];
            var stackAmount = int.Parse(itemMonsterBuffStacks[i+1]);
            if (itemMonsterBuffId == monsterBuffId)
                return stackAmount >= min && stackAmount <= max;
        }
        return false;
    }

    /// <summary>
    /// Check if monster has one of provided monster statuses.
    /// </summary>
    /// <param name="query">The game state query.</param>
    /// <param name="context">See <see cref="GameStateQueryContext"/>.</param>
    /// <returns>The GSQ evaluation result.</returns>
    [GSQ]
    private static bool MONSTER_HAS_STATUS(string[] query, GameStateQueryContext context)
    {
        if (!TryGetMultipleTillEnd(query, 1, out var statuses, out var error) ||
            !RequireContextModData(context.TargetItem?.modData, ModDataKeys.MonsterStatusesItemKey, out var monsterStatusesStr,
                "Monster", out error))
        {
            return GameStateQuery.Helpers.ErrorResult(query, error);
        }
        var itemMonsterStatuses = ArgUtility.SplitBySpace(monsterStatusesStr);
        return statuses.Any(itemMonsterStatuses.Contains);
    }
}
