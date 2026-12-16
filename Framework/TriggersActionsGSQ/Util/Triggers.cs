using CombatExtended.Framework.Util;

namespace CombatExtended.Framework.TriggersActionsGSQ.Util;

public static class Triggers
{
    public static readonly string AbilityUsed = "AbilityUsed".PrependId();
    public static readonly string AbilityEnded = "AbilityEnded".PrependId();
    public static readonly string AbilityCooldownEnded = "AbilityCooldownEnded".PrependId();
    public static readonly string AbilityTriggered = "AbilityTriggered".PrependId();
    
    public static readonly string AttackHitMonster = "AttackHitMonster".PrependId();
    public static readonly string AttackMissedMonster = "AttackMissedMonster".PrependId();
    public static readonly string AttackHitAnyMonster = "AttackHitAnyMonster".PrependId();
    public static readonly string PlayerAttacked = "PlayerAttacked".PrependId();
    
    public static readonly string MonsterBuffApplied = "MonsterBuffApplied".PrependId();
    public static readonly string MonsterBuffRemoved = "MonsterBuffRemoved".PrependId();
    public static readonly string MonsterBuffExpired = "MonsterBuffExpired".PrependId();
    public static readonly string MonsterBuffTriggered = "MonsterBuffTriggered".PrependId();
    
    public static readonly string ProjectileHitMonster = "ProjectileHitMonster".PrependId();
    public static readonly string ProjectileTriggered = "ProjectileTriggered".PrependId();
    
    public static readonly string MonsterDied = "MonsterDied".PrependId();
    
    public static readonly string SpecialUsed = "SpecialUsed".PrependId();
    public static readonly string Parried = "Parried".PrependId();
    
    public static readonly string LinkEffectTriggered = "LinkEffectTriggered".PrependId();
    public static readonly string MonsterTouchedLink = "MonsterTouchedLink".PrependId();
    
    public static readonly string EffectAreaCreated = "EffectAreaCreated".PrependId();
    public static readonly string MonsterInEffectAreaOnCreated = "MonsterInEffectAreaOnCreated".PrependId();
    public static readonly string EffectAreaTriggered = "EffectAreaTriggered".PrependId();
    public static readonly string MonsterInEffectAreaOnTriggered = "MonsterInEffectAreaOnTriggered".PrependId();
    public static readonly string EffectAreaEnded = "EffectAreaEnded".PrependId();
    public static readonly string MonsterInEffectAreaOnEnded = "MonsterInEffectAreaOnEnded".PrependId();
}