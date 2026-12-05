using CombatExtended.Framework.Util;

namespace CombatExtended.Framework.TriggersActionsGSQ.EffectAreas;

[TriggerActionGSQToken_Holder]
public static class EffectAreaTriggers
{
    [Trigger]
    private static void EffectAreaCreated() {}
    
    [Trigger]
    private static void MonsterInEffectAreaOnCreated() {}
    
    [Trigger]
    private static void EffectAreaTriggered() {}
    
    [Trigger]
    private static void MonsterInEffectAreaOnTriggered() {}
    
    [Trigger]
    private static void EffectAreaEnded() {}
    
    [Trigger]
    private static void MonsterInEffectAreaOnEnded() {}
}
