using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.Delegates;
using StardewValley.TokenizableStrings;
using StardewValley.Triggers;

namespace CombatExtended.Framework.TriggersActionsGSQ.Tokenizables;

[TriggerActionGSQToken_Holder]
public class TokenizablesTriggerActions
{
    [TriggerAction]
    private static bool ResolveTokenizables(string[] args, TriggerActionContext ctx, out string error)
    {
        if (!ArgUtility.TryGet(args, 1, out var action, out error))
            return false;
        var contextTokenContext = new ContextTokenContext(Game1.player, triggerArgs: ctx.TriggerArgs, customFields: ctx.CustomFields);
        var resolvedAction = ContextTokenParser.Resolve(action, contextTokenContext);
        var parsedAction = TokenParser.ParseText(resolvedAction);
        if (TriggerActionManager.TryRunAction(TriggerActionManager.ParseAction(parsedAction), ctx, out error, out var ex))
            return true;
        error = $"Failed to run parsed action {parsedAction}: {error}.\nException: {ex}";
        return false;
    }
}
