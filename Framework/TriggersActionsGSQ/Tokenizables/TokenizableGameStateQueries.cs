using CombatExtended.Framework.TriggersActionsGSQ.Util;
using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.Delegates;

namespace CombatExtended.Framework.TriggersActionsGSQ.Tokenizables;

[TriggerActionGSQToken_Holder]
public class TokenizableGameStateQueries
{
    /// <summary>
    /// Parse tokenizable strings in the provided game state query and check it afterwards.
    /// </summary>
    /// <param name="query">The game state query.</param>
    /// <param name="context">See <see cref="GameStateQueryContext"/>.</param>
    /// <returns>The GSQ evaluation result.</returns>
    [GSQ]
    private static bool PARSE_TOKENIZABLES(string[] query, GameStateQueryContext context)
    {
        if (!ArgUtility.TryGet(query, 1, out var action, out var error))
            return GameStateQuery.Helpers.ErrorResult(query, error);
        var parsedQuery = TriggerActionGSQTokenUtils.ParseWithContext(action, targetItem: context.TargetItem,
            inputItem: context.InputItem);
        return GameStateQuery.CheckConditions(parsedQuery, context);
    }
}
