namespace CombatExtended.Framework.Core.Abilities;

public static class AbilityUpdateConstants
{
    public const string CooldownEnded = "Cooldown Ended";
    
    public const string CooldownJustEnded = "CooldownJustEnded";

    /// <summary>
    /// The ability duration was ended, but its end result was not yet handled.
    /// </summary>
    public const string DurationJustEnded = "DurationJustEnded";

    /// <summary>
    /// The ability was triggered.
    /// </summary>
    public const string Triggered = "Triggered";

    /// <summary>
    /// The ability is still active.
    /// </summary>
    public const string Active = "Active";
}
