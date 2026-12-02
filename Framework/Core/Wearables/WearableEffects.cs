using CombatExtended.Framework.Core.Buffs;
using CombatExtended.Framework.Util;
using HarmonyLib;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Buffs;
using Utility = CombatExtended.Framework.Util.Utility;

namespace CombatExtended.Framework.Core.Wearables;

[HarmonyPatch]
[Registrable]
public class WearableEffects
{

    public static void Register()
    {
        Helper.Events.GameLoop.DayStarted += OnDayStarted_TriggerDayStartEquipped;
        Helper.Events.GameLoop.DayEnding += OnDayEnding_TriggerDayEndEquipped;
    }

    private static void OnDayStarted_TriggerDayStartEquipped(object? sender, DayStartedEventArgs e)
    {
        foreach (var equippedItem in Game1.player.GetEquippedItems())
        {
            var data = WearableTypeFacade.GetExtensionData(equippedItem);
            data?.ActionsOnDayStart.ForEach(action => Utility.RunAndLogAction(
                action, $"wearable '{equippedItem.QualifiedItemId}'"));
        }
    }

    private static void OnDayEnding_TriggerDayEndEquipped(object? sender, DayEndingEventArgs e)
    {
        foreach (var equippedItem in Game1.player.GetEquippedItems())
        {
            var data = WearableTypeFacade.GetExtensionData(equippedItem);
            data?.ActionsOnDayEnd.ForEach(action => Utility.RunAndLogAction(
                action, $"wearable '{equippedItem.QualifiedItemId}'"));
        }
    }
    
    [HarmonyPostfix]
    [HarmonyPatch(typeof(Item), nameof(Item.onEquip))]
    private static void Item_onEquip_Postfix(Item __instance)
    {
        var data = WearableTypeFacade.GetExtensionData(__instance);
        data?.ActionsOnEquip.ForEach(action => Utility.RunAndLogAction(
            action, $"wearable '{__instance.QualifiedItemId}'"));
    }
    
    [HarmonyPostfix]
    [HarmonyPatch(typeof(Item), nameof(Item.onUnequip))]
    private static void Item_onUnequip_Postfix(Item __instance)
    {
        var data = WearableTypeFacade.GetExtensionData(__instance);
        data?.ActionsOnUnequip.ForEach(action => Utility.RunAndLogAction(
            action, $"wearable '{__instance.QualifiedItemId}'"));
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(Item), nameof(Item.AddEquipmentEffects))]
    private static void Item_AddEquipmentEffects_Prefix(Item __instance, BuffEffects effects)
    {
        var data = WearableTypeFacade.GetExtensionData(__instance);
        if (data?.BuffAttributes is not null) 
            effects.Add(new BuffEffects(data.BuffAttributes));
        BuffExtensionEnabler.RecalculateExtraBuffAttributes();
    }
}
