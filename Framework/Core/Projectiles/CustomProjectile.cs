using CombatExtended.Framework.Core.Damage;
using CombatExtended.Framework.Data.Damage;
using CombatExtended.Framework.Data.Effects;
using CombatExtended.Framework.TriggersActionsGSQ.Util;
using CombatExtended.Framework.Util;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Monsters;
using StardewValley.Projectiles;
using StardewValley.TerrainFeatures;
using StardewValley.Triggers;

namespace CombatExtended.Framework.Core.Projectiles;

[Registrable]
public class CustomProjectile : Projectile
{
    
    public string Id { get; set; }

    public readonly Item? Item;

    public ProjectileData Data { get; set; }
    
    public Farmer Owner { get; private set; }
    
    public float Angle { get; private set; }

    public Vector2 Tile => new ((int)(position.X / 64), (int)(position.Y / 64));
    
    private readonly List<Action<GameLocation, Farmer>> _destroyListeners = new ();

    private readonly GameLocation _location;
    
    private readonly ProjectileAnimator? _animator;

    private bool _shouldDestroy;

    private readonly bool _destroyOnWallContact;

    private int _triggerTimeElapsed;

    private int _doTriggerEveryMillis;

    public CustomProjectile(
        string id,
        float xVelocity,
        float yVelocity,
        Vector2 position,
        GameLocation location,
        Farmer owner,
        ProjectileData data,
        Item? item = null,
        Action<GameLocation, Farmer>? onDestroy = null,
        bool destroyOnWallContact = false,
        ProjectileAnimator? animator = null)
    {
        Id = id;
        Data = data;
        Owner = owner;
        maxTravelDistance.Value = data.MaxDistance * Game1.tileSize;
        theOneWhoFiredMe.Set(location, owner);
        bouncesLeft.Value = data.Bounces;
        tailLength.Value = data.TailLength;
        piercesLeft.Value = data.Pierces;
        rotationVelocity.Value = data.RotationVelocity;
        this.xVelocity.Value = xVelocity;
        this.yVelocity.Value = yVelocity;
        this.position.Value = new Vector2(position.X, position.Y);
        if (data.ItemId is not null)
        {
            Item = item ?? ItemRegistry.Create(data.ItemId);
            itemId.Value = data.ItemId;
        }
        _location = location;
        if (animator is not null) 
            _animator = animator;
        else if (Item is not null)
        {
            var itemData = ItemRegistry.GetDataOrErrorItem(itemId.Value);
            _animator = new ProjectileAnimator(itemData.GetTexture(), itemData.SpriteIndex);
        } else if (data.Texture is not null && data.SpriteIndex is not null)
            _animator = new ProjectileAnimator(
                Helper.GameContent.Load<Texture2D>(data.Texture), data.SpriteIndex.Value,
                data.Animation?.Split(' ').Select(int.Parse).ToArray());
        else Log.Error($"Projectile {id} item or texture with sprite index are not set.");
        damagesMonsters.Value = true;
        if (onDestroy is not null) 
            _destroyListeners.Add(onDestroy);
        _destroyOnWallContact = destroyOnWallContact;
        _doTriggerEveryMillis = data.DoTriggerEverySec.ToMilliseconds();
    }
    
    public override void updatePosition(GameTime time)
    {
        xVelocity.Value += acceleration.X;
        yVelocity.Value += acceleration.Y;
        position.X += xVelocity.Value;
        position.Y += yVelocity.Value;
        if (_destroyOnWallContact && _location.getTileIndexAt((int)(position.X / 64), (int)(position.Y / 64), "Buildings") != -1)
            _shouldDestroy = true;
    }

    public override bool update(GameTime time, GameLocation location)
    {
        var result = base.update(time, location);
        if (Game1.player.UniqueMultiplayerID != Owner.UniqueMultiplayerID) return result;
        if (_shouldDestroy || result)
        {
            result = true;
            _destroyListeners.ForEach(action => action.Invoke(_location, Owner));
        }
        else
        {
            _triggerTimeElapsed += time.ElapsedGameTime.Milliseconds;
            if (_triggerTimeElapsed >= _doTriggerEveryMillis)
            {
                _triggerTimeElapsed = 0;
                var item = ItemRegistry.Create("(O)168");
                item.PackProjectileInfo(this);
                var triggerArgs = new object[] { this };
                TriggerActionManager.Raise(Triggers.ProjectileTriggered, triggerArgs, player: Owner,
                    location: _location, targetItem: item);
            }
        }
        return result;
    }

