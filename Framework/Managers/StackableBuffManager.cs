using CombatExtended.Framework.Core.Buffs;
using CombatExtended.Framework.Data;
using CombatExtended.Framework.Data.Player;
using CombatExtended.Framework.UI.Vanilla;
using CombatExtended.Framework.Util;
using HarmonyLib;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewModdingAPI.Utilities;
using StardewValley;
using StardewValley.Buffs;
using StardewValley.GameData.Buffs;

namespace CombatExtended.Framework.Managers;

/// <summary>
/// Manager to handle player stackable buffs.
/// </summary>
[HarmonyPatch]
public class StackableBuffManager
{
    public static StackableBuffManager Instance => PerScreenInstance.Value;
    private static readonly PerScreen<StackableBuffManager> PerScreenInstance = new(()  => new StackableBuffManager());

    private const int BaseTicks = 20;
    
    private readonly Dictionary<string, int> _buffStacks = new ();
    
    private readonly Dictionary<string, int> _buffMaxStacks = new ();
    
    private readonly Dictionary<string, LinkedList<int>> _buffTimers = new ();

    public static void Register()
    {
        PerScreenInstance.Value = new StackableBuffManager();
        Helper.Events.GameLoop.UpdateTicked += PerScreenInstance.Value.OnUpdateTicked_HandleIndependentBuffStacks;
    }
    
    public static void Unregister()
    {
        Helper.Events.GameLoop.UpdateTicked -= PerScreenInstance.Value.OnUpdateTicked_HandleIndependentBuffStacks;
    }

    /// <summary>
    /// Try to register added stack to a buff if stack amount is lower than max stacks.
    /// </summary>
    /// <param name="buffId">ID of buff</param>
    public void RegisterAddedStack(string buffId)
    {
        var currentStacks = GetStacks(buffId);
        var isIndependentStacking = BuffExtensionDataAsset.Data[buffId].StackableData?.IndependentStacks ?? false;
        var buffData = DataLoader.Buffs(Game1.content)[buffId];
        if (currentStacks >= GetMaxStacks(buffId))
        {
            if (!isIndependentStacking) return;
            _buffTimers[buffId].RemoveFirst();
            var duration = buffData.Duration.CheckIfIndefiniteAndModify(v => v.MillisToTicks());
            _buffTimers[buffId].AddLast(duration);
            return;
        }
        if (currentStacks == 0)
        {
            BuffStackDisplay.StartTracking(buffId, () => GetStacks(buffId));
            if (isIndependentStacking) 
                _buffTimers[buffId] = new LinkedList<int>();
        }
        _buffStacks[buffId] = currentStacks + 1;
        
        if (isIndependentStacking)
        {
            _buffTimers[buffId].AddLast(buffData.Duration.MillisToTicks());
        }
    }

    /// <summary>
    /// Register that buff with given <paramref name="buffId"/> expired.
    /// </summary>
    /// <param name="buffId">ID of expired buff.</param>
    public void RegisterBuffExpiration(string buffId)
    {
        _buffStacks.Remove(buffId);
        _buffMaxStacks.Remove(buffId);
        _buffTimers.Remove(buffId);
        BuffStackDisplay.StopTracking(buffId);
    }
    
    /// <summary>
    /// Get current stacks of buff with given <paramref name="buffId"/>.
    /// <remarks>If buff is not stackable, <c>1</c> is returned if buff is present, <c>0</c> otherwise</remarks>.
    /// </summary>
    /// <param name="buffId">Buff ID.</param>
    /// <returns>Buff stack amount.</returns>
    public int GetStacks(string buffId) => _buffStacks.GetValueOrDefault(
        buffId, BuffExtensionDataAsset.Data[buffId].StackableData is not null ? 0 :
        (Game1.player.hasBuff(buffId) ? 1 : 0));

    /// <summary>
    /// Get max stacks of buff with given <paramref name="buffId"/>, accounting for any changes to its max stacks.
    /// </summary>
    /// <remarks>For non-stackable buffs <c>1</c> is returned.</remarks>
    /// <param name="buffId">Buff ID.</param>
    /// <returns>Buff max stack amount.</returns>
    public int GetMaxStacks(string buffId)
    {
        var maxStacks = _buffMaxStacks.GetValueOrDefault(buffId,
            BuffExtensionDataAsset.Data[buffId].StackableData?.MaxStacks ?? 1);
        return maxStacks.CheckIfIndefiniteAndModify(v => v);
    }

