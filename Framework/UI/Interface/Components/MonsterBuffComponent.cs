using CombatExtended.Framework.Core.Monsters.Buffs;
using CombatExtended.Framework.Util;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.Menus;

namespace CombatExtended.Framework.UI.Interface.Components;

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
        spriteBatch.Draw(texture, new Vector2(Bounds.X + xOffset, Bounds.Y + yOffset), sourceRect, scale: 4f);
        var displayName = Game1.parseText(MonsterBuff.DisplayName, font, Bounds.X - 64 - 16 - xOffset);
        SUtility.drawTextWithShadow(spriteBatch, displayName, font, new Vector2(Bounds.X + 64 + 8 + xOffset, Bounds.Y), Game1.textColor);
    }

    public void OnHover(SpriteBatch spriteBatch, int x, int y)
    {
        var displayName = Game1.parseText(MonsterBuff.DisplayName, Game1.smallFont, DrawUtil.MaxTooltipWidth);
        var description = Game1.parseText(MonsterBuff.GetDescription(), Game1.smallFont, DrawUtil.MaxTooltipWidth);
        IClickableMenu.drawToolTip(spriteBatch, description, displayName, null);
    }

    public bool Contains(int x, int y) => Bounds.Contains(x, y);
}
