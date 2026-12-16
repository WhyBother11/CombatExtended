using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.TokenizableStrings;

namespace CombatExtended.Framework.TriggersActionsGSQ.Buffs;

[TriggerActionGSQToken_Holder]
public class BuffTokenizableStrings
{
    /// <summary>
    /// Substitute in the amount of buff stacks for the provided ID.
    /// </summary>
    /// <param name="query">The tokenizable string.</param>
    /// <param name="replacement">The replacement for given tokenizable string.</param>
    /// <param name="random">The random to use.</param>
    /// <param name="player">The player for which to parse tokenizable string.</param>
    /// <returns>Whether tokenizable string was parsed successfully.</returns>
    [TokenizableString]
    private static bool BuffStacks(string[] query, out string replacement, Random random, Farmer player)
    {
        if (!ArgUtility.TryGet(query, 1, out var buffId, out var error))
            return TokenParser.LogTokenError(query, error, out replacement);
        replacement = StackableBuffManager.GetStacks(buffId).ToString();
        return true;
    }
}
