using static CombatExtended.Framework.TriggersActionsGSQ.Util.TriggerActionGSQTokenUtils;
using CombatExtended.Framework.Core.Projectiles;
using CombatExtended.Framework.TriggersActionsGSQ.Tokenizables;
using CombatExtended.Framework.TriggersActionsGSQ.Util;
using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.TokenizableStrings;

namespace CombatExtended.Framework.TriggersActionsGSQ.Projectiles;

[TriggerActionGSQToken_Holder]
public class ProjectileTokenizableStrings
{
    [TokenizableString]
    [ProjectileContextAware]
    private static bool PiercesLeft(string[] query, out string replacement, Random random, Farmer player,
        CustomProjectile? projectile)
    {
        if (projectile is not null)
        {
            replacement = projectile.piercesLeft.Value.ToString();
            return true;
        }
        var ctx = TokenContext.Value;
        if (!RequireContextModData(ctx?.TargetItem?.modData, ModDataKeys.ProjectilePiercesItemKey,
                out var piercesLeft, "Projectile", out var error))
            return TokenParser.LogTokenError(query, error, out replacement);
        replacement = piercesLeft;
        return true;
    }
    
    [TokenizableString]
    [ProjectileContextAware]
    private static bool BouncesLeft(string[] query, out string replacement, Random random, Farmer player,
        CustomProjectile? projectile)
    {
        if (projectile is not null)
        {
            replacement = projectile.bouncesLeft.Value.ToString();
            return true;
        }
        var ctx = TokenContext.Value;
        if (!RequireContextModData(ctx?.TargetItem?.modData, ModDataKeys.ProjectileBouncesItemKey,
                out var bouncesLeft, "Projectile", out var error))
            return TokenParser.LogTokenError(query, error, out replacement);
        replacement = bouncesLeft;
        return true;
    }
}