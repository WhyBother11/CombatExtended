using Microsoft.Xna.Framework.Graphics;

namespace CombatExtended.Framework.UI.Interface.Components;

public interface IComponent
{
    
    public Rectangle Bounds { get; set; }
    
    public void Draw(SpriteBatch spriteBatch, SpriteFont font, int xOffset, int yOffset);

    public void OnHover(SpriteBatch spriteBatch, int x, int y);
    
    public bool Contains(int x, int y) => Bounds.Contains(x, y);
}
