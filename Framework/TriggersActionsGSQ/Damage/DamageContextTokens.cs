using static CombatExtended.Framework.TriggersActionsGSQ.Util.TriggerActionGSQTokenUtils;
using System.Diagnostics.CodeAnalysis;
using CombatExtended.Framework.TriggersActionsGSQ.ContextTokens;
using CombatExtended.Framework.TriggersActionsGSQ.Util;
using CombatExtended.Framework.Util;
using StardewValley;

namespace CombatExtended.Framework.TriggersActionsGSQ.Damage;

[TriggerActionGSQToken_Holder]
public class DamageContextTokens
{
    [ContextToken]
    [DamageContextAware]
    private static bool DamageResult(string[] query, [NotNullWhen(true)] out string? replacement, ContextTokenContext ctx,
        DamageWrapper? damage)
    {
        if (damage is not null)
        {
            replacement = damage.Damage.ToString();
            return true;
        }
        if (!RequireContextModData(ctx.TargetItem?.modData, ModDataKeys.DamageItemKey,
                out var damageStr, "Damage", out var error))
            return ContextTokenParser.LogContextTokenError(query, error, out replacement);
        replacement = damageStr;
        return true;
    }
    
    [ContextToken]
    [DamageContextAware]
    private static bool DamageByType(string[] query, [NotNullWhen(true)] out string? replacement, ContextTokenContext ctx,
        DamageWrapper? damage)
    {
        if (!ArgUtility.TryGet(query, 1, out var damageType, out var error))
            return ContextTokenParser.LogContextTokenError(query, error, out replacement);
        if (damage is not null)
        {
            replacement = damage.DamageByType.GetValueOrDefault(damageType, 0).ToString();
            return true;
        }

        var damageByType = TryGetContextModData(ctx.TargetItem?.modData,
            ModDataKeys.DamageByTypeItemKeyFactory(damageType), out var damageStr)
            ? int.Parse(damageStr) : 0;
        replacement = damageByType.ToString();
        return true;
    }
}
