using CombatExtended.Framework.Core.Abilities;
using CombatExtended.Framework.Util;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using Utility = CombatExtended.Framework.Util.Utility;

namespace CombatExtended.Framework.UI.Components;

/// <summary>
/// The component used to draw and hover over the associated ability.
/// </summary>
public class AbilityComponent : IComponent
{
    private const int Size = 28;
    private const int AbilitySize = 16;
    private const int AbilityPositionDelta = (Size - AbilitySize) / 2;
    
    /// <summary>
    /// The associated ability.
    /// </summary>
    public Ability Ability { get; set; }

    public Rectangle Bounds { get; set; }
    
    /// <summary>
    /// The index of associated ability.
    /// </summary>
    public int Index { get; set; }
    
    /// <summary>
    /// Whether this component is currently selected.
    /// </summary>
    public bool IsSelected { get; set; }
    
    public AbilityComponent(Ability ability, Rectangle bounds, int index)
    {
        Ability = ability;
        Bounds = bounds;
        Index = index;
    }

    public void Draw(SpriteBatch spriteBatch, SpriteFont font, int xOffset, int yOffset)
    {
        var position = new Vector2(Bounds.X, Bounds.Y);
        const int scale = 4;
        spriteBatch.Draw(Utility.ModCursorsTexture, position, new Rectangle(IsSelected ? 96 + Size : 96, 0, Size, Size), 
            Color.White, scale: 4f);
        Ability.DrawInHotbar(spriteBatch, (int)(position.X + AbilityPositionDelta * scale), (int)(position.Y + AbilityPositionDelta * scale));
    }

    public void OnHover(SpriteBatch spriteBatch, int x, int y)
    {
        var description = Game1.parseText(Ability.GetDescription(), Game1.smallFont, DrawUtil.MaxTooltipWidth);
        var displayName = Game1.parseText(Ability.DisplayName, Game1.smallFont, DrawUtil.MaxTooltipWidth);
        DrawUtil.DrawTooltipWithKeywords(spriteBatch, description, displayName, DrawUtil.MaxTooltipWidth, 
            Ability.Keywords);
    }
    
    public bool Contains(int x, int y) => Bounds.Contains(x, y);
}
