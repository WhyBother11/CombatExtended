using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.TokenizableStrings;

namespace CombatExtended.Framework.TriggersActionsGSQ.ActionPoints;

[TriggerActionGSQToken_Holder]
public class ActionPointTokenizableStrings
{
    [TokenizableString]
    private static bool ActionPoints(string[] query, out string replacement, Random random, Farmer player)
    {
        if (!ArgUtility.TryGet(query, 1, out var actionPointId, out var error))
            return TokenParser.LogTokenError(query, error, out replacement);
        replacement = ActionPointManager.GetActionPointAmount(actionPointId).ToString();
        return true;
    }
}
