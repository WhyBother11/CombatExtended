using Microsoft.Xna.Framework.Graphics;

namespace CombatExtended.Framework.UI.Components;

public interface IComponent
{
    
    /// <summary>
    /// The bounds of this component.
    /// </summary>
    public Rectangle Bounds { get; set; }
    
    /// <summary>
    /// Used to draw this component.
    /// </summary>
    /// <param name="spriteBatch">See <see cref="SpriteBatch"/>.</param>
    /// <param name="font">See <see cref="SpriteFont"/>.</param>
    /// <param name="xOffset">The screen X offset for this component to use when drawing.</param>
    /// <param name="yOffset">The screen Y offset for this section to use when drawing.</param>
    public void Draw(SpriteBatch spriteBatch, SpriteFont font, int xOffset, int yOffset);

    /// <summary>
    /// Used to display hovering over this component.
    /// </summary>
    /// <param name="spriteBatch">See <see cref="SpriteBatch"/>.</param>
    /// <param name="x">The screen X coordinate for hover position.</param>
    /// <param name="y">The screen Y coordinate for hover position.</param>
    public void OnHover(SpriteBatch spriteBatch, int x, int y);

    /// <summary>
    /// Used to check if given coordinates are covered by this component.
    /// </summary>
    /// <param name="x">The screen X coordinate for position to check.</param>
    /// <param name="y">The screen Y coordinate for position to check.</param>
    /// <returns>Whether coordinates are covered by the component.</returns>
    public bool Contains(int x, int y);
}
