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

    [GSQ]
    private static bool HAS_EQUIPPED(string[] query, GameStateQueryContext context)
    {
        if (TriggerActionGSQTokenUtils.TryGetMultipleTillEnd(query, 1, out var items, out var error))
            return GameStateQuery.Helpers.ErrorResult(query, error);
        return Game1.player.GetEquippedItems()
            .Select(i => i.QualifiedItemId)
            .Any(items.Contains);
    }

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
