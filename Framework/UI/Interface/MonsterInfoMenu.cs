using CombatExtended.Framework.Core.Damage;
using CombatExtended.Framework.Core.Monsters;
using CombatExtended.Framework.Data;
using CombatExtended.Framework.Data.Damage;
using CombatExtended.Framework.Util;
using CombatExtended.Integrations.Compatibility;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Menus;
using StardewValley.Monsters;

namespace CombatExtended.Framework.UI.Interface;

[Registrable]
public class MonsterInfoMenu : IClickableMenu
{

    public const int MenuWidth = 800;
    public const int MenuHeight = 600;
    
    public Monster Monster { get; set; }
    
    private int MonsterArmourClass { get; set; }
    private float MonsterWeight { get; set; }
    private float MonsterHitMissRate { get; set; }

    private CombinedResistance Resistance { get; set; }
    private List<(string, DamageTypeData)> SortedDamageTypes { get; set; }

    public MonsterInfoMenu(Monster monster)
    {
        Monster = monster;
        MonsterArmourClass = monster.GetArmourClass();
        MonsterWeight = monster.GetWeight();
        MonsterHitMissRate = monster.GetHitMissRate();
        Resistance = monster.GetResistances();
        SortedDamageTypes =
            DamageTypeDataAsset.Data
                .Select(kvp => (kvp.Key, kvp.Value))
                .OrderBy(t => t.Value.DisplayName)
                .ToList();
    }
    
    public override void draw(SpriteBatch b)
    {
        var boxTexture = Game1.menuTexture;
        var boxSourceRect = new Rectangle(0, 256, 60, 60);
        var font = Game1.smallFont;
        //drawTextureBox(b, boxTexture, boxSourceRect, Game1.viewport.Width / 2 - MenuWidth / 2, 
        //    Game1.viewport.Height / 2 - MenuHeight / 2, MenuWidth, MenuHeight, Color.White);
        var xOffset = Game1.viewport.Width / 2 - MenuWidth / 2 + 16;
        var yOffset = Game1.viewport.Height / 2 - MenuHeight / 2 + 16;
        using var contentBatch = new SpriteBatch(Game1.graphics.GraphicsDevice);
        var device = Game1.graphics.GraphicsDevice;
        var prevScissorRectangle = device.ScissorRectangle;
        try
        {
            //device.ScissorRectangle = new Rectangle(xOffset, yOffset, device.Viewport.Width - 200,
            //    device.Viewport.Height - 200);//MenuWidth - 16, MenuHeight - 16);
            device.ScissorRectangle = new Rectangle(
                xOffset, yOffset, MenuWidth - 16, MenuHeight - 16
            );
            contentBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, null, 
                new RasterizerState { ScissorTestEnable = true });
            drawTextureBox(contentBatch, boxTexture, boxSourceRect, Game1.viewport.Width / 2 - MenuWidth / 2, 
                Game1.viewport.Height / 2 - MenuHeight / 2, MenuWidth, MenuHeight, Color.White);
            /*contentBatch.Draw(
                Game1.staminaRect,
                new Rectangle(0, 0, 2000, 2000),
                Color.Red
            );*/
            DrawMonsterSpriteSubsection(contentBatch, font, xOffset, yOffset, 300);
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
        /*DrawUtil.DrawScrollable(b, new Rectangle(xOffset, yOffset, MenuWidth - 16, MenuHeight - 16), (batch) =>
        { 
            DrawMonsterSpriteSubsection(batch, font, 0, 0, 300); 
        });*/
        drawMouse(b);
        //xOffset += Monster.Sprite.SpriteWidth * 4;
    }

    private void DrawMonsterSpriteSubsection(SpriteBatch b, SpriteFont font, int xOffset, int yOffset, int maxWidth)
    {
        var x = xOffset;
        var y = yOffset;
        const int localOffset = 22;
        x += localOffset;
        y += localOffset;
        var spritePosition = new Vector2(
            x + (maxWidth - 2 * localOffset) / 2f - Monster.Sprite.SpriteWidth * 3, y
        );
        Monster.Sprite.draw(b, spritePosition, 1, 0, 0, Color.White, scale: 6f);
        y += Monster.Sprite.SpriteHeight * 6 + 16;
        var name = Game1.parseText(Monster.GetNameFromTexture(), font, maxWidth * 4 / 5);
        var (nameWidth, nameHeight) = font.MeasureString(name);
        SUtility.drawTextWithShadow(b, name, font, new Vector2(x + (maxWidth - 2 * localOffset) / 2f - nameWidth / 2, y), Game1.textColor);
        y += (int)(nameHeight + 16);
        DrawResistances(b, font, ref x, ref y, maxWidth);
        DrawMonsterSpriteSubsectionTextureBox(b, xOffset, yOffset, maxWidth, y - yOffset + localOffset);
    }

