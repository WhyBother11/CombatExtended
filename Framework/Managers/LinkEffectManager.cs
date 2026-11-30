using System.Runtime.CompilerServices;
using CombatExtended.Framework.Core.Misc.LinkEffect;
using CombatExtended.Framework.Core.Misc.LinkEffect.Impl;
using CombatExtended.Framework.Core.Projectiles;
using CombatExtended.Framework.Data;
using CombatExtended.Framework.Data.Effects;
using CombatExtended.Framework.TriggersActionsGSQ.Util;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewModdingAPI.Utilities;
using StardewValley;
using StardewValley.Monsters;
using StardewValley.Triggers;

namespace CombatExtended.Framework.Managers;

public class LinkEffectManager
{
    public static LinkEffectManager Instance => PerScreenInstance.Value;
    private static readonly PerScreen<LinkEffectManager> PerScreenInstance = new(()  => new LinkEffectManager());
    
    public const int BaseTicks = 20;
    
    public readonly Dictionary<object, Dictionary<string, LinkEffect>> Links = new();
    
    private readonly ConditionalWeakTable<Monster, Dictionary<string, int>> _monsterTouchEffectTimers = new();
    
    private readonly Dictionary<string, int> _doEffectAdjustedTicks = new();

    public static void Register()
    {
        PerScreenInstance.Value = new LinkEffectManager();
        Helper.Events.GameLoop.UpdateTicked += PerScreenInstance.Value.OnUpdateTicked;
        Helper.Events.Player.Warped += PerScreenInstance.Value.OnWarped_ClearLinks;
    }

    public static void Unregister()
    {
        Helper.Events.GameLoop.UpdateTicked -= PerScreenInstance.Value.OnUpdateTicked;
        Helper.Events.Player.Warped -= PerScreenInstance.Value.OnWarped_ClearLinks;
    }
    
    /// <summary>
    /// Register creating link between the player and <paramref name="projectile"/>.
    /// </summary>
    /// <param name="projectile">The projectile to create link with.</param>
    /// <param name="linkId">The link to create.</param>
    /// <param name="data">The link effect data.</param>
    public void BeginProjectileLink(CustomProjectile projectile, string linkId, LinkEffectData data)
    {
        var link = new ProjectileLinkEffect(linkId, data, projectile);
        projectile.AddDestroyListener((_, _) => { Links.Remove(projectile); });
        
        if (!Links.TryAdd(projectile, new Dictionary<string, LinkEffect> { { linkId, link } })) 
            Links[projectile][linkId] = link;
    }

    /// <summary>
    /// Register creating link between the player and <paramref name="monster"/>.
    /// </summary>
    /// <param name="monster">The monster to create link with.</param>
    /// <param name="linkId">The link to create.</param>
    /// <param name="data">The link effect data.</param>
    public void BeginMonsterLink(Monster monster, string linkId, LinkEffectData data)
    {
        var link = new MonsterLinkEffect(monster, linkId, data);
        if (link.DoMonsterEffectEveryTick > 0) 
            _doEffectAdjustedTicks[linkId] = Math.Max(BaseTicks, link.DoMonsterEffectEveryTick / BaseTicks * BaseTicks);
        if (!Links.TryAdd(monster, new Dictionary<string, LinkEffect> { { linkId, link } }))
        {
            var index = Links.Count % 5;
            var offset = index switch
            {
                <= 0 => Vector2.Zero,
                1 => new Vector2(-monster.GetBoundingBox().Width / 4f, 0),
                2 => new Vector2(0, -monster.GetBoundingBox().Height / 4f),
                3 => new Vector2(monster.GetBoundingBox().Width / 4f, 0),
                >= 4 => new Vector2(0, monster.GetBoundingBox().Height / 4f),
            };
            link.Offset = offset;
            Links[monster][linkId] = link;
        }
    }
    
    /// <summary>
    /// Manually remove link specified by <paramref name="linkId"/> between the player and <paramref name="target"/>, if it exists.
    /// </summary>
    /// <param name="target">The entity whose links should be removed.</param>
    /// <param name="linkId">The ID of link effect that should be removed.</param>
    public void Remove(object target, string linkId)
    {
        if (Links.TryGetValue(target, out var links))
            links.Remove(linkId);
    }

    private void OnUpdateTicked(object? sender, UpdateTickedEventArgs e)
    {
        if (!e.IsMultipleOf(BaseTicks) || !Context.IsPlayerFree) return;
        // checking for link effects on linked monsters
        foreach (var (entity, links) in Links)
        {
            if (entity is not Monster monster) continue;
            foreach (var (_, link) in links)
            {
                link.TicksElapsed += BaseTicks;
                if (_doEffectAdjustedTicks.TryGetValue(link.Id, out var adjustedTicks))
                {
                    if (link.TicksElapsed % adjustedTicks == 0)
                        RaiseLinkEffectTrigger(Triggers.LinkEffectTriggered, link.Id, monster);
                }
            }
        }
        if (!Links.Any()) return;
        // link touch effect elapsing
        foreach (var (_, timers) in _monsterTouchEffectTimers)
        {
            foreach (var (id, _) in timers)
            {
                timers[id] -= BaseTicks;
            }
        }
        // link touch effect triggering
        foreach (var monster in Game1.player.currentLocation.characters.OfType<Monster>())
        {
            foreach (var (entity, links) in Links)
            {
                if (entity == monster) continue;
                foreach (var (id, link) in links)
                {
                    if (link.DoMonsterTouchEffectEveryTick <= 0) continue;
                    var timers = _monsterTouchEffectTimers.GetValue(monster, _ => new Dictionary<string, int>());
                    if (timers.TryGetValue(id, out var timer) && timer > 0) continue;
                    if (link.GetHitBox()
                        .Any(rect =>
                        {
                            var box = Game1.GlobalToLocal(Game1.viewport, monster.GetBoundingBox());
                            return box.Intersects(rect);
                        }))
                    {
                        RaiseLinkEffectTrigger(Triggers.MonsterTouchedLink, link.Id, monster);
                        timers[id] = link.DoMonsterTouchEffectEveryTick;
                    }
                }
            }
        }
    }

    private void OnWarped_ClearLinks(object? sender, WarpedEventArgs e)
    {
        if (!e.IsLocalPlayer) return;
        Links.Clear();
        _monsterTouchEffectTimers.Clear();
    }

    private static void RaiseLinkEffectTrigger(string trigger, string linkId, Monster monster)
    {
        var item = ItemRegistry.Create(linkId);
        item.PackMonsterInfo(monster);
        TriggerActionManager.Raise(trigger, new object[]{ monster }, monster.currentLocation, Game1.player, item);
    }

    public static IEnumerable<KeyValuePair<int, LinkEffectManager>> GetAll() => PerScreenInstance.GetActiveValues();
}
