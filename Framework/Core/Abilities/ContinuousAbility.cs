using System.Text;
using CombatExtended.Framework.Data.Player;
using CombatExtended.Framework.Util;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;

namespace CombatExtended.Framework.Core.Abilities;

/// <summary>
/// The implementation of ability that can have duration and additional effects during being active.
/// </summary>
public class ContinuousAbility : Ability
{
    
    public const string ContinuousAbilityType = "Continuous";
    
    /// <summary>
    /// The duration time, measured in ticks.
    /// </summary>
    public int DurationTicks { get; set; }
    
    /// <summary>
    /// The duration time, measured in seconds.
    /// </summary>
    public float DurationSeconds { get; set; }

    /// <summary>
    /// How often should ability be triggered, measured in ticks.
    /// <remarks>0 means ability has no additional trigger effects.</remarks>
    /// </summary>
    public int DoTriggerEveryTick { get; set; }
    
    /// <summary>
    /// The elapsed amount of ticks since last triggered.
    /// </summary>
    public int TriggerTicksElapsed { get; set; }
    
    /// <summary>
    /// The elapsed amount of ticks while active and duration not ended.
    /// </summary>
    public int DurationTicksElapsed { get; set; }
    
    /// <summary>
    /// Whether this ability's trigger effects should be disabled when associated weapon is unequipped.
    /// </summary>
    public bool AttachedToWeapon { get; set; }
    
    /// <summary>
    /// Whether this ability is currently not in the list of active abilities, but still has effects to trigger.
    /// </summary>
    public bool StashedAway { get; set; }
    
    /// <summary>
    /// The GSQ condition to execute <see cref="ActionsOnEnd"/>, if any.
    /// </summary>
    public string? EndActionCondition { get; set; }
    
    /// <summary>
    /// The list of trigger actions to execute when this ability's duration is ended.
    /// </summary>
    public List<string>? ActionsOnEnd { get; set; }
    
    /// <summary>
    /// The GSQ condition to execute <see cref="ActionsOnTrigger"/>, if any.
    /// </summary>
    public string? TriggerActionCondition { get; set; }
    
    /// <summary>
    /// The list of trigger actions to execute when this ability's effect is triggered.
    /// </summary>
    public List<string>? ActionsOnTrigger { get; set; }

    /// <summary>
    /// Whether the end of this ability was already handled.
    /// </summary>
    public bool IsEndHandled { get; set; } = true;

    /// <summary>
    /// Whether this ability is considered active.
    /// </summary>
    public bool IsActive { get; set; }

    protected ContinuousAbility(
        string id, AbilityData data) : base(id, data)
    {
        if (data.ContinuousAbilityData is null)
        {
            Log.Error($"Continuous ability '{id}' has no continuous ability data set.");
            return;
        }
        DurationTicks = data.ContinuousAbilityData.Duration.ToTicks();
        DurationSeconds = data.ContinuousAbilityData.Duration;
        AttachedToWeapon = data.ContinuousAbilityData.AttachedToWeapon;
        DoTriggerEveryTick = data.ContinuousAbilityData.DoEffectEverySec.ToTicks();
        DurationTicksElapsed = DurationTicks;
        EndActionCondition = data.ContinuousAbilityData.EndActionCondition;
        ActionsOnEnd = data.ContinuousAbilityData.ActionsOnEnd;
        TriggerActionCondition = data.ContinuousAbilityData.TriggerActionCondition;
        ActionsOnTrigger = data.ContinuousAbilityData.ActionsOnTrigger;
    }
    
    public override void Use(Farmer player, Vector2 cursorTile, Vector2 playerTile)
    {
        base.Use(player, cursorTile, playerTile);
        DurationTicksElapsed = 0;
        IsActive = true;
        IsEndHandled = false;
    }

    /// <summary>
    /// Trigger this ability every <see cref="DoTriggerEveryTick"/> ticks.
    /// </summary>
    /// <param name="player">The player instance.</param>
    public virtual void Trigger(Farmer player) {}

    /// <summary>
    /// End this ability's duration.
    /// </summary>
    /// <param name="player">The player instance.</param>
    public virtual void EndDuration(Farmer player)
    {
        IsActive = false;
        IsEndHandled = true;
    }

    public override string Update(Farmer player, int ticksElapsed)
    {
        if (IsEndHandled) 
            return base.Update(player, ticksElapsed);
        if (DurationTicksElapsed >= DurationTicks)
        {
            EndDuration(player);
            return AbilityUpdateConstants.DurationJustEnded;
        }

        if (DoTriggerEveryTick > 0 && (!AttachedToWeapon || !StashedAway))
        {
            if (TriggerTicksElapsed >= DoTriggerEveryTick)
            {
                Trigger(player);
                TriggerTicksElapsed = 0;
                DurationTicksElapsed += ticksElapsed;
                return AbilityUpdateConstants.Triggered;
            }
            TriggerTicksElapsed += ticksElapsed;
        }
        DurationTicksElapsed += ticksElapsed;
        return AbilityUpdateConstants.Active;
    }

    protected override StringBuilder AppendDescription(StringBuilder description)
    {
        return description
            .If(DurationSeconds > 0, value =>
                description.OnNewLine(string.Format(Helper.Translation.Get("string.abilities.description.duration"),
                    DurationSeconds.ToString("0.##")
                )));
    }

    public override void DrawOverlay(SpriteBatch spriteBatch, int x, int y, Color? color = null, float partToFill = -1)
    {
        if (IsActive)
        {
            base.DrawOverlay(spriteBatch, x, y, Color.Green, DurationPartToFill());
            return;
        }
        base.DrawOverlay(spriteBatch, x, y, Color.Red, -1);
    }
    
    private float DurationPartToFill() => 1 - (float)DurationTicksElapsed / DurationTicks;

    public static ContinuousAbility CreateCustom(string abilityId, AbilityData abilityData)
    {
        return new ContinuousAbility(abilityId, abilityData);
    }
}
