using CombatExtended.Framework.Core.Damage;
using static CombatExtended.Framework.TriggersActionsGSQ.Util.TriggerActionGSQTokenUtils;
using CombatExtended.Framework.Core.Monsters;
using CombatExtended.Framework.Core.Projectiles;
using CombatExtended.Framework.Data.Damage;
using CombatExtended.Framework.TriggersActionsGSQ.Util;
using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.Delegates;
using StardewValley.Monsters;

namespace CombatExtended.Framework.TriggersActionsGSQ.Damage;

[TriggerActionGSQToken_Holder]
public static class DamageTriggerActions
{

    /// <summary>
    /// Damage monster with provided damage type and minimum and maximum damage.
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
    private static bool DamageMonster(string[] args, TriggerActionContext ctx, Monster? monster, 
        CustomProjectile? projectile, out string error)
    {
        if (!ArgUtility.TryGet(args, 1, out var damageTypeId, out error) ||
            !ArgUtility.TryGetInt(args, 2, out var min, out error))
        {
            return false;
        }
        if (!RequireDataAssetEntry(DamageTypeDataAsset.Data, damageTypeId, "damage type", out error, 
                out var damageTypeData))
            return false;
        var damageType = DamageTypeUtils.DamageTypes[damageTypeId];
        
        ArgUtility.TryGetOptionalInt(args, 3, out var max, out _, min);
        var damageAmount = Game1.random.Next(min, max + 1);
        var player = Game1.player;
        
        if (ArgUtility.TryGet(args, 4, out var rangeId, out _))
        {
            return TryHandleRange(rangeId, monster, projectile, player, out error,
                monsterHandler: m => m.currentLocation.DamageMonsterDirectly(m, damageAmount, player, damageType));
        }

        if (RequireContext(monster, out _))
        {
            if (monster.Health <= 0 || !monster.ShouldBeInteractedWith())
            {
                Log.Trace("Monster should not be interacted with.");
                return true;
            }
            if (damageTypeId == DamageTypeUtils.Physical || !DamageTypeDataAsset.Exists(damageTypeId))
            {
                monster.takeDamage(damageAmount, 0, 0, false, 0.0, player);
                monster.currentLocation.debris.Add(new Debris(damageAmount, new Vector2(monster.GetBoundingBox().Center.X + 16,
                    monster.GetBoundingBox().Center.Y), new Color(255, 130, 0), 1f, monster));
            }
            else monster.currentLocation.DamageMonsterDirectly(monster, damageAmount, Game1.player, damageType);
        }

        return true;
    }

    /// <summary>
    /// Add provided amount to the player's health.
    /// </summary>
    /// <param name="args">The trigger action args.</param>
    /// <param name="ctx"><see cref="TriggerActionContext"/>.</param>
    /// <param name="error">The error if ran unsuccessfully.</param>
    /// <returns>Whether trigger action was ran successfully.</returns>
    [TriggerAction]
    private static bool AddPlayerHealth(string[] args, TriggerActionContext ctx, out string error)
    {
        if (!ArgUtility.TryGetInt(args, 1, out var minHp, out error)) 
            return false;
        ArgUtility.TryGetOptionalInt(args, 2, out var maxHp, out _, minHp);
        var hp = Game1.random.Next(minHp, maxHp + 1);
        var player = Game1.player;
        if (hp >= 0) 
            player.health = Math.Min(player.maxHealth, player.health + hp);
        else player.takeDamage(Math.Abs(hp), false, null);
        if (ArgUtility.TryGetBool(args, 3, out var show, out _) && show) 
            player.currentLocation.debris.Add(new Debris(hp, player.getStandingPosition(), 
                hp >= 0 ? Color.Lime : Color.Red, 1f, player));
        return true;
    }
}
