using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.Delegates;
using StardewValley.Triggers;

namespace CombatExtended.Framework.TriggersActionsGSQ.ContextTokens;

[TriggerActionGSQToken_Holder]
public class ContextTokenTriggerActions
{
    [TriggerAction]
    private static bool ResolveContextTokens(string[] args, TriggerActionContext ctx, out string error)
    {
        if (!ArgUtility.TryGet(args, 1, out var action, out error))
            return false;
        var contextTokenContext = new ContextTokenContext(Game1.player, triggerArgs: ctx.TriggerArgs, customFields: ctx.CustomFields);
        var parsedAction = ContextTokenParser.Resolve(action, contextTokenContext);
        if (TriggerActionManager.TryRunAction(TriggerActionManager.ParseAction(parsedAction), ctx, out error, out var ex))
            return true;
        error = $"Failed to run parsed action {parsedAction}: {error}.\nException: {ex}";
        return false;
    }
}