    private void DrawResistances(SpriteBatch b, SpriteFont font, ref int x, ref int y, int maxWidth)
    {
        var resistanceTexture = Helper.ModContent.Load<Texture2D>("assets/resistance_icons.png");
        foreach (var t in SortedDamageTypes)
        {
            var (id, damageType) = t;
            var texture = DamageTypeDataAsset.Textures[id];
            var sourceRect = Game1.getSourceRectForStandardTileSheet(texture,
                damageType.SpriteIndex, 10, 10);
            SUtility.drawWithShadow(b, DamageTypeDataAsset.Textures[id], new Vector2(x, y), sourceRect, Color.White,
                0, Vector2.Zero, scale: 4f);
            const string text = " — ";
            var textWidth = font.MeasureString(text).X;
            SUtility.drawTextWithShadow(b, text, font, new Vector2(x + 48, y), Game1.textColor);
            var resistance = ResistanceExtensions.GetByCode(Resistance.Get(id));
            int spriteIndex;
            if (resistance is Core.Damage.Resistance.Immune) spriteIndex = 5;
            else spriteIndex = resistance.GetCode() + 2;
            var resistanceSourceRect = Game1.getSourceRectForStandardTileSheet(
                resistanceTexture, spriteIndex, 10, 10);
            SUtility.drawWithShadow(b, resistanceTexture, new Vector2(x + 48 + textWidth, y), resistanceSourceRect,
                Color.White, 0, Vector2.Zero, scale: 4f);
            SUtility.drawTextWithShadow(b, resistance.GetDisplayName(), font, 
                new Vector2(x + 48 + textWidth + 44, y), Game1.textColor);
            y += (int)Math.Max(font.MeasureString("TT").Y, 48f);
        }
    }

    private void DrawMonsterSpriteSubsectionTextureBox(SpriteBatch b, int xOffset, int yOffset,
        int boxWidth, int boxHeight)
    {
        var textureBox = Helper.ModContent.Load<Texture2D>("assets/box.png");
        const float scale = 3f;
        const int textureBoxSize = 32;
        // top left corner
        b.Draw(textureBox, new Vector2(xOffset, yOffset), new Rectangle(0, 0, textureBoxSize, textureBoxSize), scale: scale);
        var widthScale = (boxWidth - 192) / 32f; 
        var heightScale = (boxHeight - 192) / 32f;
        // top line
        b.Draw(textureBox, new Vector2(xOffset + 96, yOffset), 
            new Rectangle(textureBoxSize, 0, textureBoxSize, textureBoxSize), scale: new Vector2(widthScale, scale));
        // top right corner
        b.Draw(textureBox, new Vector2(xOffset + boxWidth - 96, yOffset),
            new Rectangle(2 * textureBoxSize, 0, textureBoxSize, textureBoxSize), scale: scale);
        // left line
        b.Draw(textureBox, new Vector2(xOffset, yOffset + 96), new Rectangle(0, textureBoxSize, textureBoxSize, textureBoxSize),
            scale: new Vector2(scale, heightScale));
        // right line
        b.Draw(textureBox, new Vector2(xOffset + boxWidth - 96, yOffset + 96), new Rectangle(2 * textureBoxSize, textureBoxSize, textureBoxSize, textureBoxSize),
            scale: new Vector2(scale, heightScale));
        // bottom left corner
        b.Draw(textureBox, new Vector2(xOffset, yOffset + boxHeight - 96), new Rectangle(0, 2 * textureBoxSize, textureBoxSize, textureBoxSize),
            scale: scale);
        // bottom line
        b.Draw(textureBox, new Vector2(xOffset + 96, yOffset + boxHeight - 96), new Rectangle(textureBoxSize, 2 * textureBoxSize, textureBoxSize, textureBoxSize),
            scale: new Vector2(widthScale, scale));
        // bottom right corner
        b.Draw(textureBox, new Vector2(xOffset + boxWidth - 96, yOffset + boxHeight - 96), new Rectangle(2 * textureBoxSize, 2 * textureBoxSize, textureBoxSize, textureBoxSize),
            scale: scale);
    }

    public static void Register()
    {
        Helper.Events.Input.ButtonPressed += EventHandlers.OnButtonPressed;
    }
    
    private static class EventHandlers
    {
        public static void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
        {
            // close menu
            if (Game1.activeClickableMenu is MonsterInfoMenu &&
                Config.ShowMonsterInfoMenuKey.AnyEquals(e.Button))
            {
                Game1.activeClickableMenu = null;
                return;
            }
            if (!Context.IsPlayerFree) return;
            if (!Config.ShowMonsterInfoMenuKey.AnyEquals(e.Button)) return;
            var cursorTile = Helper.Input.GetCursorPosition().Tile;
            var (monster, _) = GetEligibleMonsters(cursorTile)
                .Select(m => (m, m.Tile))
                .MinBy(monsterInfo => Vector2.DistanceSquared(monsterInfo.Tile, cursorTile));
            Game1.activeClickableMenu = new MonsterInfoMenu(monster);
        }

        private static IEnumerable<Monster> GetEligibleMonsters(Vector2 tile)
        {
            foreach (var monster in Game1.player.currentLocation.characters.OfType<Monster>())
            {
                if (monster.DoesOccupyTile(tile)) yield return monster;
            }
        }
    }
}
