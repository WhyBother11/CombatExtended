using CombatExtended.Framework.Core.Buffs;
using CombatExtended.Framework.Data.Player.Items;
using CombatExtended.Framework.Events.Args;
using CombatExtended.Framework.Util;
using HarmonyLib;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Tools;
using Utility = CombatExtended.Framework.Util.Utility;

namespace CombatExtended.Framework.Core.Weapons;

[HarmonyPatch]
[Registrable]
public class WeaponExtensionEnabler
{

    public static void Register()
    {
        Helper.Events.GameLoop.DayStarted += OnDayStarted_TriggerDayStartEquipped;
        Helper.Events.GameLoop.DayEnding += OnDayEnding_TriggerDayEndEquipped;
    }
    
    private static void OnDayStarted_TriggerDayStartEquipped(object? sender, DayStartedEventArgs e)
    {
        if (!Utility.TryGetCurrentWeapon(out var weapon)) return;
        if (!WeaponExtensionDataAsset.Data.TryGetValue(weapon.ItemId, out var data)) return;
        data.ActionsOnDayStart.ForEach(action => Utility.RunAndLogAction(action, $"weapon '{weapon.ItemId}'"));
        Event.RaiseWeaponEquipped(new WeaponEquippedEventArgs(weapon));
    }

    private static void OnDayEnding_TriggerDayEndEquipped(object? sender, DayEndingEventArgs e)
    {
        if (!Utility.TryGetCurrentWeapon(out var weapon)) return;
        if (!WeaponExtensionDataAsset.Data.TryGetValue(weapon.ItemId, out var data)) return;
        data.ActionsOnDayEnd.ForEach(action => Utility.RunAndLogAction(action, $"weapon '{weapon.ItemId}'"));
    }
    
    [HarmonyPostfix]
    [HarmonyPatch(typeof(Item), nameof(Item.onEquip))]
    private static void MeleeWeapon_onEquip_Postfix(Item __instance)
    {
        if (__instance is not MeleeWeapon weapon) return;
        if (!WeaponExtensionDataAsset.Data.TryGetValue(weapon.ItemId, out var data)) return;
        data.ActionsOnEquip.ForEach(action => Utility.RunAndLogAction(action, $"weapon '{weapon.ItemId}'"));
        BuffExtensionEnabler.RecalculateExtraBuffAttributes();
        Event.RaiseWeaponEquipped(new WeaponEquippedEventArgs(weapon));
    }
    
    [HarmonyPostfix]
    [HarmonyPatch(typeof(Item), nameof(Item.onUnequip))]
    private static void MeleeWeapon_onUnequip_Postfix(Item __instance)
    {
        if (__instance is not MeleeWeapon weapon) return;
        if (!WeaponExtensionDataAsset.Data.TryGetValue(weapon.ItemId, out var data)) return;
        data.ActionsOnUnequip.ForEach(action => Utility.RunAndLogAction(action, $"weapon '{weapon.ItemId}'"));
        BuffExtensionEnabler.RecalculateExtraBuffAttributes();
        Event.RaiseWeaponUnequipped(new WeaponUnequippedEventArgs(weapon));
    }
}
