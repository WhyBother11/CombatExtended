using CombatExtended.Framework.Core.Weapons;
using CombatExtended.Framework.Data.Player.Items;
using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.Delegates;
using StardewValley.Tools;

namespace CombatExtended.Framework.TriggersActionsGSQ.Weapons;

[TriggerActionGSQToken_Holder]
public static class WeaponTriggerActions
{
    
    /// <summary>
    /// Trigger action to change weapon state for provided weapon ID to provided value, or restore default if <c>_default</c> was provided.
    /// </summary>
    /// <param name="args">Trigger actions args.</param>
    /// <param name="ctx"><see cref="TriggerActionContext"/>.</param>
    /// <param name="error">The error if ran unsuccessfully.</param>
    /// <returns>Whether trigger action was ran successfully.</returns>
    [TriggerAction]
    private static bool SetWeaponState(string[] args, TriggerActionContext ctx, out string error)
    {
        if (!ArgUtility.TryGet(args, 1, out var weaponId, out error) ||
            !ArgUtility.TryGet(args, 2, out var state, out error))
        {
            return false;
        }

        if (state is not WeaponStateEnabler.DefaultState &&
            (!WeaponExtensionDataAsset.WeaponStates.TryGetValue(weaponId, out var states) ||
            !states.ContainsKey(state)))
        {
            return false;
        }
        var weapons = Game1.player.Items.OfType<MeleeWeapon>()
            .Where(weapon => weapon.ItemId == weaponId).ToList();
        if (state is WeaponStateEnabler.DefaultState)
            weapons.ForEach(WeaponStateEnabler.RestoreToDefault);
        else
            weapons.ForEach(weapon => WeaponStateEnabler.ApplyState(weapon, state));
        return true;
    }
}
