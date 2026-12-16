using CombatExtended.Framework.Core.Misc.ActionPoints;
using CombatExtended.Framework.Core.Weapons;
using CombatExtended.Framework.Data.Player;
using CombatExtended.Framework.Data.Player.Items;
using CombatExtended.Framework.Events.Args;
using CombatExtended.Framework.UI.Interface;
using CombatExtended.Framework.Util;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewModdingAPI.Utilities;
using StardewValley.TokenizableStrings;

namespace CombatExtended.Framework.Managers;

/// <summary>
/// Manager to handle action points.
/// </summary>
public class ActionPointManager
{
    public static ActionPointManager Instance => PerScreenInstance.Value;
    private static readonly PerScreen<ActionPointManager> PerScreenInstance = new(()  => new ActionPointManager());
    
    /// <summary>
    /// Used to determine how often should action point replenish time be handled.
    /// </summary>
    public const int BaseTicks = 20;
    
    /// <summary>
    /// Used to store all active and not hidden action points.
    /// </summary>
    private Dictionary<string, ActionPoint> AllActionPoints { get; } = new ();
    
    public Dictionary<string, ActionPoint> ActionPoints => AllActionPoints
        .Where(kvp => _hidden.Contains(kvp.Key))
        .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);

    private HashSet<string> _hidden = new();
    
    /// <summary>
    /// Used to store action point amount when it is disabled to restore later.
    /// </summary>
    private readonly Dictionary<string, int> _savedActionPointAmounts = new();
    
    private readonly Dictionary<string, int> _replenishTimeTicksOverrides = new ();
    private readonly Dictionary<string, int> _maxAmountOverrides = new ();

    public static void Register()
    {
        PerScreenInstance.Value = new ActionPointManager();
        Helper.Events.GameLoop.UpdateTicked += PerScreenInstance.Value.OnUpdateTicked_HandleActionPointReplenish;
        Helper.Events.Content.LocaleChanged += PerScreenInstance.Value.OnLocaleChanged_UpdateActionPointDisplay;
        Event.OnWeaponEquipped += PerScreenInstance.Value.OnWeaponEquipped_EnableActionPoints;
        Event.OnWeaponUnequipped += PerScreenInstance.Value.OnWeaponUnequipped_HideActionPoints;
    }

    public static void Unregister()
    {
        Helper.Events.GameLoop.UpdateTicked -= PerScreenInstance.Value.OnUpdateTicked_HandleActionPointReplenish;
        Helper.Events.Content.LocaleChanged -= PerScreenInstance.Value.OnLocaleChanged_UpdateActionPointDisplay;
        Event.OnWeaponEquipped -= PerScreenInstance.Value.OnWeaponEquipped_EnableActionPoints;
        Event.OnWeaponUnequipped -= PerScreenInstance.Value.OnWeaponUnequipped_HideActionPoints;
    }

    /// <summary>
    /// Add directly given <paramref name="amount"/> to action points with given <paramref name="id"/>.
    /// </summary>
    /// <param name="id">The action point ID.</param>
    /// <param name="amount">The amount to add.</param>
    /// <param name="capped">Whether result action point amount should be capped by its maximum amount.</param>
    public void AddActionPoint(string id, int amount, bool capped = true)
    {
        if (!AllActionPoints.TryGetValue(id, out var actionPoint)) return;
        if (amount >= 0) actionPoint.Add(amount, capped);
        else actionPoint.Spend(Math.Abs(amount));
    }

    /// <summary>
    /// Get current action points for given <paramref name="id"/>, or <c>0</c> if it is not being handled.
    /// </summary>
    /// <param name="id">The action point ID</param>
    /// <returns>The amount of action points.</returns>
    public int GetActionPointAmount(string id)
    {
        if (AllActionPoints.TryGetValue(id, out var actionPoint))
            return actionPoint.CurrentAmount;
        return 0;
    }

    /// <summary>
    /// Enable action point to start showing and handling it.
    /// </summary>
    /// <param name="id">The action point ID</param>
    /// <param name="overrideAmount">The amount of points that should override amount from data.</param>
    public void EnableActionPoint(string id, int overrideAmount = -1)
    {
        var actionPoint = ActionPoint.Create(id);
        // if max amount overriden while action point was not enabled
        if (_maxAmountOverrides.TryGetValue(id, out var maxAmount))
        {
            actionPoint.MaxAmount = maxAmount;
            _maxAmountOverrides.Remove(id);
        }
        // restore saved previous amount if present
        if (_savedActionPointAmounts.TryGetValue(id, out var amount))
        {
            actionPoint.CurrentAmount = amount;
            _savedActionPointAmounts.Remove(Id);
        }
        if (overrideAmount >= 0)
            actionPoint.CurrentAmount = overrideAmount;
        AllActionPoints[id] = actionPoint;
        _hidden.Remove(id);
        ActionPointIcons.Icons().NotifyActionPointsUpdated();
    }
    
    /// <summary>
    /// Disable action point to hide it and stop handling.
    /// </summary>
    /// <param name="id">The action point ID.</param>
    public void DisableActionPoint(string id)
    {
        if (AllActionPoints.Remove(id, out var removed)) 
            _savedActionPointAmounts[id] = removed.CurrentAmount;
        _hidden.Remove(id);
        ActionPointIcons.Icons().NotifyActionPointsUpdated();
    }

    public void HideActionPoint(string id)
    {
        _hidden.Add(id);
    }
    
    /// <summary>
    /// Override replenish time of action point with given <paramref name="id"/>.
    /// </summary>
    /// <param name="id">The action point ID.</param>
    /// <param name="replenishTime">The replenish time override.</param>
    public void SetReplenishTime(string id, float replenishTime)
    {
        _replenishTimeTicksOverrides[id] = replenishTime.ToTicks();
    }

    /// <summary>
    /// Override max amount of action point with given <paramref name="id"/>.
    /// </summary>
    /// <param name="id">The action point ID.</param>
    /// <param name="maxAmount">The max amount override.</param>
    public void SetMaxAmount(string id, int maxAmount)
    {
        if (AllActionPoints.TryGetValue(id, out var actionPoint))
            actionPoint.MaxAmount = maxAmount;
        else _maxAmountOverrides[id] = maxAmount;
    }

    /// <summary>
    /// Restore max amount of action point with given <paramref name="id"/> to max amount from <see cref="ActionPointDataAsset"/>.
    /// </summary>
    /// <param name="id">The action point ID.</param>
    public void RestoreMaxAmount(string id)
    {
        _maxAmountOverrides.Remove(id);
        if (AllActionPoints.TryGetValue(id, out var actionPoint))
            actionPoint.MaxAmount = ActionPointDataAsset.Data[id].MaxAmount;
    }

    /// <summary>
    /// Restore replenish time of action point with given <paramref name="id"/> to replenish time from <see cref="ActionPointDataAsset"/>.
    /// </summary>
    /// <param name="id">The action point ID.</param>
    public void RestoreReplenishTime(string id)
    {
        _replenishTimeTicksOverrides.Remove(id);
        if (AllActionPoints.TryGetValue(id, out var actionPoint))
            actionPoint.ReplenishTimeTicks = ActionPointDataAsset.Data[id].ReplenishTime.ToTicks();
    }

    /// <summary>
    /// When weapon is equipped, enable all of its action points defined in <see cref="WeaponExtensionDataAsset"/>.
    /// </summary>
    /// <param name="sender">Event sender.</param>
    /// <param name="e"><see cref="WeaponEquippedEventArgs"/>.</param>
    private void OnWeaponEquipped_EnableActionPoints(object? sender, WeaponEquippedEventArgs e)
    {
        e.Equipped.GetActionPoints().ForEach(ap => EnableActionPoint(ap.Id));
        ActionPointIcons.Icons().NotifyActionPointsUpdated();
    }
    
    /// <summary>
    /// When weapon is unequipped, disable all of its action points defined in <see cref="WeaponExtensionDataAsset"/>.
    /// </summary>
    /// <param name="sender">Event sender.</param>
    /// <param name="e"><see cref="WeaponUnequippedEventArgs"/>.</param>
    private void OnWeaponUnequipped_HideActionPoints(object? sender, WeaponUnequippedEventArgs e)
    {
        e.Unequipped.GetActionPoints().ForEach(ap => HideActionPoint(ap.Id));
        ActionPointIcons.Icons().NotifyActionPointsUpdated();
    }
    
    /// <summary>
    /// Handle replenishing of all action points that have their replenish time defined or modified.
    /// </summary>
    /// <param name="sender">Event sender.</param>
    /// <param name="e"><see cref="UpdateTickedEventArgs"/>.</param>
    private void OnUpdateTicked_HandleActionPointReplenish(object? sender, UpdateTickedEventArgs e)
    {
        if (!e.IsMultipleOf(BaseTicks) || !Context.IsPlayerFree) return;
        
        foreach (var (_, ap) in AllActionPoints)
        {
            var replenishTimeTicks = _replenishTimeTicksOverrides.GetValueOrDefault(ap.Id, ap.ReplenishTimeTicks);
            // should not be replenished
            if (replenishTimeTicks <= 0) continue;
            if (ap.ReplenishTicksElapsed >= replenishTimeTicks && 
                (ap.ReplenishInInventory || 
                 Utility.TryGetCurrentWeapon(out var weapon) && weapon.ItemId == ap.Weapon?.ItemId))
            {
                ap.Replenish();
            }
            else ap.ReplenishTicksElapsed += BaseTicks;
        }
    }

    private void OnLocaleChanged_UpdateActionPointDisplay(object? sender, LocaleChangedEventArgs e)
    {
        foreach (var (_, ap) in AllActionPoints)
        {
            var data = ActionPointDataAsset.Data[ap.Id];
            ap.DisplayName = TokenParser.ParseText(data.DisplayName);
            ap.Description = TokenParser.ParseText(data.Description);
        }
    }
}
