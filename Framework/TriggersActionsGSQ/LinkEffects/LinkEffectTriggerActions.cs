using CombatExtended.Framework.Core.Projectiles;
using static CombatExtended.Framework.TriggersActionsGSQ.Util.TriggerActionGSQTokenUtils;
using CombatExtended.Framework.Data.Effects;
using CombatExtended.Framework.TriggersActionsGSQ.Util;
using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.Delegates;
using StardewValley.Monsters;

namespace CombatExtended.Framework.TriggersActionsGSQ.LinkEffects;

[TriggerActionGSQToken_Holder]
public class LinkEffectTriggerActions
{
    /// <summary>
    /// Link monsters in provided range to the player, or link context monster if range is not provided.
    /// </summary>
    /// <param name="args">The trigger action args.</param>
    /// <param name="ctx"><see cref="TriggerActionContext"/>.</param>
    /// <param name="monster">The context monster, if any.</param>
    /// <param name="projectile">The context projectile, if any.</param>
    /// <param name="error">The error if ran unsuccessfully.</param>
    /// <returns>Whether trigger action was ran successfully.</returns>
    [TriggerAction]
    [MonsterContextAware]
    [ProjectileContextAware]
    private static bool LinkMonster(string[] args, TriggerActionContext ctx, Monster? monster, 
        CustomProjectile? projectile, out string error)
    {
        if (!ArgUtility.TryGet(args, 1, out var linkId, out error))
            return false;
        if (!LinkEffectDataAsset.Data.TryGetValue(linkId, out var linkData))
        {
            error = $"Unknown link effect ID: {linkId}.";
            return false;
        }
        if (ArgUtility.TryGet(args, 2, out var rangeId, out _))
        {
            return TryHandleRange(rangeId, monster, projectile, Game1.player, out error,
                monsterHandler: m => LinkEffectManager.BeginMonsterLink(m, linkId, linkData));
        }
        if (!RequireContext(monster, out error)) return false;
        LinkEffectManager.BeginMonsterLink(monster, linkId, linkData);
        return true;
    }

    /// <summary>
    /// Unlink monsters in provided range, or unlink context monster if range is not provided.
    /// </summary>
    /// <param name="args">The trigger action args.</param>
    /// <param name="ctx"><see cref="TriggerActionContext"/>.</param>
    /// <param name="monster">The context monster, if any.</param>
    /// <param name="projectile">The context projectile, if any.</param>
    /// <param name="error">The error if ran unsuccessfully.</param>
    /// <returns>Whether trigger action was ran successfully.</returns>
    [TriggerAction]
    [MonsterContextAware]
    [ProjectileContextAware]
    private static bool UnlinkMonster(string[] args, TriggerActionContext ctx, Monster? monster, 
        CustomProjectile projectile, out string error)
    {
        if (!ArgUtility.TryGet(args, 1, out var linkId, out error))
            return false;
        if (!LinkEffectDataAsset.Data.TryGetValue(linkId, out _))
        {
            error = $"Unknown link effect ID: {linkId}.";
            return false;
        }
        if (ArgUtility.TryGet(args, 2, out var rangeId, out _))
        {
            return TryHandleRange(rangeId, monster, projectile, Game1.player, out error,
                monsterHandler: m => LinkEffectManager.Remove(m, linkId));
        }
        if (!RequireContext(monster, out error)) return false;
        LinkEffectManager.Remove(monster, linkId);
        return true;
    }
}