using CombatExtended.Framework.Core.Abilities;
using CombatExtended.Framework.Core.Weapons;
using CombatExtended.Framework.Data.Player;
using CombatExtended.Framework.Events.Args;
using CombatExtended.Framework.TriggersActionsGSQ.Abilities;
using CombatExtended.Framework.TriggersActionsGSQ.Util;
using CombatExtended.Framework.UI.Interface;
using CombatExtended.Framework.Util;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewModdingAPI.Utilities;
using StardewValley;
using StardewValley.Tools;
using StardewValley.Triggers;
using Utility = CombatExtended.Framework.Util.Utility;

namespace CombatExtended.Framework.Managers;

public class AbilityManager
{
    public static AbilityManager Instance => PerScreenInstance.Value;
    private static readonly PerScreen<AbilityManager> PerScreenInstance = new(()  => new AbilityManager());
    
    /// <summary>
    /// Used to determine how often should ability list be updated.
    /// </summary>
    public const int BaseTicks = 10;

    /// <summary>
    /// Used to store abilities tied to current weapon.
    /// </summary>
    public Dictionary<string, Ability> WeaponAbilities = new();
    
    /// <summary>
    /// Used to store previous abilities data for proper cooldown and modified ability list tracking.
    /// </summary>
    public readonly Dictionary<string, Dictionary<string, Ability>> PreviousWeaponAbilities = new();
    
    public Dictionary<string, Ability> FarmerAbilities = new();
    
    /// <summary>
    /// Current weapon, if any.
    /// </summary>
    private MeleeWeapon? _weapon;
    
    public readonly Dictionary<string, int> CooldownTicksOverrides = new();
    public readonly Dictionary<string, int> DurationTicksOverrides = new();
    
    /// <summary>
    /// Cache for <see cref="ContinuousAbility.DoEffectEveryTick"/>, adjusted for base ticks amount and converted to uint.
    /// </summary>
    private readonly Dictionary<string, int> _doContinuousEffectAdjustedTicks = new();
    
    public static void Register()
    {
        PerScreenInstance.Value = new AbilityManager();
        Helper.Events.GameLoop.UpdateTicked += PerScreenInstance.Value.OnUpdateTicked_UpdateAbilities;
        Event.OnWeaponSwitched += PerScreenInstance.Value.OnWeaponSwitched;
        Event.OnWeaponEquipped += PerScreenInstance.Value.OnWeaponEquipped;
        Event.OnWeaponUnequipped += PerScreenInstance.Value.OnWeaponUnequipped;
    }

    public static void Unregister()
    {
        Helper.Events.GameLoop.UpdateTicked -= PerScreenInstance.Value.OnUpdateTicked_UpdateAbilities;
        Event.OnWeaponSwitched -= PerScreenInstance.Value.OnWeaponSwitched;
        Event.OnWeaponEquipped -= PerScreenInstance.Value.OnWeaponEquipped;
        Event.OnWeaponUnequipped -= PerScreenInstance.Value.OnWeaponUnequipped;
    }

    /// <summary>
    /// Add ability with given <paramref name="abilityId"/> to <see cref="WeaponAbilities"/> if given <paramref name="weaponId"/>
    /// matches current weapon, or to <see cref="PreviousWeaponAbilities"/> otherwise.
    /// </summary>
    /// <param name="weaponId">The ID of weapon that should receive ability.</param>
    /// <param name="abilityId">The ID of ability to add.</param>
    public void AddWeaponAbility(string weaponId, string abilityId)
    {
        var ability = Ability.Create(abilityId);
        if (weaponId == _weapon?.ItemId)
            WeaponAbilities[ability.Id] = ability;
        else if (PreviousWeaponAbilities.TryGetValue(weaponId, out var prevAbilities))
            prevAbilities[ability.Id] = ability;
        AbilityHotbar.Hotbar().NotifyAbilitiesUpdated();
        if (CooldownTicksOverrides.TryGetValue(abilityId, out var cooldownTicks))
            ability.CooldownTicks = cooldownTicks;
        if (ability is ContinuousAbility continuousAbility)
        {
            _doContinuousEffectAdjustedTicks[continuousAbility.Id] =
                Math.Max(BaseTicks, continuousAbility.DoEffectEveryTick / BaseTicks * BaseTicks);
            if (DurationTicksOverrides.TryGetValue(continuousAbility.Id, out var durationTicks))
                continuousAbility.DurationTicks = durationTicks;
        }
    }

