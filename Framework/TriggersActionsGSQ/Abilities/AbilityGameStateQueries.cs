using static CombatExtended.Framework.TriggersActionsGSQ.Util.TriggerActionGSQTokenUtils;
using CombatExtended.Framework.Core.Abilities;
using CombatExtended.Framework.Core.Abilities.Impl;
using CombatExtended.Framework.Data.Player;
using CombatExtended.Framework.Util;
using StardewValley.Delegates;
using GameStateQuery = StardewValley.GameStateQuery;

namespace CombatExtended.Framework.TriggersActionsGSQ.Abilities;

[TriggerActionGSQToken_Holder]
public static class AbilityGameStateQueries
{
    
    public static readonly string AbilityIdItemKey = "Ability_Id".PrependId();

    /// <summary>
    /// Check if ability ID matches one of provided IDs.
    /// </summary>
    /// <param name="query">The game state query.</param>
    /// <param name="context">See <see cref="GameStateQueryContext"/>.</param>
    /// <returns>The GSQ evaluation result.</returns>
    [GSQ]
    private static bool ABILITY_ID(string[] query, GameStateQueryContext context)
    {
        if (!TryGetMultipleTillEnd(query, 1, out var abilities, out var error) ||
            !RequireContextModData(context.TargetItem?.modData, AbilityIdItemKey, out var modDataAbilityId,
                "Ability", out error))
        {
            return GameStateQuery.Helpers.ErrorResult(query, error);
        }
        return abilities.Contains(modDataAbilityId);
    }

    /// <summary>
    /// Check if ability has one of provided context tags.
    /// </summary>
    /// <param name="query">The game state query.</param>
    /// <param name="context">See <see cref="GameStateQueryContext"/>.</param>
    /// <returns>The GSQ evaluation result.</returns>
    [GSQ]
    private static bool ABILITY_CONTEXT_TAG(string[] query, GameStateQueryContext context)
    {
        if (!TryGetMultipleTillEnd(query, 1, out var contextTags, out var error) ||
            !RequireContextModData(context.TargetItem?.modData, AbilityIdItemKey, out var modDataAbilityId,
                "Ability", out error))
        {
            return GameStateQuery.Helpers.ErrorResult(query, error);
        }
        return contextTags.Any(tag => AbilityDataAsset.HasContextTag(modDataAbilityId, tag));
    }

    /// <summary>
    /// Check if <see cref="ContinuousAbility"/> is currently active.
    /// </summary>
    /// <param name="query">The game state query.</param>
    /// <param name="context">See <see cref="GameStateQueryContext"/>.</param>
    /// <returns>The GSQ evaluation result.</returns>
    [GSQ]
    private static bool ABILITY_ACTIVE(string[] query, GameStateQueryContext context)
    {
        if (!TryGetMultipleTillEnd(query, 1, out var abilities, out var error)) 
            return GameStateQuery.Helpers.ErrorResult(query, error);
        foreach (var abilityId in abilities)
        {
            if (AbilityManager.AbilityMatches(abilityId, ability => ability is ContinuousAbility { IsActive: true }))
                return true;
        }
        return false;
    }

    /// <summary>
    /// Check if <see cref="ToggleableAbility"/> is currently enabled.
    /// </summary>
    /// <param name="query">The game state query.</param>
    /// <param name="context">See <see cref="GameStateQueryContext"/>.</param>
    /// <returns>The GSQ evaluation result.</returns>
    [GSQ]
    private static bool ABILITY_ENABLED(string[] query, GameStateQueryContext context)
    {
        if (!TryGetMultipleTillEnd(query, 1, out var abilities, out var error)) 
            return GameStateQuery.Helpers.ErrorResult(query, error);
        foreach (var abilityId in abilities)
        {
            if (AbilityManager.AbilityMatches(abilityId, ability => ability is ToggleableAbility { IsEnabled: true }))
                return true;
        }
        return false;
    }
}
