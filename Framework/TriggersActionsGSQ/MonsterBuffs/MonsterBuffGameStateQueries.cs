using CombatExtended.Framework.Data.Monsters;
using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.Delegates;
using static CombatExtended.Framework.TriggersActionsGSQ.Util.TriggerActionGSQTokenUtils;

namespace CombatExtended.Framework.TriggersActionsGSQ.MonsterBuffs;

[TriggerActionGSQToken_Holder]
public static class MonsterBuffGameStateQueries
{
    public static readonly string MonsterBuffIdItemKey = "MonsterBuff_Id".PrependId();

    /// <summary>
    /// Check if monster buff ID matches one of provided IDs.
    /// </summary>
    /// <param name="query">The game state query.</param>
    /// <param name="context">See <see cref="GameStateQueryContext"/>.</param>
    /// <returns>The GSQ evaluation result.</returns>
    [GSQ]
    private static bool MONSTER_BUFF_ID(string[] query, GameStateQueryContext context)
    {
        if (!TryGetMultipleTillEnd(query, 1, out var buffs, out var error) ||
            !RequireContextModData(context.TargetItem?.modData, MonsterBuffIdItemKey, out var id,
                "Monster buff", out error))
        {
            return GameStateQuery.Helpers.ErrorResult(query, error);
        }
        return buffs.Contains(id);
    }

    /// <summary>
    /// Check if monster buff has one of provided context tags.
    /// </summary>
    /// <param name="query">The game state query.</param>
    /// <param name="context">See <see cref="GameStateQueryContext"/>.</param>
    /// <returns>The GSQ evaluation result.</returns>
    [GSQ]
    private static bool MONSTER_BUFF_CONTEXT_TAG(string[] query, GameStateQueryContext context)
    {
        if (!TryGetMultipleTillEnd(query, 1, out var contextTags, out var error) ||
            !RequireContextModData(context.TargetItem?.modData, MonsterBuffIdItemKey, out var id,
                "Monster buff", out error))
        {
            return GameStateQuery.Helpers.ErrorResult(query, error);
        }
        return contextTags.Any(tag => MonsterBuffDataAsset.HasContextTag(id, tag));
    }
}
