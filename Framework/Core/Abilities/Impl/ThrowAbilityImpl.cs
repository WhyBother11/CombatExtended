using CombatExtended.Framework.Core.Projectiles;
using CombatExtended.Framework.Data.Damage;
using CombatExtended.Framework.Data.Player;
using Microsoft.Xna.Framework;
using StardewModdingAPI.Events;
using StardewValley;

namespace CombatExtended.Framework.Core.Abilities.Impl;

/// <summary>
/// The implementation of ability that can launch thrown item projectiles and handles them.
/// </summary>
public class ThrowAbilityImpl : Ability
{
    
    public const string ThrowAbilityType = "Throw";
    
    /// <summary>
    /// The associated projectile's ID.
    /// </summary>
    public string ProjectileId { get; set; }
    
    /// <summary>
    /// Whether thrown item should be returned to player's inventory upon associated projectile destroyed.
    /// </summary>
    public bool Returnable { get; set; }
    
    /// <summary>
    /// Whether thrown item should be returned to player's inventory upon player leaving location where item was thrown.
    /// </summary>
    public bool ReturnOnWarp { get; set; }
    
    /// <summary>
    /// If not <c>null</c>, the angle at which the item should be thrown
    /// </summary>
    public float? Angle { get; set; }
    
    /// <summary>
    /// The associated projectile's instance.
    /// </summary>
    private CustomProjectile? _projectile;
    
    private ThrowAbilityImpl(string id, AbilityData data) : base(id, data)
    {
        if (data.ThrowAbilityData is null)
        {
            Log.Error($"Throw ability '{id}' has no throw ability data set.");
            ProjectileId = "_";
            return;
        }
        ProjectileId = data.ThrowAbilityData.ProjectileId;
        Returnable = data.ThrowAbilityData.Returnable;
        ReturnOnWarp = data.ThrowAbilityData.ReturnOnWarp;
        Angle = data.ThrowAbilityData.Angle;
    }

    public override void Use(Farmer player, Vector2 cursorTile, Vector2 playerTile)
    {
        base.Use(player, cursorTile, playerTile);
        if (!ProjectileDataAsset.Data.TryGetValue(ProjectileId, out var projectileData))
        {
            Log.Error($"Failed to trigger ability '{Id}': unknown projectile {ProjectileId}.");
            return;
        }
        var item = Game1.player.Items.FirstOrDefault(i => i is not null && i.QualifiedItemId == projectileData.ItemId);
        if (item is null) return;
        if (item.Stack > 1)
        {
            item.Stack--;
            item = item.getOne();
        }
        else player.removeItemFromInventory(item);

        var startingPoint = Game1.player.Position;
        Vector2 targetPoint;
        if (Angle is not null)
        {
            var angleRadians = MathHelper.ToRadians(Angle.Value);
            targetPoint = startingPoint + new Vector2(MathF.Sin(angleRadians), MathF.Cos(angleRadians));
        }
        else targetPoint = Helper.Input.GetCursorPosition().AbsolutePixels;
        var velocity = SUtility.getVelocityTowardPoint(startingPoint, targetPoint, projectileData.Velocity);
        _projectile = CustomProjectile.Launch(player.currentLocation, player.Position, velocity, ProjectileId,
            projectileData, item, OnProjectileDestroy, true);
        if (Returnable || ReturnOnWarp)
            Helper.Events.Player.Warped += OnWarped_ClearAnyThrownItemInstanceAndReturn;
        return;
        void OnProjectileDestroy(GameLocation loc, Farmer f)
        {
            if (Returnable)
            {
                if (!f.addItemToInventoryBool(item)) 
                    Game1.createItemDebris(item, f.getStandingPosition(), 1);
            } else Game1.createItemDebris(item, _projectile?.position.Value ?? f.getStandingPosition(), 
                _projectile?.GetDebrisSpawnDirection() ?? 1);
            _projectile = null;
            Helper.Events.Player.Warped -= OnWarped_ClearAnyThrownItemInstanceAndReturn;
        }
    }

    public static ThrowAbilityImpl CreateCustom(string abilityId, AbilityData data)
    {
        return new ThrowAbilityImpl(abilityId, data);
    }

    /// <summary>
    /// Whenever player warps, clear any thrown item projectiles and debris if <see cref="Returnable"/> or <see cref="ReturnOnWarp"/>
    /// are set to <c>true</c>.
    /// </summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">See <see cref="WarpedEventArgs"/>.</param>
    private void OnWarped_ClearAnyThrownItemInstanceAndReturn(object? sender, WarpedEventArgs e)
    {
        if (!e.IsLocalPlayer) return;
        var player = e.Player;
        var thrownItemProjectiles = e.OldLocation.projectiles
            .OfType<CustomProjectile>()
            .Where(projectile => projectile == _projectile)
            .ToList();
        var thrownItemDebris = e.OldLocation.debris
            .Where(debris => debris.item is not null && debris.item == _projectile?.Item)
            .ToList();
        var returned = false;
        if (thrownItemProjectiles.Any())
        {
            var item = thrownItemProjectiles.First().Item;
            if (item is not null && !player.addItemToInventoryBool(item)) 
                Game1.createItemDebris(item, player.getStandingPosition(), 1);
            returned = true;
        }

        if (thrownItemDebris.Any() && !returned)
        {
            var item = thrownItemDebris.First().item;
            if (!player.addItemToInventoryBool(item)) 
                Game1.createItemDebris(item, player.getStandingPosition(), 1);
        }

        e.OldLocation.debris.RemoveWhere(thrownItemDebris.Contains);
        e.OldLocation.projectiles.RemoveWhere(thrownItemProjectiles.Contains);
        _projectile = null;
        Helper.Events.Player.Warped -= OnWarped_ClearAnyThrownItemInstanceAndReturn;
    }
}
