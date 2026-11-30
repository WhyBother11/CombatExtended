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
    public static void Item_onEquip_Postfix(Item __instance)
    {
        if (!WearableTypeExtensions.TryGetTypeFromItem(__instance, out var type)) return;
        var data = type.Value.GetExtensionData(__instance.ItemId);
        data?.ActionsOnEquip.ForEach(action => Utility.RunAndLogAction(action, $"ring '{__instance.ItemId}'"));
    }
    
    [HarmonyPostfix]
    [HarmonyPatch(typeof(Item), nameof(Item.onUnequip))]
    public static void Item_onUnequip_Postfix(Item __instance)
    {
        if (!WearableTypeExtensions.TryGetTypeFromItem(__instance, out var type)) return;
        var data = type.Value.GetExtensionData(__instance.ItemId);
        data?.ActionsOnUnequip.ForEach(action => Utility.RunAndLogAction(action, $"ring '{__instance.ItemId}'"));
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(Item), nameof(Item.AddEquipmentEffects))]
    public static void Item_AddEquipmentEffects_Prefix(Item __instance, BuffEffects effects)
    {
        if (!WearableTypeExtensions.TryGetTypeFromItem(__instance, out var type)) return;
        var data = type.Value.GetExtensionData(__instance.ItemId);
        if (data is null || data.BuffAttributes is null) return;
        effects.Add(new BuffEffects(data.BuffAttributes));
    }
}
