using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.Delegates;
using StardewValley.TokenizableStrings;

namespace CombatExtended.Framework.TriggersActionsGSQ.Tokenizables;

[TriggerActionGSQToken_Holder]
public class TokenizablesGameStateQueries
{
    [GSQ]
    private static bool RESOLVE_TOKENIZABLES(string[] query, GameStateQueryContext context)
    {
        if (!ArgUtility.TryGet(query, 1, out var action, out var error))
            return GameStateQuery.Helpers.ErrorResult(query, error);
        var contextTokenContext = new ContextTokenContext(Game1.player, targetItem: context.TargetItem, 
            inputItem: context.InputItem);
        var resolvedQuery = ContextTokenParser.Resolve(action, contextTokenContext);
        var parsedQuery = TokenParser.ParseText(resolvedQuery, context.Random, player: context.Player);
        return GameStateQuery.CheckConditions(parsedQuery, context);
    }
}
