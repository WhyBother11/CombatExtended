using System.Diagnostics.CodeAnalysis;
using CombatExtended.Framework.Data.Player.Items;
using CombatExtended.Framework.TriggersActionsGSQ.Util;
using HarmonyLib;
using StardewValley;
using StardewValley.Enchantments;
using StardewValley.Monsters;
using StardewValley.Tools;
using StardewValley.Triggers;
using Utility = CombatExtended.Framework.Util.Utility;

namespace CombatExtended.Framework.Core.Weapons;

[HarmonyPatch]
public static class WeaponSpecials
{

    [HarmonyPatch(typeof(MeleeWeapon), "doAnimateSpecialMove")]
    [HarmonyPrefix]
    private static bool MeleeWeapon_doAnimateSpecialMove_Prefix(MeleeWeapon __instance)
    {
        if (!TryGetSpecialExtensionDataWithState(__instance.ItemId, out var data)) return true;
        if (!data.PreventBase)
        {
            if (!__instance.lastUser.IsLocalPlayer) return true;
            switch (__instance.type.Value)
            {
                case MeleeWeapon.defenseSword:
                    MeleeWeapon.defenseCooldown = 1500;
                    if (__instance.lastUser.professions.Contains(28)) 
                        MeleeWeapon.defenseCooldown /= 2;
                    if (__instance.hasEnchantmentOfType<ArtfulEnchantment>()) 
                        MeleeWeapon.defenseCooldown /= 2;
                    break;
                case MeleeWeapon.club:
                    MeleeWeapon.clubCooldown = 6000;
                    if (__instance.lastUser.professions.Contains(28)) 
                        MeleeWeapon.clubCooldown /= 2;
                    if (__instance.hasEnchantmentOfType<ArtfulEnchantment>()) 
                        MeleeWeapon.clubCooldown /= 2;
                    break;
                case MeleeWeapon.dagger:
                    MeleeWeapon.daggerCooldown = 3000;
                    if (__instance.lastUser.professions.Contains(28)) 
                        MeleeWeapon.daggerCooldown /= 2;
                    if (__instance.hasEnchantmentOfType<ArtfulEnchantment>()) 
                        MeleeWeapon.daggerCooldown /= 2;
                    break;
            }
            return false;
        }
        return true;
    }
    
    [HarmonyPatch(typeof(MeleeWeapon), "doAnimateSpecialMove")]
    [HarmonyPostfix]
    private static void MeleeWeapon_doAnimateSpecialMove_Postfix(MeleeWeapon __instance)
    {
        TriggerActionManager.Raise(Triggers.SpecialUsed);
        if (!TryGetSpecialExtensionDataWithState(__instance.ItemId, out var data)) return;
        if (data.TriggerActionCondition is null || GameStateQuery.CheckConditions(data.TriggerActionCondition))
        {
            data.ActionsOnTrigger?.ForEach(action => Utility.RunAndLogAction(action, $"weapon '{__instance.ItemId}'"));
        }
    }

    [HarmonyPatch(typeof(Monster), nameof(Monster.parried))]
    [HarmonyPostfix]
    private static void Monster_parried_Postfix(Monster __instance, Farmer who)
    {
        var item = ItemRegistry.Create("(O)168");
        item.PackMonsterInfo(__instance);
        TriggerActionManager.Raise(Triggers.Parried, new object[] { __instance }, 
            location: __instance.currentLocation, player: who, targetItem: item);
    }

    private static bool TryGetSpecialExtensionDataWithState(string weaponId, 
        [MaybeNullWhen(false)]out SpecialExtensionData data)
    {
        var state = WeaponStateEnabler.GetWeaponState(weaponId);
        if (state is not WeaponStateEnabler.DefaultState)
        {
            var stateData = WeaponStateEnabler.GetWeaponStateData(weaponId, state);
            data = stateData.SpecialExtension;
            return data is not null;
        }
        return WeaponExtensionDataAsset.SpecialExtensions.TryGetValue(weaponId, out data);
    }
}
