using CombatExtended.Framework.Data.Player;
using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.Delegates;

namespace CombatExtended.Framework.TriggersActionsGSQ.ActionPoints;

[TriggerActionGSQToken_Holder]
public class ActionPointGameStateQueries
{

    /// <summary>
    /// Check if provided action point's amount is between provided arguments.
    /// </summary>
    /// <param name="query">The game state query.</param>
    /// <param name="context">See <see cref="GameStateQueryContext"/>.</param>
    /// <returns>The GSQ evaluation result.</returns>
    [GSQ]
    private static bool ACTION_POINTS(string[] query, GameStateQueryContext context)
    {
        if (!ArgUtility.TryGet(query, 1, out var id, out var error) ||
            !ArgUtility.TryGetInt(query, 2, out var min, out error))
        {
            return GameStateQuery.Helpers.ErrorResult(query, error);
        }
        if (!ActionPointDataAsset.Exists(id))
            return GameStateQuery.Helpers.ErrorResult(query, $"Unknown action point id: {id}");
        
        ArgUtility.TryGetOptionalInt(query, 3, out var max, out _, int.MaxValue);
        var pointAmount = ActionPointManager.GetActionPointAmount(id);
        return pointAmount >= min && pointAmount <= max;
    }
    
    /// <summary>
    /// Check if provided action point's maximum amount is between provided arguments.
    /// </summary>
    /// <param name="query">The game state query.</param>
    /// <param name="context">See <see cref="GameStateQueryContext"/>.</param>
    /// <returns>The GSQ evaluation result.</returns>
    [GSQ]
    private static bool MAX_ACTION_POINTS(string[] query, GameStateQueryContext context)
    {
        if (!ArgUtility.TryGet(query, 1, out var id, out var error) ||
            !ArgUtility.TryGetInt(query, 2, out var min, out error))
        {
            return GameStateQuery.Helpers.ErrorResult(query, error);
        }
        if (!ActionPointDataAsset.Exists(id))
            return GameStateQuery.Helpers.ErrorResult(query, $"Unknown action point id: {id}");
        ArgUtility.TryGetOptionalInt(query, 3, out var max, out _, int.MaxValue);
        var maxPointAmount = ActionPointManager.ActionPoints[id].MaxAmount;
        return maxPointAmount >= min && maxPointAmount <= max;
    }
}
