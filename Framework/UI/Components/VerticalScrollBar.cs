using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.Menus;

namespace CombatExtended.Framework.UI.Components;

public class VerticalScrollBar : IClickableMenu
{
    public float ScrollPosition { get; set; }
    
    public Rectangle Bounds { get; set; }
    
    public Action<float> OnManualScroll { get; set; } 
    
    private readonly ClickableTextureComponent _upArrow;

    private readonly ClickableTextureComponent _downArrow;

    private readonly ClickableTextureComponent _scrollBar;
    
    private readonly Rectangle _scrollBarRunner;

    private bool _scrolling;

    public VerticalScrollBar(int x, int y, int height, Action<float> onManualScroll)
    {
        xPositionOnScreen = x;
        yPositionOnScreen = y;
        width = 44;
        this.height = height;
        Bounds = new Rectangle(x, y, width, height);
        OnManualScroll = onManualScroll;
        _upArrow = new ClickableTextureComponent(
            new Rectangle(xPositionOnScreen, yPositionOnScreen, 44, 48), 
            Game1.mouseCursors, new Rectangle(421, 459, 11, 12), 4f);
        _downArrow = new ClickableTextureComponent(
            new Rectangle(xPositionOnScreen, yPositionOnScreen + height - 64, 44, 48), 
            Game1.mouseCursors, new Rectangle(421, 472, 11, 12), 4f);
        _scrollBar = new ClickableTextureComponent(
            new Rectangle(_upArrow.bounds.X + 12, _upArrow.bounds.Y + _upArrow.bounds.Height + 4, 24, 40), 
            Game1.mouseCursors, new Rectangle(435, 463, 6, 10), 4f);
        _scrollBarRunner = new Rectangle(_scrollBar.bounds.X, _upArrow.bounds.Y + _upArrow.bounds.Height + 4, 
            _scrollBar.bounds.Width, height - 88 - _upArrow.bounds.Height - 8);
    }

    public override void draw(SpriteBatch b)
    {
        _upArrow.draw(b);
        _downArrow.draw(b);
        drawTextureBox(b, Game1.mouseCursors, new Rectangle(403, 383, 6, 6), _scrollBarRunner.X, _scrollBarRunner.Y, 
            _scrollBarRunner.Width, _scrollBarRunner.Height, Color.White, 4f, drawShadow: false);
        _scrollBar.draw(b);
    }

    public override void receiveLeftClick(int x, int y, bool playSound = true)
    {
        if (!isWithinBounds(x, y)) return;
        _scrolling = true;
        Scroll(x, y);
    }

    public override void leftClickHeld(int x, int y)
    {
        base.leftClickHeld(x, y);
        if (_scrolling) 
            Scroll(x, y);
    }

    public override void releaseLeftClick(int x, int y)
    {
        base.releaseLeftClick(x, y);
        _scrolling = false;
    }

    public void SetScrollPosition(float position)
    {
        var effectiveScrollBarHeight = _scrollBarRunner.Height - _scrollBar.bounds.Height;
        ScrollPosition = Math.Clamp(position, 0f, 1f);
        _scrollBar.bounds.Y = _scrollBarRunner.Y + (int)(ScrollPosition * effectiveScrollBarHeight);
    }

    private void Scroll(int x, int y)
    {
        var effectiveScrollBarHeight = _scrollBarRunner.Height - _scrollBar.bounds.Height;
        SetScrollPosition((float)(y - _scrollBarRunner.Y - _scrollBar.bounds.Height) / effectiveScrollBarHeight);
        OnManualScroll.Invoke(ScrollPosition);
    }
}
