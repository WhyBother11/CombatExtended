using static CombatExtended.Framework.TriggersActionsGSQ.Util.TriggerActionGSQTokenUtils;
using CombatExtended.Framework.Data.Effects;
using CombatExtended.Framework.TriggersActionsGSQ.Util;
using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.Delegates;
using StardewValley.Monsters;

namespace CombatExtended.Framework.TriggersActionsGSQ.LinkEffects;

[TriggerActionGSQToken_Holder]
public class LinkEffectTriggerActions
{
    [TriggerAction]
    [MonsterContextAware]
    private static bool LinkMonster(string[] args, TriggerActionContext ctx, Monster? monster, out string error)
    {
        if (!ArgUtility.TryGet(args, 1, out var linkId, out error))
            return false;
        if (!LinkEffectDataAsset.Data.TryGetValue(linkId, out var linkData))
        {
            error = $"Unknown link effect ID: {linkId}.";
            return false;
        }
        if (ArgUtility.TryGet(args, 2, out var rangeId, out _))
        {
            return TryHandleRange(rangeId, null, Game1.player, out error,
                monsterHandler: m => LinkEffectManager.BeginMonsterLink(m, linkId, linkData));
        }
        if (!RequireContext(monster, out error)) return false;
        LinkEffectManager.BeginMonsterLink(monster, linkId, linkData);
        return true;
    }

    private static bool UnlinkMonster(string[] args, TriggerActionContext ctx, Monster? monster, out string error)
    {
        if (!ArgUtility.TryGet(args, 1, out var linkId, out error))
            return false;
        if (!LinkEffectDataAsset.Data.TryGetValue(linkId, out _))
        {
            error = $"Unknown link effect ID: {linkId}.";
            return false;
        }
        if (ArgUtility.TryGet(args, 2, out var rangeId, out _))
        {
            return TryHandleRange(rangeId, null, Game1.player, out error,
                monsterHandler: m => LinkEffectManager.Remove(m, linkId));
        }
        if (!RequireContext(monster, out error)) return false;
        LinkEffectManager.Remove(monster, linkId);
        return true;
    }
}