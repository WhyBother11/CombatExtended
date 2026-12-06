using System.Runtime.CompilerServices;
using CombatExtended.Framework.Core.Areas;
using CombatExtended.Framework.Core.Areas.Ranges;
using CombatExtended.Framework.Core.Monsters.Statuses;
using CombatExtended.Framework.TriggersActionsGSQ.Util;
using CombatExtended.Framework.Util;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Monsters;
using Utility = CombatExtended.Framework.Util.Utility;

namespace CombatExtended.Framework.Managers.EffectAreas;

public class HostEffectAreaManager : IEffectAreaManager
{
    
    /// <summary>
    /// How often should monsters status dictionary be updated.
    /// </summary>
    public const int BaseTicks = 10;
    
    private readonly Dictionary<string, List<EffectArea>> _effectAreas = new();
    
    private readonly ConditionalWeakTable<Monster, Dictionary<string, MonsterStatus>> _monsterStatuses = new();
     
    public void Register()
    {
        Helper.Events.GameLoop.UpdateTicked += OnUpdateTicked_CheckCharactersWithin;
    }
    
    public void Unregister()
    {
        Helper.Events.GameLoop.UpdateTicked -= OnUpdateTicked_CheckCharactersWithin;
    }

    public void CreateArea(string areaId, GameLocation loc, Vector2? specialTile = null,
        string? creator = null, string? creatorId = null)
    {
        var area = EffectArea.Create(areaId, specialTile);
        if (creator is not null && creatorId is not null)
        {
            Character? charCreator = creator switch
            {
                "player" => Game1.GetPlayer(long.Parse(creatorId)),
                "monster" => loc.characters.FirstOrDefault(npc => npc is Monster mon && mon.GetCharacterId() == creatorId),
                _ => throw new ArgumentException($"Unknown buff applier type '{creator}'")
            };
            area.CreatedBy = charCreator;
        }
        area.Location = loc;
        if (!_effectAreas.TryAdd(areaId, new List<EffectArea> { area })) 
            _effectAreas[areaId].Add(area);
        area.Start();
        RangeUtil.GetAffectedByRange(loc, area.Range, out var affectedFarmers, 
            out var affectedMonsters);
        RaiseTriggersForEffectArea(Triggers.EffectAreaCreated, Triggers.MonsterInEffectAreaOnCreated,
            area, affectedMonsters);
    }

    private void OnUpdateTicked_CheckCharactersWithin(object? sender, UpdateTickedEventArgs e)
    {
        if (!e.IsMultipleOf(BaseTicks) || !Context.IsPlayerFree || !Context.IsMainPlayer) return;
        
        foreach (var (id, effectAreas) in _effectAreas)
        {
            foreach (var effectArea in effectAreas)
            {
                if (effectArea.IsDurationEndHandled) continue;
                RangeUtil.GetAffectedByRange(effectArea.Location!, effectArea.Range, out var affectedFarmers, 
                    out var affectedMonsters);
                if (effectArea.TicksElapsed >= effectArea.DurationTicks)
                {
                    RaiseTriggersForEffectArea(Triggers.EffectAreaEnded, Triggers.MonsterInEffectAreaOnEnded,
                        effectArea, affectedMonsters);
                    effectArea.End();
                    continue;
                }
                effectArea.TicksElapsed += BaseTicks;
                if (effectArea.DoEffectEveryTick > 0)
                {
                    if (effectArea.EffectTicksElapsed >= effectArea.DoEffectEveryTick)
                    {
                        RaiseTriggersForEffectArea(Triggers.EffectAreaTriggered, Triggers.MonsterInEffectAreaOnTriggered,
                            effectArea, affectedMonsters);
                        effectArea.DoEffect(affectedFarmers, affectedMonsters);
                        effectArea.EffectTicksElapsed = 0;
                    }
                    effectArea.EffectTicksElapsed += BaseTicks;
                }
                // check monster statuses to apply to monsters in area
                if (effectArea.MonsterStatuses.Count is 0) return;
                foreach (var monster in affectedMonsters)
                {
                    // apply monster statuses
                    foreach (var monsterStatus in effectArea.MonsterStatuses)
                    {
                        var monsterStatuses = 
                            _monsterStatuses.GetValue(monster, _ => new Dictionary<string, MonsterStatus>());
                        if (monsterStatuses.ContainsKey(monsterStatus.Id)) continue;
                        if (monsterStatus.Condition is not null)
                        {
                            var item = ItemRegistry.Create("(O)168");
                            item.PackMonsterInfo(monster);
                            var player = effectArea.CreatedBy as Farmer ?? Game1.player;
                            if (GameStateQuery.CheckConditions(monsterStatus.Condition, monster.currentLocation, player, item))
                            {
                                monsterStatus.Apply(monster);
                                monsterStatuses.Add(monsterStatus.Id, monsterStatus);
                            }
                            continue;
                        }
                        monsterStatus.Apply(monster);
                        monsterStatuses.Add(monsterStatus.Id, monsterStatus);
                    }
                }
                foreach (var prevAffectedMonster in effectArea.AffectedMonsters)
                {
                    if (!affectedMonsters.Contains(prevAffectedMonster))
                    {
                        foreach (var monsterStatus in effectArea.MonsterStatuses)
                        {
                            var monsterStatuses =
                                _monsterStatuses.GetValue(prevAffectedMonster, _ => new Dictionary<string, MonsterStatus>());
                            if (monsterStatuses.Remove(monsterStatus.Id)) 
                                monsterStatus.Remove(prevAffectedMonster);
                        }
                    }
                }
                effectArea.AffectedMonsters = affectedMonsters;
            }
        }
    }

    private static void RaiseTriggersForEffectArea(string triggerPlayer, string triggerMonster, EffectArea area, 
        List<Monster> affectedMonsters)
    {
        if (area.CreatedBy is not Farmer player) return;
        var isMain = player.UniqueMultiplayerID == Game1.player.UniqueMultiplayerID;
        var monsterIds = affectedMonsters.Select(m => m.GetCharacterId()).ToList();
        var loc = area.Location!;
        if (isMain)
        {
            Utility.RaiseEffectAreaTrigger(triggerPlayer, loc);
            foreach (var affectedMonster in affectedMonsters)
            {
                Utility.RaiseEffectAreaTrigger(triggerMonster, loc, affectedMonster);
            }
        }
        else
        {
            var playerMessage = new EffectAreaTriggerMessage(triggerPlayer, new List<string>(), loc.Name);
            Helper.Multiplayer.SendMessage(playerMessage, Messages.EffectAreaTriggerMessageType, new []{ Id }, 
                new []{ player.UniqueMultiplayerID });
            var monsterMessage = new EffectAreaTriggerMessage(triggerMonster, monsterIds, loc.Name);
            Helper.Multiplayer.SendMessage(monsterMessage, Messages.EffectAreaTriggerMessageType, new []{ Id }, 
                new []{ player.UniqueMultiplayerID });
        }
    }
}
