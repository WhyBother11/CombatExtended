using CombatExtended.Framework.Core.Monsters.Stats;
using static CombatExtended.Framework.TriggersActionsGSQ.Util.TriggerActionGSQTokenUtils;
using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.Delegates;

namespace CombatExtended.Framework.TriggersActionsGSQ.Monsters;

[TriggerActionGSQToken_Holder]
public static class MonsterGameStateQueries
{
    public static readonly string MonsterNameItemKey = "Monster_Name".PrependId();
    public static readonly string MonsterHealthItemKey = "Monster_Health".PrependId();
    public static readonly string MonsterTagsItemKey = "Monster_Tags".PrependId();
    public static readonly string MonsterBuffsItemKey = "Monster_Buffs".PrependId();
    public static readonly string MonsterBuffStacksItemKey = "Monster_Buffs_Stacks".PrependId();
    public static readonly string MonsterStunTimeItemKey = "Monster_StunTime".PrependId();
    public static readonly string MonsterStatusesItemKey = "Monster_Statuses".PrependId();

    public static string MonsterStatItemKeyFactory(MonsterStatType statType) => $"Monster_Stat_{statType}".PrependId();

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
        if (!RequireContextModData(context.TargetItem?.modData, MonsterStatItemKeyFactory(statType), 
                out var statStr, "Monster", out error))
            return GameStateQuery.Helpers.ErrorResult(query, error);
        var monsterStat = float.Parse(statStr);
        if (query.Length is 2 &&
            statType is MonsterStatType.HitMissRate or MonsterStatType.MissChance or MonsterStatType.StunTime)
            return monsterStat > 0;
        return monsterStat >= minValue && monsterStat <= maxValue;
    }

    /// <summary>
    /// Check if monster has one of provided monster tags.
    /// </summary>
    /// <param name="query">The game state query.</param>
    /// <param name="context">See <see cref="GameStateQueryContext"/>.</param>
    /// <returns>The GSQ evaluation result</returns>
    [GSQ]
    private static bool MONSTER_HAS_TAG(string[] query, GameStateQueryContext context)
    {
        if (!TryGetMultipleTillEnd(query, 1, out var tags, out var error) ||
            !RequireContextModData(context.TargetItem?.modData, MonsterTagsItemKey, out var monsterTagsStr,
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
    /// <returns>The GSQ evaluation result</returns>
    [GSQ]
    private static bool MONSTER_NAME(string[] query, GameStateQueryContext context)
    {
        if (!TryGetMultipleTillEnd(query, 1, out var monsterNames, out var error) ||
            !RequireContextModData(context.TargetItem?.modData, MonsterNameItemKey, out var monsterName,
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
    /// <returns>The GSQ evaluation result</returns>
    [GSQ]
    private static bool MONSTER_HAS_BUFF(string[] query, GameStateQueryContext context)
    {
        if (!TryGetMultipleTillEnd(query, 1, out var buffs, out var error) ||
            !RequireContextModData(context.TargetItem?.modData, MonsterBuffsItemKey, out var monsterBuffsStr,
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
    /// <returns>The GSQ evaluation result</returns>
    [GSQ]
    private static bool MONSTER_BUFF_STACKS(string[] query, GameStateQueryContext context)
    {
        if (!ArgUtility.TryGet(query, 1, out var monsterBuffId, out var error) ||
            !ArgUtility.TryGetInt(query, 2, out var min, out error))
            return GameStateQuery.Helpers.ErrorResult(query, error);
        ArgUtility.TryGetOptionalInt(query, 3, out var max, out _, int.MaxValue);
        if (!RequireContextModData(context.TargetItem?.modData, MonsterBuffStacksItemKey, out var monsterBuffsStacksStr,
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

    [GSQ]
    private static bool MONSTER_HAS_STATUS(string[] query, GameStateQueryContext context)
    {
        if (!TryGetMultipleTillEnd(query, 1, out var statuses, out var error) ||
            !RequireContextModData(context.TargetItem?.modData, MonsterStatusesItemKey, out var monsterStatusesStr,
                "Monster", out error))
        {
            return GameStateQuery.Helpers.ErrorResult(query, error);
        }
        var itemMonsterStatuses = ArgUtility.SplitBySpace(monsterStatusesStr);
        return statuses.Any(itemMonsterStatuses.Contains);
    }
}
