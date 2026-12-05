using CombatExtended.Framework.Data.Player;
using CombatExtended.Framework.Util;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;

namespace CombatExtended.Framework.Core.Abilities;

public class ContinuousAbility : Ability
{
    
    public const string ContinuousAbilityType = "Continuous";
    
    /// <summary>
    /// The duration time, measured in ticks.
    /// </summary>
    public int DurationTicks { get; set; }

    public int DoEffectEveryTick { get; set; }
    
    /// <summary>
    /// The elapsed amount of ticks while active and duration not ended.
    /// </summary>
    public int DurationTicksElapsed { get; set; }
    
    /// <summary>
    /// Whether this ability's effects should be disabled when associated weapon is unequipped.
    /// </summary>
    public bool EffectAttachedToWeapon { get; set; }
    
    /// <summary>
    /// The GSQ condition to execute <see cref="ActionsOnEnd"/>, if any.
    /// </summary>
    public string? EndActionCondition { get; set; }
    
    /// <summary>
    /// The list of trigger actions to execute when this ability's duration is ended.
    /// </summary>
    public List<string>? ActionsOnEnd { get; set; }
    
    /// <summary>
    /// The GSQ condition to execute <see cref="ActionsOnEffect"/>, if any.
    /// </summary>
    public string? EffectActionCondition { get; set; }
    
    /// <summary>
    /// The list of trigger actions to execute when this ability's effect is triggered.
    /// </summary>
    public List<string>? ActionsOnEffect { get; set; }
    
    public int EffectTicksElapsed { get; set; }

    public bool IsEndHandled { get; set; } = true;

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
        EffectAttachedToWeapon = data.ContinuousAbilityData.AttachedToWeapon;
        DoEffectEveryTick = data.ContinuousAbilityData.DoEffectEverySec.ToTicks();
        DurationTicksElapsed = DurationTicks;
        EndActionCondition = data.ContinuousAbilityData.EndActionCondition;
        ActionsOnEnd = data.ContinuousAbilityData.ActionsOnEnd;
        EffectActionCondition = data.ContinuousAbilityData.EffectActionCondition;
        ActionsOnEffect = data.ContinuousAbilityData.ActionsOnEffect;
    }
    
    protected override void OnTrigger(Farmer player, GameLocation location, Vector2 cursorTile, Vector2 playerTile)
    {
        DurationTicksElapsed = 0;
        IsActive = true;
        IsEndHandled = false;
    }

    /// <summary>
    /// Do effect of this ability every <see cref="DoEffectEveryTick"/>.
    /// </summary>
    /// <param name="player">The player instance.</param>
    /// <param name="location">The player's location.</param>
    public virtual void DoEffect(Farmer player, GameLocation location) {}

    /// <summary>
    /// End this ability's duration.
    /// </summary>
    /// <param name="player">The player instance.</param>
    /// <param name="location">The player's location.</param>
    public void EndDuration(Farmer player, GameLocation location)
    {
        IsActive = false;
        IsEndHandled = true;
        OnDurationEnd(player, location);
    }

    /// <summary>
    /// Raised when this ability's duration is ended, which starts cooldown elapsing.
    /// </summary>
    /// <param name="player"></param>
    /// <param name="location"></param>
    public virtual void OnDurationEnd(Farmer player, GameLocation location) {}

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
