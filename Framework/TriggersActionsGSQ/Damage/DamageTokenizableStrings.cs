using CombatExtended.Framework.Data.Damage;
using CombatExtended.Framework.TriggersActionsGSQ.Util;
using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.TokenizableStrings;

namespace CombatExtended.Framework.TriggersActionsGSQ.Damage;

[TriggerActionGSQToken_Holder]
public class DamageTokenizableStrings
{
    [TokenizableString]
    private static bool LocalizedDamageType(string[] query, out string? replacement, Random random, Farmer player)
    {
        if (!ArgUtility.TryGet(query, 1, out var damageKey, out var error))
            return TokenParser.LogTokenError(query, error, out replacement);
        var key = $"string.damage-type.{damageKey}";
        var translation = Helper.Translation.Get(key);
        if (!translation.HasValue())
        {
            if (!TriggerActionGSQTokenUtils.RequireDataAssetEntry(DamageTypeDataAsset.Data, damageKey,
                    "damage type", out error, out var data))
            {
                replacement = null;
                return false;
            }
            replacement = data.DisplayName;
            return true;
        }
        replacement = translation;
        return true;
    }
}
