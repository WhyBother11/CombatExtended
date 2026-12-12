using static CombatExtended.Framework.TriggersActionsGSQ.Util.TriggerActionGSQTokenUtils;
using System.Diagnostics.CodeAnalysis;
using CombatExtended.Framework.TriggersActionsGSQ.Tokenizables;
using CombatExtended.Framework.TriggersActionsGSQ.Util;
using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.TokenizableStrings;

namespace CombatExtended.Framework.TriggersActionsGSQ.Damage;

[TriggerActionGSQToken_Holder]
public class DamageContextTokens
{
    [TokenizableString]
    [DamageContextAware]
    private static bool DamageResult(string[] query, out string replacement, Random random, Farmer player,
        DamageWrapper? damage)
    {
        if (damage is not null)
        {
            replacement = damage.Damage.ToString();
            return true;
        }
        var ctx = TokenContext.Value;
        if (!RequireContextModData(ctx?.TargetItem?.modData, ModDataKeys.DamageItemKey,
                out var damageStr, "Damage", out var error))
            return TokenParser.LogTokenError(query, error, out replacement);
        replacement = damageStr;
        return true;
    }
    
    [TokenizableString]
    [DamageContextAware]
    private static bool DamageByType(string[] query, out string replacement, Random random, Farmer player,
        DamageWrapper? damage)
    {
        if (!ArgUtility.TryGet(query, 1, out var damageType, out var error))
            return TokenParser.LogTokenError(query, error, out replacement);
        if (damage is not null)
        {
            replacement = damage.DamageByType.GetValueOrDefault(damageType, 0).ToString();
            return true;
        }
        var ctx = TokenContext.Value;
        var damageByType = TryGetContextModData(ctx?.TargetItem?.modData,
            ModDataKeys.DamageByTypeItemKeyFactory(damageType), out var damageStr)
            ? int.Parse(damageStr) : 0;
        replacement = damageByType.ToString();
        return true;
    }
}
