using CombatExtended.Framework.Core.Projectiles;
using CombatExtended.Framework.Data.Damage;
using CombatExtended.Framework.Data.Player;
using CombatExtended.Framework.TriggersActionsGSQ.Util;
using CombatExtended.Framework.Util;
using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.Delegates;
using StardewValley.Monsters;
using Utility = CombatExtended.Framework.Util.Utility;

namespace CombatExtended.Framework.TriggersActionsGSQ.Projectiles;

[TriggerActionGSQToken_Holder]
public static class ProjectileTriggerActions
{

    [TriggerAction]
    private static bool LaunchProjectile(string[] args, TriggerActionContext ctx, out string error)
    {
        if (!ArgUtility.TryGet(args, 1, out var projectileId, out error)) 
            return false;
        if (!ProjectileDataAsset.Data.TryGetValue(projectileId, out var projectileData))
        {
            error = $"Unknown projectile ID: {projectileId}.";
            return false;
        }
        if (!ArgUtility.TryGet(args, 2, out var direction, out error)) 
            return false;
        switch (direction)
        {
            case "_cursor":
                var targetPoint = Helper.Input.GetCursorPosition().AbsolutePixels;
                var startingPoint = Game1.player.Position;
                var velocity = SUtility.getVelocityTowardPoint(startingPoint, targetPoint, projectileData.Velocity);
                CustomProjectile.Launch(Game1.player.currentLocation, startingPoint, velocity, projectileId, projectileData);
                break;
            default:
                if (!float.TryParse(direction, out var angle))
                {
                    error = $"'{direction}' is not a float angle.";
                    return false;
                }
                var angleRadians = MathHelper.ToRadians(angle);
                //var angleRadians = MathHelper.ToRadians(90 - angle);
                startingPoint = Game1.player.Position;
                //targetPoint = startingPoint + new Vector2(MathF.Cos(angleRadians), MathF.Sin(angleRadians));
                targetPoint = startingPoint + new Vector2(MathF.Sin(angleRadians), MathF.Cos(angleRadians));
                velocity = SUtility.getVelocityTowardPoint(startingPoint, targetPoint, projectileData.Velocity);
                CustomProjectile.Launch(Game1.player.currentLocation, startingPoint, velocity, projectileId, projectileData);
                break;
        }
        return true;
    }

    [TriggerAction]
    [MonsterContextAware]
    private static bool LaunchProjectileMonsterClosest(string[] args, TriggerActionContext ctx, Monster? monster, out string error)
    {
        if (!ArgUtility.TryGet(args, 1, out var projectileId, out error)) 
            return false;
        if (!ProjectileDataAsset.Data.TryGetValue(projectileId, out var projectileData))
        {
            error = $"Unknown projectile ID: {projectileId}.";
            return false;
        }
        if (!ArgUtility.TryGetFloat(args, 2, out var radius, out _))
            return false;
        var fromMonster = false;
        GameLocation location;
        if (ArgUtility.TryGetBool(args, 3, out var fromMonsterArg, out _))
            fromMonster = fromMonsterArg;
        Vector2 startingTile;
        Vector2 startingPoint;
        if (monster is not null && fromMonster)
        {
            startingPoint = monster.Position;
            startingTile = monster.Tile;
            location = monster.currentLocation;
        }
        else
        {
            startingPoint = Game1.player.Position;
            startingTile = Game1.player.Tile;
            location = Game1.player.currentLocation;
        }
        if (Utility.TryFindClosestMonster(location, startingTile, radius, out var closest, monster))
        {
            var targetPoint = closest.Position;
            var velocity = SUtility.getVelocityTowardPoint(startingPoint, targetPoint, projectileData.Velocity);
            CustomProjectile.Launch(location, startingPoint, velocity, projectileId, projectileData);
        }

        return true;
    }
}
