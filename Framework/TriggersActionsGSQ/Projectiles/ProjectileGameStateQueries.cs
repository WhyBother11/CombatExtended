using static CombatExtended.Framework.TriggersActionsGSQ.Util.TriggerActionGSQTokenUtils;
using CombatExtended.Framework.TriggersActionsGSQ.Util;
using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.Delegates;

namespace CombatExtended.Framework.TriggersActionsGSQ.Projectiles;

[TriggerActionGSQToken_Holder]
public static class ProjectileGameStateQueries
{
    /// <summary>
    /// Check if projectile ID matches one of provided IDs.
    /// </summary>
    /// <param name="query">The game state query.</param>
    /// <param name="context">See <see cref="GameStateQueryContext"/>.</param>
    /// <returns>The GSQ evaluation result.</returns>
    [GSQ]
    private static bool PROJECTILE_ID(string[] query, GameStateQueryContext context)
    {
        if (!TryGetMultipleTillEnd(query, 1, out var projectiles, out var error) ||
            !RequireContextModData(context.TargetItem?.modData, ModDataKeys.ProjectileIdItemKey, out var id,
                "Projectile", out error))
        {
            return GameStateQuery.Helpers.ErrorResult(query, error);
        }
        return projectiles.Contains(id);
    }

    /// <summary>
    /// Check the amount of pierces left for context projectile.
    /// </summary>
    /// <param name="query">The game state query.</param>
    /// <param name="context">See <see cref="GameStateQueryContext"/>.</param>
    /// <returns>The GSQ evaluation result.</returns>
    [GSQ]
    private static bool PROJECTILE_PIERCES_LEFT(string[] query, GameStateQueryContext context)
    {
        if (!ArgUtility.TryGetInt(query, 1, out var min, out var error) ||
            !RequireContextModData(context.TargetItem?.modData, ModDataKeys.ProjectilePiercesItemKey, out var piercesStr,
                "Projectile", out error))
        {
            return GameStateQuery.Helpers.ErrorResult(query, error);
        }
        ArgUtility.TryGetOptionalInt(query, 2, out var max, out _, int.MaxValue);
        var piercesLeft = int.Parse(piercesStr);
        return piercesLeft >= min && piercesLeft <= max;
    }
    
    /// <summary>
    /// Check the amount of bounces left for context projectile.
    /// </summary>
    /// <param name="query">The game state query.</param>
    /// <param name="context">See <see cref="GameStateQueryContext"/>.</param>
    /// <returns>The GSQ evaluation result.</returns>
    [GSQ]
    private static bool PROJECTILE_BOUNCES_LEFT(string[] query, GameStateQueryContext context)
    {
        if (!ArgUtility.TryGetInt(query, 1, out var min, out var error) ||
            !RequireContextModData(context.TargetItem?.modData, ModDataKeys.ProjectileBouncesItemKey, out var bouncesStr,
                "Projectile", out error))
        {
            return GameStateQuery.Helpers.ErrorResult(query, error);
        }
        ArgUtility.TryGetOptionalInt(query, 2, out var max, out _, int.MaxValue);
        var bouncesLeft = int.Parse(bouncesStr);
        return bouncesLeft >= min && bouncesLeft <= max;
    }
}
