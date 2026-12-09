using System.Text;
using CombatExtended.Framework.Core.Abilities.Impl;
using CombatExtended.Framework.Core.Areas.Ranges;
using CombatExtended.Framework.Data.Areas;
using CombatExtended.Framework.Data.Player;
using CombatExtended.Framework.Util;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.TokenizableStrings;

namespace CombatExtended.Framework.Core.Abilities;

/// <summary>
/// The base class for abilities.
/// </summary>
public class Ability
{
    
    /// <summary>
    /// The unique ID for this ability.
    /// </summary>
    public string Id { get; protected set; }
    
    /// <summary>
    /// The name that should be displayed for this ability.
    /// </summary>
    public string DisplayName { get; set; }
    
    /// <summary>
    /// The raw description for this ability from its data.
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// The cooldown time, measured in ticks.
    /// </summary>
    public int CooldownTicks { get; set; }
    
    /// <summary>
    /// The cooldown time, measured in seconds.
    /// </summary>
    public float CooldownSeconds { get; set; }
    
    /// <summary>
    /// The texture used to draw icon for this ability.
    /// </summary>
    public Texture2D Texture { get; set; }
    
    /// <summary>
    /// The sprite index for icon of this ability within <see cref="Texture"/>.
    /// </summary>
    public int SpriteIndex { get; set; }
    
    /// <summary>
    /// The range that should be displayed while this ability should be highlighted.
    /// </summary>
    public string? HighlightRangeId { get; set; }
    
    /// <summary>
    /// The GSQ condition to execute <see cref="ActionsOnTrigger"/>, if any.
    /// </summary>
    public string? TriggerActionCondition { get; set; }

    /// <summary>
    /// The list of trigger actions to execute when this ability is triggered.
    /// </summary>
    public List<string>? ActionsOnTrigger { get; set; }

    /// <summary>
    /// The GSQ condition to execute <see cref="ActionsOnCooldownEnd"/>, if any.
    /// </summary>
    public string? CooldownEndActionCondition { get; set; }
    
    /// <summary>
    /// The list of trigger actions to execute when this ability's cooldown is ended.
    /// </summary>
    public List<string>? ActionsOnCooldownEnd { get; set; }

    /// <summary>
    /// The elapsed amount of ticks while on cooldown.
    /// </summary>
    public int CooldownTicksElapsed { get; set; }

    /// <summary>
    /// Whether this ability's cooldown was handled so it should not be handled again.
    /// </summary>
    public bool IsCooldownEndHandled { get; private set; } = true;
    
    protected Ability(string id, AbilityData data)
    {
        Id = id;
        DisplayName = TokenParser.ParseText(data.DisplayName);
        Description = TokenParser.ParseText(data.Description);
        CooldownTicks = data.Cooldown.ToTicks();
        CooldownSeconds = data.Cooldown;
        Texture = Helper.GameContent.Load<Texture2D>(data.Texture);
        SpriteIndex = data.SpriteIndex;
        CooldownTicksElapsed = CooldownTicks;
        HighlightRangeId = data.HighlightRangeId;
        TriggerActionCondition = data.TriggerActionCondition;
        ActionsOnTrigger = data.ActionsOnTrigger;
        CooldownEndActionCondition = data.CooldownEndActionCondition;
        ActionsOnCooldownEnd = data.ActionsOnCooldownEnd;
    }

    /// <summary>
    /// Get affected by this ability tiles, so they can be highlighted.
    /// </summary>
    /// <param name="player">The player instance.</param>
    /// <param name="location">The player's location.</param>
    /// <param name="cursorTile">The tile of cursor.</param>
    /// <param name="playerTile">The tile of player.</param>
    /// <returns>The set of tiles to highlight.</returns>
    public virtual HashSet<Vector2> GetHighlightedTiles(Farmer player, GameLocation location, Vector2 cursorTile,
        Vector2 playerTile) => RangeUtil.GetTilesFromRelative(GetRelativeTiles(), cursorTile, playerTile);

    /// <summary>
    /// Trigger this ability, starting cooldown elapsing and doing actions on trigger.
    /// </summary>
    /// <param name="player">The player instance.</param>
    /// <param name="location">The player's location.</param>
    /// <param name="cursorTile">The tile of cursor.</param>
    /// <param name="playerTile">The tile of player.</param>
    public void Trigger(Farmer player, GameLocation location, Vector2 cursorTile, Vector2 playerTile)
    {
        IsCooldownEndHandled = false;
        CooldownTicksElapsed = 0;
        OnTrigger(player, location, cursorTile, playerTile);
    }
    
    /// <summary>
    /// Raised when this ability is triggered.
    /// </summary>
    /// <param name="player">The player instance.</param>
    /// <param name="location">The player's location.</param>
    /// <param name="cursorTile">The tile of cursor.</param>
    /// <param name="playerTile">The tile of player.</param>
    protected virtual void OnTrigger(Farmer player, GameLocation location, Vector2 cursorTile, Vector2 playerTile) {}

