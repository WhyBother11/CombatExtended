using CombatExtended.Framework.Data.Player.Items;
using HarmonyLib;
using StardewValley.Objects;

namespace CombatExtended.Framework.Core.Wearables;

[HarmonyPatch]
public class CustomRings
{
    [HarmonyPostfix]
    [HarmonyPatch(typeof(Ring), nameof(Ring.GetsEffectOfRing))]
    public static void Ring_GetsEffectOfRing_Postfix(Ring __instance, string ringId, ref bool __result)
    {
        if (__result) return;
        __result = RingExtensionDataAsset.InvertedRingEffects.TryGetValue(ringId, out var rings) &&
                   rings.Any(inverted => inverted == __instance.ItemId);
    }
}
