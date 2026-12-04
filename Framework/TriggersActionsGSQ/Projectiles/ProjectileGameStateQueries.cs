using static CombatExtended.Framework.TriggersActionsGSQ.Util.TriggerActionGSQTokenUtils;
using CombatExtended.Framework.TriggersActionsGSQ.Util;
using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.Delegates;

namespace CombatExtended.Framework.TriggersActionsGSQ.Projectiles;

[TriggerActionGSQToken_Holder]
public static class ProjectileGameStateQueries
{
    
    public static readonly string ProjectileIdItemKey = "Projectile_Id".PrependId();
    public static readonly string ProjectilePiercesItemKey = "Projectile_Pierces".PrependId();
    
    [GSQ]
    private static bool PROJECTILE_ID(string[] query, GameStateQueryContext context)
    {
        if (!TryGetMultipleTillEnd(query, 1, out var projectiles, out var error) ||
            !RequireContextModData(context.TargetItem?.modData, ProjectileIdItemKey, out var id,
                "Projectile", out error))
        {
            return GameStateQuery.Helpers.ErrorResult(query, error);
        }
        return projectiles.Contains(id);
    }
}
