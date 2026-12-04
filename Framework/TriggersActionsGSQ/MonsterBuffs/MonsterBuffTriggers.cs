using CombatExtended.Framework.Util;

namespace CombatExtended.Framework.TriggersActionsGSQ.MonsterBuffs;

[TriggerActionGSQToken_Holder]
public static class MonsterBuffTriggers
{
    [Trigger]
    private static void MonsterBuffApplied() {}
    
    [Trigger]
    private static void MonsterBuffRemoved() {}
    
    [Trigger]
    private static void MonsterBuffExpired() {}
    
    [Trigger]
    private static void MonsterBuffEffectTriggered() {}
}
