using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.TokenizableStrings;

namespace CombatExtended.Framework.TriggersActionsGSQ.Monsters;

[TriggerActionGSQToken_Holder]
public class MonsterTagTokenizableStrings
{
    [TokenizableString]
    private static bool LocalizedMonsterTag(string[] query, out string replacement, Random random, Farmer player)
    {
        if (!ArgUtility.TryGet(query, 1, out var value, out var error))
            return TokenParser.LogTokenError(query, error, out replacement);
        var key = $"string.tag.{value}";
        replacement = Helper.Translation.Get(key);
        return true;
    }
}
