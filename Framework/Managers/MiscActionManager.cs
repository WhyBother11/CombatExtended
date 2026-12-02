using System.Collections.Immutable;
using CombatExtended.Framework.Util;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewModdingAPI.Utilities;

namespace CombatExtended.Framework.Managers;

/// <summary>
/// Manager to handle various cooldowns not tied to anything in particular.
/// </summary>
public class MiscActionManager
{
    public static MiscActionManager Instance => PerScreenInstance.Value;
    private static readonly PerScreen<MiscActionManager> PerScreenInstance = new(()  => new MiscActionManager());
    
    public const int BaseTicks = 15;

    private readonly Dictionary<string, int> _cooldownTimers = new ();
    public ImmutableDictionary<string, int> CooldownTimers => _cooldownTimers.ToImmutableDictionary();
    
    private readonly Dictionary<string, (string, int)> _repeatActions = new ();
    
    public static void Register()
    {
        PerScreenInstance.Value = new MiscActionManager();
        Helper.Events.GameLoop.UpdateTicked += PerScreenInstance.Value.OnUpdateTicked_HandleTimers;
    }
    
    public static void Unregister()
    {
        Helper.Events.GameLoop.UpdateTicked -= PerScreenInstance.Value.OnUpdateTicked_HandleTimers;
    }

    /// <summary>
    /// Register <paramref name="timeSeconds"/> cooldown for arbitrary action with given <paramref name="id"/>.
    /// </summary>
    /// <param name="id">The ID that the cooldown action should have.</param>
    /// <param name="timeSeconds">The cooldown in seconds.</param>
    public void RegisterCooldownAction(string id, float timeSeconds)
    {
        _cooldownTimers.TryAdd(id, timeSeconds.ToTicks());
    }

    /// <summary>
    /// Register <paramref name="timeSeconds"/> timer for arbitrary repeatable action with given <paramref name="id"/>.
    /// </summary>
    /// <param name="id">The ID that the cooldown action should have.</param>
    /// <param name="timeSeconds">The timer for action to repeat in seconds.</param>
    /// <param name="action">The trigger action to execute.</param>
    public void RegisterRepeatAction(string id, float timeSeconds, string action)
    {
        _repeatActions.TryAdd(id, (action, timeSeconds.ToTicks()));
    }

    public void UnregisterRepeatAction(string id)
    {
        _repeatActions.Remove(id);
    }

    /// <summary>
    /// Iterate over timers, decrement them and remove all expired timers.
    /// </summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e"><see cref="UpdateTickedEventArgs"/>.</param>
    private void OnUpdateTicked_HandleTimers(object? sender, UpdateTickedEventArgs e)
    {
        if (!e.IsMultipleOf(BaseTicks) || !Context.IsPlayerFree) return;
        var cooldownTimersToRemove = new List<string>();
        foreach (var (id, time) in _cooldownTimers)
        {
            if (time <= 0) cooldownTimersToRemove.Add(id);
            else _cooldownTimers[id] -= BaseTicks;
        }
        cooldownTimersToRemove.ForEach(id => _cooldownTimers.Remove(id));
        
        foreach (var (id, (action, time)) in _repeatActions)
        {
            if (time <= 0) Utility.RunAndLogAction(action, $"repeat action '{id}'");
            else _repeatActions[id] = (action, time - BaseTicks);
        }
    }
}
