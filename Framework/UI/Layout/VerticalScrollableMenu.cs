using CombatExtended.Framework.UI.Components;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewValley;
using StardewValley.Menus;

namespace CombatExtended.Framework.UI.Layout;

/// <summary>
/// The menu that enables the vertical scroll.
/// </summary>
public abstract class VerticalScrollableMenu : IClickableMenu
{
    /// <summary>
    /// The amount of pixels scrolled down, past initial scroll bounds.
    /// </summary>
    protected int Scroll { get; set; }
    
    /// <summary>
    /// The height of menu's content.
    /// </summary>
    protected int ContentHeight { get; set; }
    
    /// <summary>
    /// The bounds for the scroll area.
    /// </summary>
    protected Rectangle ScrollBounds { get; set; }
    
    /// <summary>
    /// The bounds for the background area.
    /// </summary>
    protected Rectangle BackgroundBounds { get; set; }

    /// <summary>
    /// The associated scroll bar component, if any.
    /// </summary>
    protected VerticalScrollBar? ScrollBar { get; set; }

    public override void draw(SpriteBatch b)
    {
        using var backgroundBatch = new SpriteBatch(Game1.graphics.GraphicsDevice);
        backgroundBatch.Begin(SpriteSortMode.Deferred, BlendState.NonPremultiplied, SamplerState.PointClamp);
        DrawBackground(backgroundBatch);
        backgroundBatch.End();
        
        using var contentBatch = new SpriteBatch(Game1.graphics.GraphicsDevice);
        var device = Game1.graphics.GraphicsDevice;
        var prevScissorRectangle = device.ScissorRectangle;
        try
        {
            device.ScissorRectangle = ScrollBounds;
            contentBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, null, 
                new RasterizerState { ScissorTestEnable = true });
            Scroll = Math.Max(0, Scroll);
            Scroll = Math.Min(Math.Max(0, ContentHeight - ScrollBounds.Height), Scroll);
            ContentHeight = DrawContent(contentBatch);
            contentBatch.End();
        }
        catch (Exception ex)
        {
            Log.Error("Error when drawing scrollable content", ex);
        }
        finally
        {
            device.ScissorRectangle = prevScissorRectangle;
        }
        DrawScrollBar(b);
    }
    
    /// <summary>
    /// Draw background for this menu.
    /// </summary>
    /// <param name="b"><see cref="SpriteBatch"/>, used to draw background.</param>
    public abstract void DrawBackground(SpriteBatch b);
    
    /// <summary>
    /// Draw content for this menu, clipping it according to <see cref="ScrollBounds"/>.
    /// </summary>
    /// <param name="b"><see cref="SpriteBatch"/>, used to draw content and clip scroll area.</param>
    public abstract int DrawContent(SpriteBatch b);

    /// <summary>
    /// Raised when the menu is scrolled.
    /// </summary>
    public virtual void OnScroll()
    {
        ScrollBar?.SetScrollPosition((float)Scroll / (ContentHeight - ScrollBounds.Height));
    }

    /// <summary>
    /// Draw <see cref="ScrollBar"/> for this menu, if it was set.
    /// </summary>
    /// <param name="b"><see cref="SpriteBatch"/>, used to draw scroll bar.</param>
    public virtual void DrawScrollBar(SpriteBatch b)
    {
        ScrollBar?.draw(b);
    }

    public override void leftClickHeld(int x, int y)
    {
        base.leftClickHeld(x, y);
        ScrollBar?.leftClickHeld(x, y);
    }

    public override void releaseLeftClick(int x, int y)
    {
        base.releaseLeftClick(x, y);
        ScrollBar?.releaseLeftClick(x, y);
    }

    public override void receiveLeftClick(int x, int y, bool playSound = true)
    {
        base.receiveLeftClick(x, y, playSound);
        ScrollBar?.receiveLeftClick(x, y);
    }

    public override void receiveGamePadButton(Buttons button)
    {
        switch (button)
        {
            case Buttons.RightThumbstickDown:
                Scroll += 64;
                OnScroll();
                break;
            case Buttons.RightThumbstickUp:
                Scroll -= 64;
                OnScroll();
                break;
        }
    }
}
