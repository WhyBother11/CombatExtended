using CombatExtended.Framework.Core.Damage;
using CombatExtended.Framework.Core.Monsters;
using CombatExtended.Framework.Core.Monsters.Stats;
using CombatExtended.Framework.Data.Damage;
using CombatExtended.Framework.Util;
using CombatExtended.Integrations.Compatibility;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Menus;
using StardewValley.Monsters;
using Utility = CombatExtended.Framework.Util.Utility;

namespace CombatExtended.Framework.UI.Interface;

[Registrable]
public class MonsterInfoMenu : IClickableMenu
{

    public const int MenuWidth = 800;
    public const int MenuHeight = 600;
    
    public Monster Monster { get; set; }
    
    private int MonsterArmourClass { get; }
    private float MonsterWeight { get; }
    private float MonsterHitMissRate { get; }

    private CombinedResistance Resistance { get; }
    private List<(string, DamageTypeData)> SortedDamageTypes { get; }
    private string TagsStr { get; }

    private int Scroll { get; set; }

    private int ContentHeight { get; set; }
    
    private int MaxScroll { get; set; }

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
        var tagsStrList = string.Join(", ", monster.GetTags().Select(t => t.DisplayName).OfType<string>());
        TagsStr = $"Tags: {tagsStrList}";
    }
    
    public override void draw(SpriteBatch b)
    {
        var boxTexture = Game1.menuTexture;
        var boxSourceRect = new Rectangle(0, 256, 60, 60);
        var font = Game1.smallFont;
        using (var backgroundBatch = new SpriteBatch(Game1.graphics.GraphicsDevice))
        {
            backgroundBatch.Begin(SpriteSortMode.Deferred, BlendState.NonPremultiplied, SamplerState.PointClamp);
            drawTextureBox(backgroundBatch, boxTexture, boxSourceRect, Game1.viewport.Width / 2 - MenuWidth / 2, 
                    Game1.viewport.Height / 2 - MenuHeight / 2, MenuWidth, MenuHeight, Color.White);
            backgroundBatch.End();
        }
        var xOffset = Game1.viewport.Width / 2 - MenuWidth / 2 + 16;
        var yOffset = Game1.viewport.Height / 2 - MenuHeight / 2 + 16;
        using var contentBatch = new SpriteBatch(Game1.graphics.GraphicsDevice);
        var device = Game1.graphics.GraphicsDevice;
        var prevScissorRectangle = device.ScissorRectangle;
        try
        {
            device.ScissorRectangle = new Rectangle(
                xOffset, yOffset, MenuWidth - 16 - 18, MenuHeight - 16 - 10
            );
            contentBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, null, 
                new RasterizerState { ScissorTestEnable = true });
            Scroll = Math.Max(0, Scroll);
            Scroll = Math.Min(MaxScroll, Scroll);
            var spriteSectionHeight = DrawMonsterSpriteSection(contentBatch, font, xOffset, yOffset - Scroll, 300);
            xOffset += 324;
            var statSectionHeight = DrawMonsterStatsSection(contentBatch, font, xOffset, yOffset - Scroll, MenuWidth - 348);
            ContentHeight = Math.Max(statSectionHeight + 60, spriteSectionHeight + 60);
            MaxScroll = Math.Max(0, ContentHeight - MenuHeight);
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
        drawMouse(b);
    }

    public override void receiveGamePadButton(Buttons button)
    {
        switch (button)
        {
            case Buttons.RightThumbstickDown:
                Scroll += 64;
                break;
            case Buttons.RightThumbstickUp:
                Scroll -= 64;
                break;
        }
    }

    private int DrawMonsterStatsSection(SpriteBatch b, SpriteFont font, int xOffset, int yOffset, int maxWidth)
    {
        var x = xOffset;
        var y = yOffset;
        var index = 0;
        const int horizontalOffset = 12;
        const int verticalOffset = 8;
        MonsterStatTypeFacade.ForEach(statType =>
        {
            string text;
            if (!statType.IsExtra()) 
                text = Game1.parseText(MonsterStatTypeFacade.GetStatString(Monster, statType), font, maxWidth - 2 * horizontalOffset);
            else
            {
                // not to read from mod data on every draw
                var statTranslationKey = statType switch
                {
                    MonsterStatType.ArmorClass => "string.mi-menu.stats.armor-class",
                    MonsterStatType.Weight => "string.mi-menu.stats.weight",
                    MonsterStatType.HitMissRate => "string.mi-menu.stats.hit-miss-rate",
                    _ => ""
                };
                var statValue = statType switch
                {
                    MonsterStatType.ArmorClass => MonsterArmourClass,
                    MonsterStatType.Weight => MonsterWeight,
                    MonsterStatType.HitMissRate => MonsterHitMissRate,
                    _ => -1f
                };
                text = string.Format(Helper.Translation.Get(statTranslationKey), statValue.ToString("0.##"));
            }
            var textHeight = font.MeasureString(text).Y;
            SUtility.drawTextWithShadow(b, text, font, new Vector2(x + horizontalOffset, y + verticalOffset), Game1.textColor);
            if (index % 2 == 1)
                b.Draw(Game1.staminaRect, new Rectangle(x, y, maxWidth, (int)textHeight + 2 * verticalOffset), Color.Black * 0.1f);
            y += (int)textHeight + 2 * verticalOffset;
            index++;
        });
        return y - yOffset;
    }

    private int DrawMonsterSpriteSection(SpriteBatch b, SpriteFont font, int xOffset, int yOffset, int maxWidth)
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
        var tags = Game1.parseText(TagsStr, font, maxWidth * 4 / 5);
        var (tagsWidth, tagsHeight) = font.MeasureString(tags);
        SUtility.drawTextWithShadow(b, tags, font, new Vector2(x + (maxWidth - 2 * localOffset) / 2f - tagsWidth / 2, y), Game1.textColor);
        y += (int)(tagsHeight + 16);
        DrawMonsterSpriteSubsectionTextureBox(b, xOffset, yOffset, maxWidth, y - yOffset + localOffset);
        return y - yOffset;
    }

    private void DrawResistances(SpriteBatch b, SpriteFont font, ref int x, ref int y, int maxWidth)
    {
        var resistanceTexture = Utility.ModCursorsTexture;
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
            SUtility.drawTextWithShadow(b, text, font, new Vector2(x + 40, y), Game1.textColor);
            var resistance = ResistanceExtensions.GetByCode(Resistance.Get(id));
            int index;
            if (resistance is Core.Damage.Resistance.Immune) index = 5;
            else index = resistance.GetCode() + 2;
            var resistanceSourceRect = new Rectangle(96 + index * 10, 28, 10, 10);
            SUtility.drawWithShadow(b, resistanceTexture, new Vector2(x + 40 + textWidth, y), resistanceSourceRect,
                Color.White, 0, Vector2.Zero, scale: 4f);
            var resistanceName = Game1.parseText(resistance.GetDisplayName(), font, (int)(maxWidth - 80 - textWidth));
            SUtility.drawTextWithShadow(b, resistanceName, font, new Vector2(x + 48 + textWidth + 44, y), Game1.textColor);
            y += (int)Math.Max(font.MeasureString("TT").Y, 48f);
        }
    }

    private static void DrawMonsterSpriteSubsectionTextureBox(SpriteBatch b, int xOffset, int yOffset,
        int boxWidth, int boxHeight)
    {
        var textureBox = Utility.ModCursorsTexture;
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
        Helper.Events.Input.MouseWheelScrolled += EventHandlers.OnMouseWheelScrolled_ScrollMenu;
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
            var monsterInfo = GetEligibleMonsters(cursorTile)
                .Select(m => (m, m.Tile))
                .ToList();
            if (monsterInfo.Any())
            {
                var (monster, _) = monsterInfo.MinBy(m => Vector2.DistanceSquared(m.Tile, cursorTile));
                Game1.activeClickableMenu = new MonsterInfoMenu(monster);
            }
        }

        public static void OnMouseWheelScrolled_ScrollMenu(object? sender, MouseWheelScrolledEventArgs e)
        {
            if (Game1.activeClickableMenu is not MonsterInfoMenu monsterInfoMenu) return;
            monsterInfoMenu.Scroll -= e.Delta;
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
