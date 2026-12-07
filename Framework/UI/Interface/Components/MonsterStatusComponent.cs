using CombatExtended.Framework.Core.Monsters.Statuses;
using CombatExtended.Framework.Util;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.Menus;

namespace CombatExtended.Framework.UI.Interface.Components;

public class MonsterStatusComponent : IComponent
{
    public Rectangle Bounds { get; set; }
    
    public MonsterStatus MonsterStatus { get; set; }

    public MonsterStatusComponent(Rectangle bounds, MonsterStatus monsterStatus)
    {
        Bounds = bounds;
        MonsterStatus = monsterStatus;
    }

    public void Draw(SpriteBatch spriteBatch, SpriteFont font, int xOffset, int yOffset)
    {
        var texture = MonsterStatus.Texture;
        var sourceRect = Game1.getSourceRectForStandardTileSheet(texture,
            MonsterStatus.SpriteIndex, 16, 16);
        spriteBatch.Draw(texture, new Vector2(Bounds.X + xOffset, Bounds.Y + yOffset), sourceRect, scale: 4f);
        var displayName = Game1.parseText(MonsterStatus.DisplayName, font, Bounds.X - 32 - 16 - xOffset);
        SUtility.drawTextWithShadow(spriteBatch, displayName, font, new Vector2(Bounds.X + 40 + xOffset, Bounds.Y), Game1.textColor);
    }

    public void OnHover(SpriteBatch spriteBatch, int x, int y)
    {
        var displayName = Game1.parseText(MonsterStatus.DisplayName, Game1.smallFont, DrawUtil.MaxTooltipWidth);
        var description = Game1.parseText(MonsterStatus.GetDescription(), Game1.smallFont, DrawUtil.MaxTooltipWidth);
        IClickableMenu.drawToolTip(spriteBatch, description, displayName, null);
    }

    public bool Contains(int x, int y) => Bounds.Contains(x, y);
}