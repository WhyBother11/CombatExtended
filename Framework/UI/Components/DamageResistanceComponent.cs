using CombatExtended.Framework.Core.Damage;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.Menus;
using Utility = CombatExtended.Framework.Util.Utility;

namespace CombatExtended.Framework.UI.Components;

/// <summary>
/// The component used to draw and hover over damage type icon.
/// </summary>
public class DamageIconComponent : IComponent
{
    public Rectangle Bounds { get; set; }

    /// <summary>
    /// The associated damage type.
    /// </summary>
    public DamageType DamageType;

    public DamageIconComponent(Rectangle bounds, DamageType damageType)
    {
        Bounds = bounds;
        DamageType = damageType;
    }

    public void Draw(SpriteBatch spriteBatch, SpriteFont font, int xOffset, int yOffset)
    {
        var texture = DamageType.Texture;
        var sourceRect = Game1.getSourceRectForStandardTileSheet(texture,
            DamageType.SpriteIndex, 10, 10);
        SUtility.drawWithShadow(spriteBatch, texture, new Vector2(Bounds.X + xOffset,
                Bounds.Y + yOffset), sourceRect, Color.White, 0, Vector2.Zero, scale: 4f);
    }

    public void OnHover(SpriteBatch spriteBatch, int x, int y)
    {
        var title = Game1.parseText(
            string.Format(Helper.Translation.Get("string.mi-menu.damage-type"), DamageType.DisplayName),
            Game1.smallFont, DrawUtil.MaxTooltipWidth
        );
        var description = Game1.parseText(DamageType.Description, Game1.smallFont, DrawUtil.MaxTooltipWidth);
        IClickableMenu.drawToolTip(spriteBatch, description, title, null);
    }
    
    public bool Contains(int x, int y) => Bounds.Contains(x, y);
}

/// <summary>
/// The component used to draw and hover over damage resistance icon and resistance value text.
/// </summary>
public class ResistanceComponent : IComponent
{
    public Rectangle Bounds { get; set; }
    
    /// <summary>
    /// The associated damage resistance.
    /// </summary>
    public Resistance Resistance { get; set; }

    public ResistanceComponent(Rectangle bounds, Resistance resistance)
    {
        Bounds = bounds;
        Resistance = resistance;
    }
    
    public void Draw(SpriteBatch spriteBatch, SpriteFont font, int xOffset, int yOffset)
    {
        var resistanceTexture = Utility.ModCursorsTexture;
        int index;
        if (Resistance is Resistance.Immune) index = 5;
        else index = Resistance.GetCode() + 2;
        var resistanceSourceRect = new Rectangle(96 + index * 10, 28, 10, 10);
        SUtility.drawWithShadow(spriteBatch, resistanceTexture, new Vector2(Bounds.X + xOffset, Bounds.Y + yOffset), 
            resistanceSourceRect, Color.White, 0, Vector2.Zero, scale: 4f);
        var resistanceName = Game1.parseText(Resistance.GetDisplayName(), font, Bounds.Width);
        SUtility.drawTextWithShadow(spriteBatch, resistanceName, font, new Vector2(Bounds.X + xOffset + 40, Bounds.Y + yOffset), 
            Game1.textColor);
    }

    public void OnHover(SpriteBatch spriteBatch, int x, int y)
    {
        var text = Game1.parseText(Resistance.GetDescription(), Game1.smallFont, DrawUtil.MaxTooltipWidth);
        var title = Game1.parseText(Resistance.GetDisplayName(), Game1.smallFont, DrawUtil.MaxTooltipWidth);
        IClickableMenu.drawToolTip(spriteBatch, text, title, null);
    }
    
    public bool Contains(int x, int y) => Bounds.Contains(x, y);
}

/// <summary>
/// The component used to draw and hover over combined damage and resistance components.
/// </summary>
public class DamageResistanceComponent : IComponent
{
    public Rectangle Bounds { get; set; }
    
    /// <summary>
    /// The associated damage type.
    /// </summary>
    public DamageType DamageType { get; set; }
    
    /// <summary>
    /// The associated damage resistance.
    /// </summary>
    public Resistance Resistance { get; set; }

    /// <summary>
    /// Whether <see cref="_resistanceComponent"/> and <see cref="_damageIconComponent"/> should be recalculated.
    /// </summary>
    private bool _dirty = true;
    
    #nullable disable
    private ResistanceComponent _resistanceComponent;
    
    private DamageIconComponent _damageIconComponent;
    #nullable restore
    
    public DamageResistanceComponent(Rectangle bounds, DamageType damageType, Resistance resistance)
    {
        Bounds = bounds;
        DamageType = damageType;
        Resistance = resistance;
    }

    public void Draw(SpriteBatch spriteBatch, SpriteFont font, int xOffset, int yOffset)
    {
        var x = Bounds.X + xOffset;
        var y = Bounds.Y + yOffset;
        const string dashText = " — ";
        var (dashTextW, dashTextH) = font.MeasureString(dashText);
        if (_dirty)
        {
            var damageIconBounds = new Rectangle(x, y, 40, 40);
            _damageIconComponent = new DamageIconComponent(damageIconBounds, DamageType);
            var resistanceBounds = new Rectangle(x + 40 + (int)dashTextW, y, 
                Bounds.Width - 40 - (int)dashTextW, (int)Math.Max(dashTextH, 48f));
            _resistanceComponent = new ResistanceComponent(resistanceBounds, Resistance);
            _dirty = false;
        }
        _damageIconComponent.Draw(spriteBatch, font, xOffset, yOffset);
        SUtility.drawTextWithShadow(spriteBatch, dashText, font, new Vector2(x + 40 + xOffset, y), Game1.textColor);
        _resistanceComponent.Draw(spriteBatch, font, xOffset, yOffset);
    }

    public void OnHover(SpriteBatch spriteBatch, int x, int y)
    {
        if (_damageIconComponent.Contains(x, y))
            _damageIconComponent.OnHover(spriteBatch, x, y);
        if (_resistanceComponent.Contains(x, y))
            _resistanceComponent.OnHover(spriteBatch, x, y);
    }
    
    public bool Contains(int x, int y) => Bounds.Contains(x, y);
}
