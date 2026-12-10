namespace CombatExtended.Framework.Core.Monsters.Buffs;

/// <summary>
/// The constants for results of <see cref="MonsterBuff.Update"/>.
/// </summary>
public static class MonsterBuffUpdateConstants
{
    /// <summary>
    /// The monster buff was ended, do nothing with it.
    /// </summary>
    public const string AlreadyEnded = "AlreadyEnded";

    /// <summary>
    /// The monster buff was ended, but its end result was not yet handled.
    /// </summary>
    public const string JustEnded = "JustEnded";

    /// <summary>
    /// The monster buff was triggered.
    /// </summary>
    public const string Triggered = "Triggered";

    /// <summary>
    /// The monster buff is still active.
    /// </summary>
    public const string Active = "Active";
}