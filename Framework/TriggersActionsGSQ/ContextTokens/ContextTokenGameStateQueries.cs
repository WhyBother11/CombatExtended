using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.Delegates;

namespace CombatExtended.Framework.TriggersActionsGSQ.ContextTokens;

[TriggerActionGSQToken_Holder]
public class ContextTokenGameStateQueries
{
    [GSQ]
    private static bool RESOLVE_CONTEXT_TOKENS(string[] query, GameStateQueryContext context)
    {
        if (!ArgUtility.TryGet(query, 1, out var action, out var error))
            return GameStateQuery.Helpers.ErrorResult(query, error);
        var contextTokenContext = new ContextTokenContext(Game1.player, targetItem: context.TargetItem, 
            inputItem: context.InputItem);
        var parsedQuery = ContextTokenParser.Resolve(action, contextTokenContext);
        return GameStateQuery.CheckConditions(parsedQuery, context);
    }
}
