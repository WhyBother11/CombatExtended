using CombatExtended.Framework.TriggersActionsGSQ.Util;
using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.Delegates;
using StardewValley.Triggers;

namespace CombatExtended.Framework.TriggersActionsGSQ.Tokenizables;

[TriggerActionGSQToken_Holder]
public class TokenizableTriggerActions
{
    [TriggerAction]
    private static bool ParseTokenizables(string[] args, TriggerActionContext ctx, out string error)
    {
        if (!ArgUtility.TryGet(args, 1, out var action, out error))
            return false;
        var parsedAction = TriggerActionGSQTokenUtils.ParseWithContext(action, triggerArgs: ctx.TriggerArgs, 
            customFields: ctx.CustomFields);
        if (TriggerActionManager.TryRunAction(TriggerActionManager.ParseAction(parsedAction), ctx, out error, out var ex))
            return true;
        error = $"Failed to run parsed action '{parsedAction}': {error}.\nException: {ex}";
        return false;
    }
}