    /// <summary>
    /// End this ability's cooldown.
    /// </summary>
    /// <param name="player">The player instance.</param>
    /// <param name="location">The player's location.</param>
    public void EndCooldown(Farmer player, GameLocation location)
    {
        IsCooldownEndHandled = true;
        OnCooldownEnded(player, location);
    }
    
    /// <summary>
    /// Raised when this ability's cooldown is ended, and it's available to be triggered again.
    /// </summary>
    /// <param name="player">The player instance.</param>
    /// <param name="location">The player's location.</param>
    protected virtual void OnCooldownEnded(Farmer player, GameLocation location) {}

    public string GetDescription()
    {
        var description = new StringBuilder(Description)
            .If(CooldownSeconds > 0, value =>
                value.OnNewLine(string.Format(Helper.Translation.Get("string.abilities.description.cooldown"),
                    CooldownSeconds.ToString("0.##")
                )));
        return AppendDescription(description).ToString();
    }

    protected virtual StringBuilder AppendDescription(StringBuilder description)
    {
        return description;
    }

    /// <summary>
    /// Draw icon for this ability in the hotbar.
    /// </summary>
    /// <param name="spriteBatch"><see cref="SpriteBatch"/>.</param>
    /// <param name="x">The screen X coordinate for top left corner of ability icon.</param>
    /// <param name="y">The screen Y coordinate for top left corner of ability icon.</param>
    public virtual void DrawInHotbar(SpriteBatch spriteBatch, int x, int y)
    {
        const int abilitySize = 16;
        const float scale = 4f;
        var abilitySourceRect = Game1.getSourceRectForStandardTileSheet(Texture, SpriteIndex, 
            abilitySize, abilitySize);
        spriteBatch.Draw(Texture, new Vector2(x, y), abilitySourceRect, scale: scale);
        DrawOverlay(spriteBatch, x, y, Color.Red);
    }

    /// <summary>
    /// Draw overlay on top of this ability's icon.
    /// </summary>
    /// <param name="spriteBatch"><see cref="SpriteBatch"/>.</param>
    /// <param name="x">The screen X coordinate for top left corner of ability icon.</param>
    /// <param name="y">The screen Y coordinate for top left corner of ability icon.</param>
    /// <param name="color">The default overlay of static colour.</param>
    /// <param name="partToFill">How much of ability rectangle should be overlayed with <paramref name="color"/>.</param>
    public virtual void DrawOverlay(SpriteBatch spriteBatch, int x, int y, Color? color = null, float partToFill = -1)
    {
        if (IsCooldownEndHandled || color is null) return;
        const int abilitySize = 16;
        const int scale = 4;
        if (partToFill is -1) 
            partToFill = CooldownPartToFill();
        var fillHeight = partToFill * abilitySize * scale;
        var fillPosition = new Vector2(x, y + abilitySize * scale - fillHeight);
        var rect = new Rectangle((int)fillPosition.X, (int)fillPosition.Y, abilitySize * scale, (int) Math.Ceiling(fillHeight));
        spriteBatch.Draw(Game1.staminaRect, rect, color.Value * 0.5f);
    }
    
    private float CooldownPartToFill() => 1 - (float)CooldownTicksElapsed / CooldownTicks;
    
    private HashSet<ParsedVector> GetRelativeTiles()
    {
        if (HighlightRangeId is null || !RangeDataAsset.Exists(HighlightRangeId)) return new HashSet<ParsedVector>();
        return RangeBuilder.BuildRange(HighlightRangeId, RangeDataAsset.Data[HighlightRangeId]);
    }

    /// <summary>
    /// Create <see cref="Ability"/> instance based on given <paramref name="abilityId"/>.
    /// </summary>
    /// <param name="abilityId">The ID of ability to create.</param>
    /// <returns>The created instance of ability.</returns>
    /// <exception cref="ArgumentException">Unknown ability ID.</exception>
    public static Ability Create(string abilityId)
    {
        if (!AbilityDataAsset.Data.TryGetValue(abilityId, out var abilityData))
            throw new ArgumentException($"Unknown ability ID: '{abilityId}'.");
        if (CustomDataAbilityFactories.TryGetValue(abilityId, out var dataFactory))
            return dataFactory(abilityData);
        
        return abilityData.Type switch
        {
            ContinuousAbility.ContinuousAbilityType => ContinuousAbility.CreateCustom(abilityId, abilityData),
            ThrowAbilityImpl.ThrowAbilityType => ThrowAbilityImpl.CreateCustom(abilityId, abilityData),
            _ => new Ability(abilityId, abilityData)
        };
    }
    
    private static readonly Dictionary<string, Func<AbilityData, Ability>> CustomDataAbilityFactories = new ();
    
    public static void RegisterCustom(string abilityId, Func<AbilityData, Ability> factory)
    {
        CustomDataAbilityFactories[abilityId] = factory;
    }
}
