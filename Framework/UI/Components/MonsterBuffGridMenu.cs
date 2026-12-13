using CombatExtended.Framework.Core.Monsters.Buffs;
using CombatExtended.Framework.UI.Layout;
using CombatExtended.Framework.Util;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;

namespace CombatExtended.Framework.UI.Components;

public class MonsterBuffComponent : IComponent
{
    public Rectangle Bounds { get; set; }
    
    public MonsterBuff MonsterBuff { get; set; }

    public MonsterBuffComponent(Rectangle bounds, MonsterBuff monsterBuff)
    {
        Bounds = bounds;
        MonsterBuff = monsterBuff;
    }

    public void Draw(SpriteBatch spriteBatch, SpriteFont font, int xOffset, int yOffset)
    {
        var texture = MonsterBuff.Texture;
        var sourceRect = Game1.getSourceRectForStandardTileSheet(texture,
            MonsterBuff.SpriteIndex, 16, 16);
        spriteBatch.Draw(texture, new Vector2(Bounds.X + xOffset, Bounds.Y + yOffset + Bounds.Height / 2f - 32), sourceRect, scale: 4f);
        var displayName = Game1.parseText(MonsterBuff.DisplayName, font, Bounds.X - 64 - 16 - xOffset);
        var textHeight = font.MeasureString(displayName).Y;
        SUtility.drawTextWithShadow(spriteBatch, displayName, font, 
            new Vector2(Bounds.X + 64 + 8 + xOffset, Bounds.Y + yOffset + Bounds.Height / 2f - textHeight / 2), Game1.textColor);
    }

    public void OnHover(SpriteBatch spriteBatch, int x, int y)
    {
        var displayName = Game1.parseText(MonsterBuff.DisplayName, Game1.smallFont, DrawUtil.MaxTooltipWidth);
        var description = Game1.parseText(MonsterBuff.GetDescription(), Game1.smallFont, DrawUtil.MaxTooltipWidth);
        DrawUtil.DrawTooltipWithKeywords(spriteBatch, description, displayName, DrawUtil.MaxTooltipWidth,
            MonsterBuff.Keywords);
    }

    public bool Contains(int x, int y) => Bounds.Contains(x, y);
}

public class MonsterBuffGridMenu : GridMenu<MonsterBuffComponent>
{
    public MonsterBuffGridMenu(Rectangle componentSize, GridMenuOrientation orientation, int rowMaxAmount,
        int columnMaxAmount) : base(componentSize, orientation, rowMaxAmount, columnMaxAmount) {}

    public override void draw(SpriteBatch b)
    {
        foreach (var monsterBuffComponent in Components)
        {
            monsterBuffComponent.Draw(b, Game1.smallFont, 0, 0);
        }
    }
}