    /// <summary>
    /// Remove ability with given <paramref name="abilityId"/> from ability dictionary of weapon with <paramref name="weaponId"/>.
    /// </summary>
    /// <param name="weaponId">The ID of weapon that should receive ability.</param>
    /// <param name="abilityId">The ID of ability to remove.</param>
    public void RemoveWeaponAbility(string weaponId, string abilityId)
    {
        if (weaponId == _weapon?.ItemId)
            WeaponAbilities.Remove(abilityId);
        else if (PreviousWeaponAbilities.TryGetValue(weaponId, out var prevAbilities))
            prevAbilities.Remove(abilityId);
        AbilityHotbar.Hotbar().NotifyAbilitiesUpdated();
    }
    
    /// <summary>
    /// Set cooldown of ability with given <paramref name="abilityId"/>.
    /// </summary>
    /// <param name="abilityId">The ability ID.</param>
    /// <param name="cooldown">The cooldown override.</param>
    public void SetCooldown(string abilityId, float cooldown)
    {
        var cooldownTicks = cooldown.ToTicks();
        CooldownTicksOverrides[abilityId] = cooldownTicks;
        UpdateAbilityCooldowns(abilityId, cooldownTicks);
    }

    /// <summary>
    /// Restore cooldown of ability with given <paramref name="abilityId"/> to cooldown from data.
    /// </summary>
    /// <param name="abilityId">The ability point ID.</param>
    public void RestoreCooldown(string abilityId)
    {
        CooldownTicksOverrides.Remove(abilityId);
        var dataCooldownTicks = AbilityDataAsset.Data[abilityId].Cooldown.ToTicks();
        UpdateAbilityCooldowns(abilityId, dataCooldownTicks);
    }
    
    /// <summary>
    /// Set duration of continuous ability with given <paramref name="abilityId"/>.
    /// </summary>
    /// <param name="abilityId">The action point ID.</param>
    /// <param name="duration">The duration override.</param>
    public void SetDuration(string abilityId, float duration)
    {
        var data = AbilityDataAsset.Data[abilityId];
        if (data.Type != ContinuousAbility.ContinuousAbilityType)
        {
            Log.Error("Adding to ability duration when it is not continuous");
            return;
        }
        var durationTicks = duration.ToTicks();
        DurationTicksOverrides[abilityId] = durationTicks;
        UpdateAbilityDurations(abilityId, durationTicks);
    }
    
    /// <summary>
    /// Restore cooldown of ability with given <paramref name="abilityId"/> to cooldown from data.
    /// </summary>
    /// <param name="abilityId">The ability point ID.</param>
    public void RestoreDuration(string abilityId)
    {
        var data = AbilityDataAsset.Data[abilityId];
        if (data.Type != ContinuousAbility.ContinuousAbilityType)
        {
            Log.Error("Adding to ability duration when it is not continuous");
            return;
        }
        DurationTicksOverrides.Remove(abilityId);
        var durationTicks = data.ContinuousAbilityData!.Duration.ToTicks();
        UpdateAbilityDurations(abilityId, durationTicks);
    }
    
    /// <summary>
    /// Trigger given <paramref name="ability"/> by executing <see cref="Ability.Trigger"/> and raising trigger <see cref="AbilityTriggers.AbilityTriggered"/>.
    /// </summary>
    /// <param name="ability">The ability to trigger.</param>
    public void TriggerAbility(Ability ability)
    {
        if (ability.CooldownTicksElapsed < ability.CooldownTicks) return;
        var player = Game1.player;
        var playerTile = player.Tile;
        var cursorTile = Helper.Input.GetCursorPosition().Tile;
        ability.Trigger(
            player: player,
            location: player.currentLocation,
            cursorTile: cursorTile,
            playerTile: playerTile);
        RaiseAbilityTriggerAction(Triggers.AbilityTriggered, ability, player);
        HandleNativeAbilityActions(Triggers.AbilityTriggered, ability, player);
    }

