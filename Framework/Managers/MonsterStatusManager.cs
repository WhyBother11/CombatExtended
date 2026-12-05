using System.Runtime.CompilerServices;
using CombatExtended.Framework.Core.Monsters;
using CombatExtended.Framework.Core.Monsters.Statuses;
using CombatExtended.Framework.TriggersActionsGSQ.Util;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Monsters;

namespace CombatExtended.Framework.Managers;

public class MonsterStatusManager
{
    /// <summary>
    /// How often should monsters status dictionary be updated.
    /// </summary>
    public const int BaseTicks = 10;
    
    /// <summary>
    /// How often should status conditions be checked.
    /// </summary>
    public const int ConditionCheckTicks = 30;
    
    /// <summary>
    /// Single source of truth for all conditional monster statuses.
    /// </summary>
    public readonly ConditionalWeakTable<Monster, Dictionary<string, MonsterStatus>> MonsterStatuses = new();
    
    public void Register()
    {
        Helper.Events.GameLoop.UpdateTicked += OnUpdateTicked_CheckStatuses;
    }
    
    public void Unregister()
    {
        Helper.Events.GameLoop.UpdateTicked -= OnUpdateTicked_CheckStatuses;
    }

    private void OnUpdateTicked_CheckStatuses(object? sender, UpdateTickedEventArgs e)
    {
        if (!e.IsMultipleOf(BaseTicks) || !Context.IsPlayerFree || !Context.IsMainPlayer) return;
        // handle status effects
        foreach (var (monster, statuses) in MonsterStatuses)
        {
            foreach (var (id, status) in statuses)
            {
                if (status.DoEffectEveryTick > 0)
                {
                    if (status.EffectTicksElapsed >= status.DoEffectEveryTick)
                    {
                        status.DoEffect(monster, monster.currentLocation);
                        status.EffectTicksElapsed = 0;
                    }
                    status.EffectTicksElapsed += BaseTicks;
                }
            }
        }
        
        if (!e.IsMultipleOf(ConditionCheckTicks)) return;
        
        // check status apply and removal conditions
        foreach (var loc in Helper.Multiplayer.GetActiveLocations())
        {
            // kinda culling
            foreach (var farmer in loc.farmers)
            {
                var bounds = new Rectangle(
                    (int)farmer.Position.X - 1920, (int)farmer.Position.Y - 1080, 
                    2 * 1920, 2 * 1080
                );
                var monsters = new List<Monster>();
                foreach (var monster in loc.characters.OfType<Monster>())
                {
                    if (!ShouldMonsterStatusCheckBeHandled(monster, bounds))
                    {
                        MonsterStatuses.Remove(monster);
                        continue;
                    }
                    monsters.Add(monster);
                }
                foreach (var monster in monsters)
                {
                    var monsterStatuses = MonsterStatuses.GetValue(monster, _ => new Dictionary<string, MonsterStatus>());
                    var allStatuses = monster.GetDataMonsterStatuses();
                    var item = ItemRegistry.Create("(O)168");
                    item.PackMonsterInfo(monster);
                    foreach (var (id, statusData) in allStatuses)
                    {
                        var conditionCheck = GameStateQuery.CheckConditions(statusData.Condition,
                            location: monster.currentLocation, player: Game1.player, targetItem: item);
                        var hasStatus = monsterStatuses.ContainsKey(id);
                        if (conditionCheck && !hasStatus)
                        {
                            var status = MonsterStatus.Create(id);
                            monsterStatuses.Add(id, status);
                            status.Apply(monster, monster.currentLocation);
                        }
                        else if (!conditionCheck && hasStatus)
                        {
                            if (monsterStatuses.Remove(id, out var status)) 
                                status.Remove(monster, monster.currentLocation);
                        }
                    }
                }
            }
        }
        return;

        bool ShouldMonsterStatusCheckBeHandled(Monster monster, Rectangle bounds)
        {
            var monsterPosition = monster.Position;
            return bounds.Contains(monsterPosition);
        }
    }
}
