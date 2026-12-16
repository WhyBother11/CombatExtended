using static CombatExtended.Framework.TriggersActionsGSQ.Util.TriggerActionGSQTokenUtils;
using CombatExtended.Framework.Data.Damage;
using CombatExtended.Framework.TriggersActionsGSQ.Tokenizables;
using CombatExtended.Framework.TriggersActionsGSQ.Util;
using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.TokenizableStrings;

namespace CombatExtended.Framework.TriggersActionsGSQ.Damage;

[TriggerActionGSQToken_Holder]
public class DamageTokenizableStrings
{
    /// <summary>
    /// Substitute in the localized name of provided damage type.
    /// </summary>
    /// <param name="query">The tokenizable string.</param>
    /// <param name="replacement">The replacement for given tokenizable string.</param>
    /// <param name="random">The random to use.</param>
    /// <param name="player">The player for which to parse tokenizable string.</param>
    /// <returns>Whether tokenizable string was parsed successfully.</returns>
    [TokenizableString]
    private static bool LocalizedDamageType(string[] query, out string? replacement, Random random, Farmer player)
    {
        if (!ArgUtility.TryGet(query, 1, out var damageKey, out var error))
            return TokenParser.LogTokenError(query, error, out replacement);
        var key = $"string.damage-type.{damageKey}";
        var translation = Helper.Translation.Get(key);
        if (!translation.HasValue())
        {
            if (!RequireDataAssetEntry(DamageTypeDataAsset.Data, damageKey, "damage type", out error, out var data))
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
    
    /// <summary>
    /// Substitute in the result damage value, taken from the context.
    /// </summary>
    /// <param name="query">The tokenizable string.</param>
    /// <param name="replacement">The replacement for given tokenizable string.</param>
    /// <param name="random">The random to use.</param>
    /// <param name="player">The player for which to parse tokenizable string.</param>
    /// <returns>Whether tokenizable string was parsed successfully.</returns>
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
    
    /// <summary>
    /// Substitute in the result damage value by the provided type, taken from the context.
    /// </summary>
    /// <param name="query">The tokenizable string.</param>
    /// <param name="replacement">The replacement for given tokenizable string.</param>
    /// <param name="random">The random to use.</param>
    /// <param name="player">The player for which to parse tokenizable string.</param>
    /// <returns>Whether tokenizable string was parsed successfully.</returns>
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
