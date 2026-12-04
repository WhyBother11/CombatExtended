using CombatExtended.Framework.TriggersActionsGSQ.Util;
using static CombatExtended.Framework.TriggersActionsGSQ.Util.TriggerActionGSQTokenUtils;
using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.Delegates;

namespace CombatExtended.Framework.TriggersActionsGSQ.Damage;

[TriggerActionGSQToken_Holder]
public static class DamageGameStateQueries
{
    /// <summary>
    /// Check if weapon attack resulting damage matches provided in arguments.
    /// </summary>
    /// <param name="query">The game state query.</param>
    /// <param name="context">See <see cref="GameStateQuery"/>.</param>
    /// <returns>The GSQ evaluation result.</returns>
    [GSQ]
    private static bool DAMAGE_RESULT(string[] query, GameStateQueryContext context)
    {
        if (!ArgUtility.TryGetInt(query, 1, out var minDamage, out var error))
            return GameStateQuery.Helpers.ErrorResult(query, error);
        ArgUtility.TryGetOptionalInt(query, 2, out var maxDamage, out _, int.MaxValue);
        if (!RequireContextModData(context.TargetItem?.modData, ModDataKeys.DamageItemKey, out var damageStr,
                "Damage", out error)) return GameStateQuery.Helpers.ErrorResult(query, error);
        var damage = int.Parse(damageStr);
        return damage >= minDamage && damage <= maxDamage;
    }

    private static bool DAMAGE_BY_TYPE(string[] query, GameStateQueryContext context)
    {
        if (!ArgUtility.TryGet(query, 1, out var damageTypeId, out var error))
            return GameStateQuery.Helpers.ErrorResult(query, error);
        var damage = TryGetContextModData(context.TargetItem?.modData, ModDataKeys.DamageItemKey, out var damageStr)
            ? int.Parse(damageStr) : 0;
        if (!ArgUtility.TryGetInt(query, 2, out var min, out error))
            return GameStateQuery.Helpers.ErrorResult(query, error);
        ArgUtility.TryGetOptionalInt(query, 2, out var max, out _, int.MaxValue);
        return damage >= min && damage <= max;
    }

    /// <summary>
    /// Check if damage was or was not critical.
    /// </summary>
    /// <param name="query">The game state query.</param>
    /// <param name="context">See <see cref="GameStateQuery"/>.</param>
    /// <returns>The GSQ evaluation result.</returns>
    [GSQ]
    private static bool DAMAGE_IS_CRIT(string[] query, GameStateQueryContext context)
    {
        if (!RequireContextModData(context.TargetItem?.modData, ModDataKeys.IsCritItemKey, out var isCritStr,
                "Damage", out var error)) return GameStateQuery.Helpers.ErrorResult(query, error);
        var isCrit = bool.Parse(isCritStr);
        return isCrit;
    }
}