    private void UpdateAbilityCooldowns(string abilityId, int cooldownTicks)
    {
        if (WeaponAbilities.TryGetValue(abilityId, out var weaponAbility))
            weaponAbility.CooldownTicks = cooldownTicks;
        foreach (var (_, prevWeaponAbilities) in PreviousWeaponAbilities)
        {
            if (prevWeaponAbilities.TryGetValue(abilityId, out var prevWeaponAbility))
                prevWeaponAbility.CooldownTicks = cooldownTicks;
        }
        if (FarmerAbilities.TryGetValue(abilityId, out var farmerAbility))
            farmerAbility.CooldownTicks = cooldownTicks;
    }
    
    private void UpdateAbilityDurations(string abilityId, int durationTicks)
    {
        if (WeaponAbilities.TryGetValue(abilityId, out var weaponAbility) && 
            weaponAbility is ContinuousAbility weaponContinuousAbility)
            weaponContinuousAbility.DurationTicks = durationTicks;
        foreach (var (_, prevWeaponAbilities) in PreviousWeaponAbilities)
        {
            if (prevWeaponAbilities.TryGetValue(abilityId, out var prevWeaponAbility) &&
                prevWeaponAbility is ContinuousAbility prevWeaponContinuousAbility)
                prevWeaponContinuousAbility.DurationTicks = durationTicks;
        }
        if (FarmerAbilities.TryGetValue(abilityId, out var farmerAbility) &&
            farmerAbility is ContinuousAbility farmerContinuousAbility)
            farmerContinuousAbility.DurationTicks = durationTicks;
    }

    private void OnWeaponEquipped()
    {
        if (PreviousWeaponAbilities.TryGetValue(_weapon!.ItemId, out var abilities))
        {
            // weapon still has tracked data, restore it
            WeaponAbilities = abilities;
            PreviousWeaponAbilities.Remove(_weapon.ItemId);
        }
        else
        {
            var weaponAbilities = _weapon.GetAbilityDictionary();
            // weapon was not equipped yet or its cooldowns were reset
            WeaponAbilities = weaponAbilities;
            foreach (var ability in weaponAbilities.Values)
            {
                if (ability is ContinuousAbility continuousAbility)
                    _doContinuousEffectAdjustedTicks[continuousAbility.Id] =
                        Math.Max(BaseTicks, continuousAbility.DoEffectEveryTick / BaseTicks * BaseTicks);
            }
        }
        AbilityHotbar.Hotbar().NotifyAbilitiesUpdated();
    }

    private void OnWeaponEquipped(object? sender, WeaponEquippedEventArgs e)
    {
        _weapon = e.Equipped;
        OnWeaponEquipped();
    }

    private void OnWeaponUnequipped()
    {
        foreach (var continuousAbility in WeaponAbilities.Values.OfType<ContinuousAbility>())
        {
            // stop effect if ability is attached to the weapon
            if (continuousAbility.EffectAttachedToWeapon)
            {
                if (DurationTicksOverrides.TryGetValue(continuousAbility.Id, out var durationTicks))
                    continuousAbility.DurationTicksElapsed = durationTicks;
                else continuousAbility.DurationTicksElapsed = continuousAbility.DurationTicks;
            }
        }
        // save to track cooldowns
        PreviousWeaponAbilities[_weapon!.ItemId] = WeaponAbilities;
    }
    
    private void OnWeaponUnequipped(object? sender, WeaponUnequippedEventArgs e)
    {
        //PreviousWeaponAbilities[e.Unequipped.ItemId] = WeaponAbilities;
        OnWeaponUnequipped();
        WeaponAbilities = new Dictionary<string, Ability>();
        _weapon = null;
        AbilityHotbar.Hotbar().NotifyAbilitiesUpdated();
    }
    
    private void OnWeaponSwitched(object? sender, WeaponSwitchedEventArgs e)
    {
        OnWeaponUnequipped();
        _weapon = e.Equipped;
        OnWeaponEquipped();
    }

