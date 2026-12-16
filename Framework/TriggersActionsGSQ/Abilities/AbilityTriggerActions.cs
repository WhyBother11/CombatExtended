using CombatExtended.Framework.Data.Player;
using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.Delegates;

namespace CombatExtended.Framework.TriggersActionsGSQ.Abilities;

[TriggerActionGSQToken_Holder]
public static class AbilityTriggerActions
{
    [TriggerAction]
    private static bool AddAbility(string[] args, TriggerActionContext ctx, out string error)
    {
        if (!ArgUtility.TryGet(args, 1, out var abilityId, out error)) 
            return false;
        ArgUtility.TryGetOptional(args, 2, out var weaponId, out _);

        if (!AbilityDataAsset.Exists(abilityId))
        {
            error = $"Unknown ability ID: '{abilityId}'.";
            return false;
        }
        if (weaponId is not null) 
            AbilityManager.AddWeaponAbility(weaponId, abilityId);
        else AbilityManager.AddPlayerAbility(abilityId);
        return true;
    }

    [TriggerAction]
    private static bool RemoveAbility(string[] args, TriggerActionContext ctx, out string error)
    {
        if (!ArgUtility.TryGet(args, 1, out var abilityId, out error)) 
            return false;
        ArgUtility.TryGetOptional(args, 2, out var weaponId, out _);
        if (!AbilityDataAsset.Exists(abilityId))
        {
            error = $"Unknown ability ID: '{abilityId}'.";
            return false;
        }
        if (weaponId is not null) 
            AbilityManager.RemoveWeaponAbility(weaponId, abilityId);
        else AbilityManager.RemovePlayerAbility(abilityId);
        return true;
    }

    #region AlterAbilities
    
    [TriggerAction]
    private static bool SetAbilityCooldown(string[] args, TriggerActionContext ctx, out string error)
    {
        if (!ArgUtility.TryGet(args, 1, out var abilityId, out error) ||
            !ArgUtility.TryGetFloat(args, 2, out var cooldown, out error))
        {
            return false;
        }
        if (!AbilityDataAsset.Exists(abilityId))
        {
            error = $"Unknown ability ID: '{abilityId}'.";
            return false;
        }
        if (cooldown < 0)
        {
            error = $"Negative cooldown: '{cooldown}'.";
            return false;
        }
        
        AbilityManager.SetCooldown(abilityId, cooldown);
        return true;
    }
    
    [TriggerAction]
    private static bool RestoreAbilityCooldown(string[] args, TriggerActionContext ctx, out string error)
    {
        if (!ArgUtility.TryGet(args, 1, out var abilityId, out error))
        {
            return false;
        }
        if (!AbilityDataAsset.Exists(abilityId))
        {
            error = $"Unknown ability ID: '{abilityId}'.";
            return false;
        }
        
        AbilityManager.RestoreCooldown(abilityId);
        return true;
    }
    
    [TriggerAction]
    private static bool SetAbilityDuration(string[] args, TriggerActionContext ctx, out string error)
    {
        if (!ArgUtility.TryGet(args, 1, out var abilityId, out error) ||
            !ArgUtility.TryGetFloat(args, 2, out var duration, out error))
        {
            return false;
        }
        if (!AbilityDataAsset.Exists(abilityId))
        {
            error = $"Unknown ability ID: '{abilityId}'.";
            return false;
        }
        
        AbilityManager.SetDuration(abilityId, duration);
        return true;
    }
    
    [TriggerAction]
    private static bool RestoreAbilityDuration(string[] args, TriggerActionContext ctx, out string error)
    {
        if (!ArgUtility.TryGet(args, 1, out var abilityId, out error))
        {
            return false;
        }
        if (!AbilityDataAsset.Exists(abilityId))
        {
            error = $"Unknown ability ID: '{abilityId}'.";
            return false;
        }
        
        AbilityManager.RestoreDuration(abilityId);
        return true;
    }
    #endregion
}
