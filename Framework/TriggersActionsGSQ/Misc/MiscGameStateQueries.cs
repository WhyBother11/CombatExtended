using CombatExtended.Framework.TriggersActionsGSQ.Util;
using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.Delegates;
using StardewValley.Locations;
using StardewValley.Objects;

namespace CombatExtended.Framework.TriggersActionsGSQ.Misc;

[TriggerActionGSQToken_Holder]
public static class MiscGameStateQueries
{

    /// <summary>
    /// Check if current player is in the Mines and their mine level is between provided arguments.
    /// </summary>
    /// <param name="query">The game state query.</param>
    /// <param name="context">See <see cref="GameStateQueryContext"/>.</param>
    /// <returns>The GSQ evaluation result.</returns>
    [GSQ]
    private static bool MINE_LEVEL(string[] query, GameStateQueryContext context)
    {
        if (!ArgUtility.TryGetInt(query, 1, out var min, out var error))
            return GameStateQuery.Helpers.ErrorResult(query, error);
        ArgUtility.TryGetOptionalInt(query, 2, out var max, out _, int.MaxValue);
        if (Game1.player.currentLocation is MineShaft mine)
            return mine.mineLevel >= min && mine.mineLevel <= max;
        return false;
    }
    
    /// <summary>
    /// Check if current player is in the Volcano dungeon and their volcano dungeon level is between provided arguments.
    /// </summary>
    /// <param name="query">The game state query.</param>
    /// <param name="context">See <see cref="GameStateQueryContext"/>.</param>
    /// <returns>The GSQ evaluation result.</returns>
    [GSQ]
    private static bool VOLCANO_DUNGEON_LEVEL(string[] query, GameStateQueryContext context)
    {
        if (!ArgUtility.TryGetInt(query, 1, out var min, out var error))
            return GameStateQuery.Helpers.ErrorResult(query, error);
        ArgUtility.TryGetOptionalInt(query, 2, out var max, out _, int.MaxValue);
        if (Game1.player.currentLocation is VolcanoDungeon volcano)
            return volcano.level.Value >= min && volcano.level.Value <= max;
        return false;
    }

    /// <summary>
    /// Check if current player's equipped items contain one of provided items.
    /// </summary>
    /// <param name="query">The game state query.</param>
    /// <param name="context">See <see cref="GameStateQueryContext"/>.</param>
    /// <returns>The GSQ evaluation result.</returns>
    [GSQ]
    private static bool HAS_EQUIPPED(string[] query, GameStateQueryContext context)
    {
        if (TriggerActionGSQTokenUtils.TryGetMultipleTillEnd(query, 1, out var items, out var error))
            return GameStateQuery.Helpers.ErrorResult(query, error);
        return Game1.player.GetEquippedItems()
            .Select(i => i.QualifiedItemId)
            .Any(items.Contains);
    }

    /// <summary>
    /// Check if one of current player's equipped rings has effect of one of provided rings.
    /// </summary>
    /// <param name="query">The game state query.</param>
    /// <param name="context">See <see cref="GameStateQueryContext"/>.</param>
    /// <returns>The GSQ evaluation result.</returns>
    [GSQ]
    private static bool HAS_EFFECT_OF_RING(string[] query, GameStateQueryContext context)
    {
        if (TriggerActionGSQTokenUtils.TryGetMultipleTillEnd(query, 1, out var rings, out var error))
            return GameStateQuery.Helpers.ErrorResult(query, error);
        var playerRings = Game1.player.GetEquippedItems().OfType<Ring>().ToList();
        foreach (var ring in rings)
        {
            if (playerRings.Any(r => r.GetsEffectOfRing(ring))) return true;
        }
        return false;
    }
}
