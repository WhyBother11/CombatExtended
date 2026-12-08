using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.Menus;

namespace CombatExtended.Framework.UI.Components;

public class VerticalScrollBar : IClickableMenu
{
    public float ScrollPosition { get; set; }
    
    public Rectangle Bounds { get; set; }
    
    public Action<float> OnManualScroll { get; set; } 

    public VerticalScrollBar(int x, int y, int width, int height, Action<float> onManualScroll)
    {
        xPositionOnScreen = x;
        yPositionOnScreen = y;
        this.width = width;
        this.height = height;
        Bounds = new Rectangle(x, y, width, height);
        OnManualScroll = onManualScroll;
    }

    public override void draw(SpriteBatch b)
    {
        // todo: actual scroll bar
        // todo: also unrelated but keyword data asset 
        b.Draw(Game1.staminaRect, Bounds, Color.Red);
        //base.draw(b);
    }

    public override void receiveLeftClick(int x, int y, bool playSound = true)
    {
        if (!isWithinBounds(x, y)) return;
        ScrollPosition = Math.Clamp((float)(y - yPositionOnScreen) / height, 0.0f, 1.0f);
        Log.Error($"ScrollPosition: {ScrollPosition}");
        OnManualScroll.Invoke(ScrollPosition);
    }
}
