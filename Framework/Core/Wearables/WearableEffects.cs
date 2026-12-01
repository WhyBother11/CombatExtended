using CombatExtended.Framework.Core.Buffs;
using HarmonyLib;
using StardewValley;
using StardewValley.Buffs;
using Utility = CombatExtended.Framework.Util.Utility;

namespace CombatExtended.Framework.Core.Wearables;

[HarmonyPatch]
public class WearableEffects
{
    [HarmonyPostfix]
    [HarmonyPatch(typeof(Item), nameof(Item.onEquip))]
    private static void Item_onEquip_Postfix(Item __instance)
    {
        var data = WearableTypeFacade.GetExtensionData(__instance);
        data?.ActionsOnEquip.ForEach(action => Utility.RunAndLogAction(action, $"ring '{__instance.ItemId}'"));
    }
    
    [HarmonyPostfix]
    [HarmonyPatch(typeof(Item), nameof(Item.onUnequip))]
    private static void Item_onUnequip_Postfix(Item __instance)
    {
        var data = WearableTypeFacade.GetExtensionData(__instance);
        data?.ActionsOnUnequip.ForEach(action => Utility.RunAndLogAction(action, $"ring '{__instance.ItemId}'"));
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(Item), nameof(Item.AddEquipmentEffects))]
    private static void Item_AddEquipmentEffects_Prefix(Item __instance, BuffEffects effects)
    {
        var data = WearableTypeFacade.GetExtensionData(__instance);
        if (data?.BuffAttributes is not null) 
            effects.Add(new BuffEffects(data.BuffAttributes));
        BuffExtensionEnabler.RecalculateExtraBuffAttributes(Game1.player);
    }
}