    /// <summary>
    /// Dynamically change max stack amount for buff with given <paramref name="buffId"/>
    /// </summary>
    /// <param name="buffId">Buff ID.</param>
    /// <param name="newLimit">New max stack amount for buff.</param>
    public void ChangeStackLimit(string buffId, int newLimit)
    {
        _buffMaxStacks[buffId] = newLimit;
        if (_buffStacks.TryGetValue(buffId, out var stacks))
            _buffStacks[buffId] = Math.Min(stacks, newLimit);
    }

    /// <summary>
    /// Iterate over buff timers, decrement them and update stack amount for independently stackable buffs.
    /// </summary>
    /// <param name="sender">Event sender.</param>
    /// <param name="e">See <see cref="UpdateTickedEventArgs"/>.</param>
    private void OnUpdateTicked_HandleIndependentBuffStacks(object? sender, UpdateTickedEventArgs e)
    {
        if (!e.IsMultipleOf(BaseTicks) || !Context.IsPlayerFree) return;
        foreach (var (buffId, timers) in _buffTimers)
        {
            var stackAmount = 0;
            // why no Int for reference type smh
            for (var node = timers.First; node is not null; node = node.Next)
            {
                node.Value -= BaseTicks;
                if (node.Value > 0) stackAmount += 1;
            }
            // due to rounding or not quite accurate first 20 tick deduction it may display 0 stacks for a little which is awkward so max is used
            _buffStacks[buffId] = Math.Max(1, stackAmount);
        }
    }

    #region ImplPatches
    [HarmonyPatch(typeof(BuffManager), nameof(BuffManager.Apply))]
    [HarmonyPostfix]
    private static void BuffManager_Apply_Postfix(Buff buff)
    {
        if (!BuffExtensionDataAsset.Data.TryGetValue(buff.id, out var data) || data.StackableData is null) return;
        ModBindings.StackableBuffManager.RegisterAddedStack(buff.id);
        if (data.StackableData.AttributesPerStack is null && data.StackableData.ExtraAttributesPerStack is null) return;
        var effectiveStacks = ModBindings.StackableBuffManager.GetStacks(buff.id) - 1;
        if (effectiveStacks <= 0) return;
        var attributes = data.StackableData.AttributesPerStack;
        if (attributes is not null)
        {
            var resultAttributes = new BuffAttributesData
            {
                Attack = attributes.Attack * effectiveStacks,
                AttackMultiplier = attributes.AttackMultiplier * effectiveStacks,
                CombatLevel = attributes.CombatLevel * effectiveStacks,
                CriticalChanceMultiplier = attributes.CriticalChanceMultiplier * effectiveStacks,
                CriticalPowerMultiplier = attributes.CriticalPowerMultiplier * effectiveStacks,
                Defense = attributes.Defense * effectiveStacks,
                FarmingLevel = attributes.FarmingLevel * effectiveStacks,
                FishingLevel = attributes.FishingLevel * effectiveStacks,
                ForagingLevel = attributes.ForagingLevel * effectiveStacks,
                Immunity = attributes.Immunity * effectiveStacks,
                KnockbackMultiplier = attributes.KnockbackMultiplier * effectiveStacks,
                LuckLevel = attributes.LuckLevel * effectiveStacks,
                MagneticRadius = attributes.MagneticRadius * effectiveStacks,
                MaxStamina = attributes.MaxStamina * effectiveStacks,
                MiningLevel = attributes.MiningLevel * effectiveStacks,
                Speed = attributes.Speed * effectiveStacks,
                WeaponPrecisionMultiplier = attributes.WeaponPrecisionMultiplier * effectiveStacks,
                WeaponSpeedMultiplier = attributes.WeaponSpeedMultiplier * effectiveStacks
            };
            buff.effects.Add(new BuffEffects(resultAttributes));
        }

        var extraAttributes = data.StackableData.ExtraAttributesPerStack;
        if (extraAttributes is not null)
        {
            var resultExtraAttributes = new ExtraBuffAttributesData
            {
                ArmorClass = extraAttributes.ArmorClass * effectiveStacks,
                FlatCriticalChance = extraAttributes.FlatCriticalChance * effectiveStacks,
                FlatCriticalMultiplier = extraAttributes.FlatCriticalMultiplier * effectiveStacks,
            };
            buff.AddExtraBuffEffects(resultExtraAttributes);
        }
    }

    [HarmonyPatch(typeof(Buff), nameof(Buff.update))]
    [HarmonyPostfix]
    private static void Buff_update_Postfix(Buff __instance, bool __result)
    {
        if (!__result || !BuffExtensionDataAsset.Data.TryGetValue(__instance.id, out _)) return;
        ModBindings.StackableBuffManager.RegisterBuffExpiration(__instance.id);
    }
    #endregion
}
