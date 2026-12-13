using CombatExtended.Framework.Core.Misc.ActionPoints;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;

namespace CombatExtended.Framework.UI.Components;

/// <summary>
/// The component used to draw and hover over the associated action point.
/// </summary>
public class ActionPointComponent : IComponent
{
    /// <summary>
    /// The associated action point.
    /// </summary>
    public ActionPoint ActionPoint { get; set; }
    
    public Rectangle Bounds { get; set; }
    
    /// <summary>
    /// The index of associated action point.
    /// </summary>
    public int Index { get; set; }
    
    public ActionPointComponent(ActionPoint ability, Rectangle bounds, int index)
    {
        ActionPoint = ability;
        Bounds = bounds;
        Index = index;
    }

    public void Draw(SpriteBatch spriteBatch, SpriteFont font, int xOffset, int yOffset)
    {
        ActionPoint.DrawInHotbar(spriteBatch, Bounds.X, Bounds.Y);
    }

    public void OnHover(SpriteBatch spriteBatch, int x, int y)
    {
        var description = Game1.parseText(ActionPoint.GetDescription(), Game1.smallFont, DrawUtil.MaxTooltipWidth);
        var displayName = Game1.parseText(ActionPoint.DisplayName, Game1.smallFont, DrawUtil.MaxTooltipWidth);
        DrawUtil.DrawTooltipWithKeywords(spriteBatch, description, displayName, DrawUtil.MaxTooltipWidth,
            ActionPoint.Keywords);   
    }
    
    public bool Contains(int x, int y) => Bounds.Contains(x, y);
}