    public override void behaviorOnCollisionWithMonster(NPC n, GameLocation location)
    {
        var farmer = this.GetLocalFarmer(location);
        if (farmer is null) return;
        if (n is not Monster monster) return;
        var damage = Game1.random.Next(Data.MinDamage, Data.MaxDamage + 1);
        location.DamageMonsterDirectly(monster, damage, farmer, DamageTypeUtils.DamageTypes[Data.DamageType]);
        piercesLeft.Value -= 1;

        var item = ItemRegistry.Create("(O)168");
        item.PackProjectileInfo(this);
        item.PackMonsterInfo(monster);
        TriggerActionManager.Raise(
            Triggers.ProjectileHitMonster,
            new object[] { monster, this },
            location: _location,
            player: Owner,
            targetItem: item
        );
    }

    public override void behaviorOnCollisionWithOther(GameLocation location)
    {
        // ignoring
    }

    public override void behaviorOnCollisionWithPlayer(GameLocation location, Farmer player)
    {
        // ignoring
    }

    public override void behaviorOnCollisionWithTerrainFeature(TerrainFeature t, Vector2 tileLocation,
        GameLocation location)
    {
        // ignoring
    }

    public override void draw(SpriteBatch b)
    {
        var scale = 4f * localScale;
        var vector2 = position.Value;
        _animator?.DispatchDraw(b, vector2, this, rotation, scale);

        if (height.Value > 0.0)
            b.Draw(Game1.shadowTexture, Game1.GlobalToLocal(Game1.viewport, vector2 + new Vector2(32f, 32f)),
                Game1.shadowTexture.Bounds, Color.White * alpha.Value * 0.75f, 0.0f,
                new Vector2(Game1.shadowTexture.Bounds.Center.X, Game1.shadowTexture.Bounds.Center.Y), 2f,
                SpriteEffects.None, (float)((vector2.Y - 1.0) / 10000.0));
    }

    public void AddDestroyListener(Action<GameLocation, Farmer> onDestroy)
    {
        _destroyListeners.Add(onDestroy);
    }

    public int GetDebrisSpawnDirection()
    {
        var yVelocityValue = yVelocity.Value;
        var xVelocityValue = xVelocity.Value;
        if (Math.Abs(yVelocityValue) >= Math.Abs(xVelocityValue)) 
            return yVelocityValue <= 0 ? FacingDirection.Down : FacingDirection.Up;
        return xVelocityValue <= 0 ? FacingDirection.Right : FacingDirection.Left;
    }

    public static CustomProjectile Launch(GameLocation loc, Vector2 position, Vector2 velocity, string projectileId, 
        ProjectileData data, Item? item = null, Action<GameLocation, Farmer>? onDestroy = null, bool destroyOnWallContact = false)
    {
        var projectile = new CustomProjectile(
            xVelocity: velocity.X, yVelocity: velocity.Y, position: position, location: loc,
            owner: Game1.player, id: projectileId, data: data, onDestroy: onDestroy, item: item,
            destroyOnWallContact: destroyOnWallContact
        );
        var angle = MathF.Atan2(velocity.Y, velocity.X) + MathF.PI / 2;
        projectile.startingRotation.Value = angle;
        projectile.Angle = angle;
        if (data.LinkEffect is not null)
        {
            if (!LinkEffectDataAsset.Data.TryGetValue(data.LinkEffect, out var linkEffect))
                Log.Error($"Unknown link effect ID: {data.LinkEffect}");
            else LinkEffectManager.BeginProjectileLink(projectile, data.LinkEffect, linkEffect);
        }
        loc.projectiles.Add(projectile);
        return projectile;
    }

    public static void Register()
    {
        Helper.Events.Player.Warped += OnWarped_DestroyOnWarp;
    }

    private static void OnWarped_DestroyOnWarp(object? sender, WarpedEventArgs e)
    {
        if (!e.IsLocalPlayer) return;
        var projectiles = e.OldLocation.projectiles
            .OfType<CustomProjectile>()
            .Where(projectile => projectile.Data.DestroyOnWarp);
        e.OldLocation.projectiles.RemoveWhere(projectiles.Contains);
    }
}
