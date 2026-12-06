using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.TokenizableStrings;

namespace CombatExtended.Framework.TriggersActionsGSQ.Buffs;

[TriggerActionGSQToken_Holder]
public class BuffTokenizableStrings
{
    [TokenizableString]
    private static bool BuffStacks(string[] query, out string replacement, Random random, Farmer player)
    {
        if (!ArgUtility.TryGet(query, 1, out var buffId, out var error))
            return TokenParser.LogTokenError(query, error, out replacement);
        replacement = StackableBuffManager.GetStacks(buffId).ToString();
        return true;
    }
}
