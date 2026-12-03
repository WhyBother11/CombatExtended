using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.TokenizableStrings;

namespace CombatExtended.Framework.TriggersActionsGSQ.Damage;

[TriggerActionGSQToken_Holder]
public class DamageTokenizableStrings
{
    [TokenizableString]
    private static bool LocalizedDamageType(string[] query, out string replacement, Random random, Farmer player)
    {
        if (!ArgUtility.TryGet(query, 1, out var value, out var error))
            return TokenParser.LogTokenError(query, error, out replacement);
        var key = $"string.damage-type.{value}";
        replacement = Helper.Translation.Get(key);
        return true;
    }
}