    private void OnUpdateTicked_UpdateAbilities(object? sender, UpdateTickedEventArgs e)
    {
        if (!e.IsMultipleOf(BaseTicks) || !Context.IsPlayerFree) return;
        var player = Game1.player;
        // not to cause illegal state exception
        List<(string, Ability, Farmer)> triggers = new ();
        List<Action> actions = new();
        
        foreach (var (_, ability) in WeaponAbilities)
        {
            HandleAbility(ability, player, triggers, actions, true);
        }
        
        // update all previous weapon abilities cooldowns and trigger continuous effects
        foreach (var (_, abilities) in PreviousWeaponAbilities)
        {
            foreach (var (_, ability) in abilities)
            {
                HandleAbility(ability, player, triggers, actions);
            }
        }
        triggers.ForEach(tr =>
        {
            RaiseAbilityTriggerAction(tr.Item1, tr.Item2, tr.Item3);
            HandleNativeAbilityActions(tr.Item1, tr.Item2, tr.Item3);
        });
        actions.ForEach(a => a.Invoke());
    }

    private void HandleAbility(Ability ability, Farmer player,
        List<(string, Ability, Farmer)> triggers,
        List<Action> actions, bool activeWeapon = false)
    {
        if (ability is ContinuousAbility continuousAbility)
        {
            var isActive = continuousAbility.DurationTicksElapsed < continuousAbility.DurationTicks;
            if (isActive && continuousAbility.DoEffectEveryTick > 0 &&
                (!activeWeapon || !continuousAbility.EffectAttachedToWeapon) &&
                continuousAbility.DurationTicksElapsed % _doContinuousEffectAdjustedTicks[continuousAbility.Id] == 0)
            {
                actions.Add(() => continuousAbility.DoEffect(player, player.currentLocation));
                triggers.Add((Triggers.AbilityEffectTriggered, continuousAbility, player));
            }
            // if end was not handled, handle it and start cooldown elapsing
            if (!isActive && !continuousAbility.IsEndHandled)
            {
                actions.Add(() => continuousAbility.EndDuration(player, player.currentLocation));
                triggers.Add((Triggers.AbilityEnded, continuousAbility, player));
                return;
            }
            continuousAbility.DurationTicksElapsed += BaseTicks;
            if (isActive) return;
        }
        // for continuous ability cooldown elapsing started
        if (!(ability.CooldownTicksElapsed < ability.CooldownTicks) && !ability.IsCooldownEndHandled)
        {
            actions.Add(() => ability.EndCooldown(player, player.currentLocation));
            triggers.Add((Triggers.AbilityCooldownEnded, ability, player));
            return;
        }
        ability.CooldownTicksElapsed += BaseTicks;
    }

    /// <summary>
    /// Raise given <paramref name="ability"/> related <paramref name="trigger"/> for <paramref name="player"/>.
    /// </summary>
    /// <param name="trigger">The trigger to raise.</param>
    /// <param name="ability">The ability whose info to use.</param>
    /// <param name="player">The player for whom trigger is raised.</param>
    private static void RaiseAbilityTriggerAction(string trigger, Ability ability, Farmer player)
    {
        var playerTile = player.Tile;
        var cursorTile = Helper.Input.GetCursorPosition().Tile;
        var triggerArgs = new object[] { ability, cursorTile, playerTile };
        var item = ItemRegistry.Create("(O)168");
        item.PackAbilityInfo(ability);
        
        TriggerActionManager.Raise(trigger, triggerArgs, player.currentLocation, player, item);
    }

    private static void HandleNativeAbilityActions(string trigger, Ability ability, Farmer player)
    {
        var (condition, triggerActions) = trigger switch
        {
            _ when trigger == Triggers.AbilityTriggered => (ability.TriggerActionCondition,
                ability.ActionsOnTrigger),
            _ when trigger == Triggers.AbilityCooldownEnded => (ability.CooldownEndActionCondition,
                ability.ActionsOnCooldownEnd),
            _ when trigger == Triggers.AbilityEnded && ability is ContinuousAbility continuousAbility =>
                (continuousAbility.EndActionCondition, continuousAbility.ActionsOnEnd),
            _ when trigger == Triggers.AbilityEffectTriggered && ability is ContinuousAbility continuousAbility =>
                (continuousAbility.EffectActionCondition, continuousAbility.ActionsOnEffect),
            _ => throw new ArgumentException($"Unknown trigger {trigger}, bonk the author.")
        };
        if (triggerActions is not null)
        {
            var shouldRun = true;
            if (condition is not null)
                shouldRun = GameStateQuery.CheckConditions(condition);
            if (shouldRun)
                triggerActions.ForEach(action => Utility.RunAndLogAction(action, $"ability '{ability.Id}'"));
        }
    }
}
