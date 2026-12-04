namespace CombatExtended.Framework.TriggersActionsGSQ.Util;

[AttributeUsage(AttributeTargets.Method)]
public class SequenceAware : Attribute { }

[AttributeUsage(AttributeTargets.Method)]
public class MonsterContextAware : Attribute { }

[AttributeUsage(AttributeTargets.Method)]
public class DamageContextAware : Attribute { }
