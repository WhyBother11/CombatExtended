using CombatExtended.Framework.Util;

namespace CombatExtended.Framework.TriggersActionsGSQ.LinkEffects;

[TriggerActionGSQToken_Holder]
public class LinkEffectTriggers
{
    [Trigger]
    private static void LinkEffectTriggered() {}
    
    [Trigger]
    private static void MonsterTouchedLink() {}
}