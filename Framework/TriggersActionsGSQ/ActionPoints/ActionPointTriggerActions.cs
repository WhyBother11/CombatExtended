using CombatExtended.Framework.Data.Player;
using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.Delegates;

namespace CombatExtended.Framework.TriggersActionsGSQ.ActionPoints;

[TriggerActionGSQToken_Holder]
public class ActionPointTriggerActions
{

    /// <summary>
    /// Add provided amount of action points to the provided actin point.
    /// </summary>
    /// <param name="args">The trigger action args.</param>
    /// <param name="ctx"><see cref="TriggerActionContext"/>.</param>
    /// <param name="error">The error if ran unsuccessfully.</param>
    /// <returns>Whether trigger action was ran successfully.</returns>
    [TriggerAction]
    private static bool AddActionPoints(string[] args, TriggerActionContext ctx, out string error)
    {
        if (!ArgUtility.TryGet(args, 1, out var actionPointId, out error) ||
            !ArgUtility.TryGetInt(args, 2, out var amount, out error))
        {
            return false;
        }
        ArgUtility.TryGetOptionalBool(args, 3, out var capped, out _, true);

        if (!ActionPointDataAsset.Exists(actionPointId))
        {
            error = $"Unknown action point ID: '{actionPointId}'.";
            return false;
        }
        ActionPointManager.AddActionPoint(actionPointId, amount, capped);
        return true;
    }

    [TriggerAction]
    private static bool EnableActionPoint(string[] args, TriggerActionContext ctx, out string error)
    {
        if (!ArgUtility.TryGet(args, 1, out var actionPointId, out error))
        {
            return false;
        }
        if (!ActionPointDataAsset.Exists(actionPointId))
        {
            error = $"Unknown action point ID: '{actionPointId}'.";
            return false;
        }
        ActionPointManager.EnableActionPoint(actionPointId);
        return true;
    }
    
    [TriggerAction]
    private static bool DisableActionPoint(string[] args, TriggerActionContext ctx, out string error)
    {
        if (!ArgUtility.TryGet(args, 1, out var actionPointId, out error))
        {
            return false;
        }
        if (!ActionPointDataAsset.Exists(actionPointId))
        {
            error = $"Unknown action point ID: '{actionPointId}'.";
            return false;
        }
        ActionPointManager.DisableActionPoint(actionPointId);
        return true;
    }

    #region AlterActionsPoints
    [TriggerAction]
    private static bool SetReplenishTime(string[] args, TriggerActionContext ctx, out string error)
    {
        if (!ArgUtility.TryGet(args, 1, out var actionPointId, out error) ||
            !ArgUtility.TryGetFloat(args, 2, out var replenishTime, out error)) return false;

        if (!ActionPointDataAsset.Data.ContainsKey(actionPointId))
        {
            error = $"Unknown action point ID: '{actionPointId}'.";
            return false;
        }
        if (replenishTime < 0)
        {
            error = $"Negative replenish time: '{replenishTime}'.";
            return false;
        }
        ActionPointManager.SetReplenishTime(actionPointId, replenishTime);
        return true;
    }

    [TriggerAction]
    private static bool RestoreReplenishTime(string[] args, TriggerActionContext ctx, out string error)
    {
        if (!ArgUtility.TryGet(args, 1, out var actionPointId, out error))
            return false;
        if (!ActionPointDataAsset.Data.ContainsKey(actionPointId))
        {
            error = $"Unknown action point ID: '{actionPointId}'.";
            return false;
        }
        ActionPointManager.RestoreReplenishTime(actionPointId);
        return true;
    }
    
    [TriggerAction]
    private static bool SetMaxAmount(string[] args, TriggerActionContext ctx, out string error)
    {
        if (!ArgUtility.TryGet(args, 1, out var actionPointId, out error) ||
            !ArgUtility.TryGetInt(args, 2, out var maxAmount, out error))
        {
            return false;
        }
        if (!ActionPointDataAsset.Exists(actionPointId))
        {
            error = $"Unknown action point ID: '{actionPointId}'.";
            return false;
        }
        ActionPointManager.SetMaxAmount(actionPointId, maxAmount);
        return true;
    }
    
    [TriggerAction]
    private static bool RestoreMaxAmount(string[] args, TriggerActionContext ctx, out string error)
    {
        if (!ArgUtility.TryGet(args, 1, out var actionPointId, out error))
        {
            return false;
        }
        if (!ActionPointDataAsset.Exists(actionPointId))
        {
            error = $"Unknown action point ID: '{actionPointId}'.";
            return false;
        }
        ActionPointManager.RestoreMaxAmount(actionPointId);
        return true;
    }
    #endregion
}
