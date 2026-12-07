using System.Diagnostics.CodeAnalysis;
using CombatExtended.Framework.Core.Damage;
using CombatExtended.Framework.Core.Monsters;
using CombatExtended.Framework.Core.Monsters.Buffs;
using CombatExtended.Framework.Core.Monsters.Stats;
using CombatExtended.Framework.Core.Monsters.Statuses;
using CombatExtended.Framework.Data.Damage;
using CombatExtended.Framework.UI.Interface.Components;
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
    
    private List<MonsterBuff> MonsterBuffs { get; }
    private List<MonsterStatus> MonsterStatuses { get; }

    private CombinedResistance Resistance { get; }
    private List<(string, DamageTypeData)> SortedDamageTypes { get; }
    private string TagsStr { get; }

    private int Scroll { get; set; }

    private int ContentHeight { get; set; }

    private bool _resistancesDirty = true;
    private bool _monsterBuffsAndStatusesDirty = true;

    private readonly List<DamageResistanceComponent> _damageResistanceComponents = new ();
    private readonly List<MonsterBuffComponent> _monsterBuffComponents = new ();
    private readonly List<MonsterStatusComponent> _monsterStatusComponents = new ();
    
    private int _hoverPositionX;
    private int _hoverPositionY;

    public MonsterInfoMenu(Monster monster)
    {
        Monster = monster;
        MonsterArmourClass = monster.GetArmourClass();
        MonsterWeight = monster.GetWeight();
        MonsterHitMissRate = monster.GetHitMissRate();
        MonsterBuffs = monster.GetMonsterBuffs();
        MonsterStatuses = monster.modData.TryGetValue(MonsterStatus.MonsterModDataStatusesKey, out var statusesStr)
            ? statusesStr.Split(' ').Select(MonsterStatus.Create).ToList()
            : new List<MonsterStatus>();
        Resistance = monster.GetResistances();
        SortedDamageTypes =
            DamageTypeDataAsset.Data
                .Select(kvp => (kvp.Key, kvp.Value))
                .OrderBy(t => t.Value.DisplayName)
                .ToList();
        var tagsStrList = string.Join(", ", monster.GetTags().Select(t => t.DisplayName).OfType<string>());
        TagsStr = $"Tags: {tagsStrList}";
        height = MenuHeight;
        width = MenuWidth;
        xPositionOnScreen = Game1.viewport.Width / 2 - MenuWidth / 2;
        yPositionOnScreen = Game1.viewport.Height / 2 - MenuHeight / 2;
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
            Scroll = Math.Min(Math.Max(0, ContentHeight - MenuHeight), Scroll);
            var spriteSectionHeight = DrawLeftSection(contentBatch, font, xOffset, yOffset - Scroll, 300);
            xOffset += 324;
            var statSectionHeight = DrawRightSection(contentBatch, font, xOffset, yOffset - Scroll, MenuWidth - 348);
            ContentHeight = Math.Max(statSectionHeight + 60, spriteSectionHeight + 60);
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
        if (_hoverPositionX is not -1 && TryFindComponent(_hoverPositionX, _hoverPositionY, out var component))
        {
            component.OnHover(b, _hoverPositionX, _hoverPositionY);
        }
        drawMouse(b);
    }

    public override void performHoverAction(int x, int y)
    {
        if (!isWithinBounds(x, y))
        {
            _hoverPositionX = -1;
            _hoverPositionY = -1;
            return;
        }
        _hoverPositionX = x;
        _hoverPositionY = y;
        base.performHoverAction(x, y);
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

    public void MarkDirty()
    {
        _resistancesDirty = true;
        _monsterBuffsAndStatusesDirty = true;
    }

    /// <summary>
    /// Draw menu section with monster stats and currently applied monster buffs and statuses on it.
    /// </summary>
    /// <param name="b">See <see cref="SpriteBatch"/>.</param>
    /// <param name="font">See <see cref="SpriteFont"/>.</param>
    /// <param name="xOffset">The screen X offset for this section to use when drawing.</param>
    /// <param name="yOffset">The screen Y offset for this section to use when drawing.</param>
    /// <param name="maxWidth">The width of this section.</param>
    /// <returns>The height of this section.</returns>
    private int DrawRightSection(SpriteBatch b, SpriteFont font, int xOffset, int yOffset, int maxWidth)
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
        DrawMonsterBuffsAndStatuses(b, font, ref x, ref y, maxWidth);
        return y - yOffset;
    }

    private void DrawMonsterBuffsAndStatuses(SpriteBatch b, SpriteFont font, ref int x, ref int y, int maxWidth)
    {
        var localY = y;
        if (_monsterBuffsAndStatusesDirty)
        {
            _monsterBuffComponents.Clear();
            foreach (var monsterBuff in MonsterBuffs)
            {
                var displayName = Game1.parseText(monsterBuff.DisplayName, font, maxWidth - 32 - 16);
                var componentHeight = Math.Max(64, (int)font.MeasureString(displayName).Y);
                var bounds = new Rectangle(x, localY, maxWidth, componentHeight + 4);
                localY += bounds.Height;
                _monsterBuffComponents.Add(new MonsterBuffComponent(bounds, monsterBuff));
            }
        }
        if (_monsterBuffComponents.Any())
        {
            var text = Helper.Translation.Get("string.mi-menu.monster-buffs");
            var textHeight = (int)font.MeasureString(text).Y;
            SUtility.drawTextWithShadow(b, text, font, new Vector2(x, y + 4), Game1.textColor);
            y += 8 + textHeight;
            if (_monsterBuffsAndStatusesDirty)
            {
                foreach (var monsterBuffComponent in _monsterBuffComponents)
                {
                    monsterBuffComponent.Bounds = new Rectangle(monsterBuffComponent.Bounds.X, monsterBuffComponent.Bounds.Y + 8 + textHeight, 
                        monsterBuffComponent.Bounds.Width, monsterBuffComponent.Bounds.Height);
                }
            }
        }
        foreach (var monsterBuffComponent in _monsterBuffComponents)
        {
            monsterBuffComponent.Draw(b, font, 0, 0);
            y += monsterBuffComponent.Bounds.Height;
        }
        
        if (_monsterBuffsAndStatusesDirty)
        {
            _monsterStatusComponents.Clear();
            foreach (var monsterStatus in MonsterStatuses)
            {
                var displayName = Game1.parseText(monsterStatus.DisplayName, font, maxWidth - 32 - 16);
                var componentHeight = Math.Max(64, (int)font.MeasureString(displayName).Y);
                var bounds = new Rectangle(x, localY, maxWidth, componentHeight + 4);
                localY += bounds.Height;
                _monsterStatusComponents.Add(new MonsterStatusComponent(bounds, monsterStatus));
            }
            _monsterBuffsAndStatusesDirty = false;
        }
        if (_monsterStatusComponents.Any())
        {
            var text = Helper.Translation.Get("string.mi-menu.monster-statuses");
            var textHeight = (int)font.MeasureString(text).Y;
            SUtility.drawTextWithShadow(b, text, font, new Vector2(x, y + 4), Game1.textColor);
            y += 8 + textHeight;
        }
        foreach (var monsterBuffComponent in _monsterBuffComponents)
        {
            monsterBuffComponent.Draw(b, font, 0, 0);
        }
    }

    /// <summary>
    /// Draw menu section with monster sprite, damage resistances and monster's tags.
    /// </summary>
    /// <param name="b">See <see cref="SpriteBatch"/>.</param>
    /// <param name="font">See <see cref="SpriteFont"/>.</param>
    /// <param name="xOffset">The screen X offset for this section to use when drawing.</param>
    /// <param name="yOffset">The screen Y offset for this section to use when drawing.</param>
    /// <param name="maxWidth">The width of this section.</param>
    /// <returns>The height of this section.</returns>
    private int DrawLeftSection(SpriteBatch b, SpriteFont font, int xOffset, int yOffset, int maxWidth)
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
        SUtility.drawTextWithShadow(b, name, font, new Vector2(x + (maxWidth - 2 * localOffset) / 2f - nameWidth / 2, y), 
            Game1.textColor);
        y += (int)(nameHeight + 16);
        DrawResistances(b, font, ref x, ref y, maxWidth);
        var tags = Game1.parseText(TagsStr, font, maxWidth * 4 / 5);
        var (tagsWidth, tagsHeight) = font.MeasureString(tags);
        SUtility.drawTextWithShadow(b, tags, font, new Vector2(x + (maxWidth - 2 * localOffset) / 2f - tagsWidth / 2, y),
            Game1.textColor);
        y += (int)(tagsHeight + 16);
        DrawMonsterSpriteSubsectionTextureBox(b, xOffset, yOffset, maxWidth, y - yOffset + localOffset + Scroll);
        return y - yOffset;
    }

    private void DrawResistances(SpriteBatch b, SpriteFont font, ref int x, ref int y, int maxWidth)
    {
        var localY = y;
        if (_resistancesDirty)
        {
            _damageResistanceComponents.Clear();
            var componentHeight = (int)Math.Max(font.MeasureString("TT").Y, 48f);
            foreach (var t in SortedDamageTypes)
            {
                var (id, damageType) = t;
                var resistance = ResistanceExtensions.GetByCode(Resistance.Get(id));
                var bounds = new Rectangle(x, localY, maxWidth, componentHeight);
                localY += componentHeight;
                _damageResistanceComponents.Add(new DamageResistanceComponent(bounds, id, damageType, resistance));
            }
            _resistancesDirty = false;
        }
        foreach (var component in _damageResistanceComponents)
        {
            component.Draw(b, font, 0, 0);
            y += component.Bounds.Height;
        }
    }

    private void DrawMonsterSpriteSubsectionTextureBox(SpriteBatch b, int xOffset, int yOffset,
        int boxWidth, int boxHeight)
    {
        var textureBox = Utility.ModCursorsTexture;
        const float scale = 3f;
        const int textureBoxSize = 32;
        var widthScale = (boxWidth - 192) / 32f; 
        var heightScale = (boxHeight - 192) / 32f;
        // top left corner
        b.Draw(textureBox, new Vector2(xOffset, yOffset - Scroll), 
            new Rectangle(0, 0, textureBoxSize, textureBoxSize), scale: scale);
        // top line
        b.Draw(textureBox, new Vector2(xOffset + 96, yOffset - Scroll), 
            new Rectangle(textureBoxSize, 0, textureBoxSize, textureBoxSize), 
            scale: new Vector2(widthScale, scale));
        // top right corner
        b.Draw(textureBox, new Vector2(xOffset + boxWidth - 96, yOffset - Scroll),
            new Rectangle(2 * textureBoxSize, 0, textureBoxSize, textureBoxSize), scale: scale);
        // left line
        b.Draw(textureBox, new Vector2(xOffset, yOffset + 96 - Scroll), 
            new Rectangle(0, textureBoxSize, textureBoxSize, textureBoxSize),
            scale: new Vector2(scale, heightScale));
        // right line
        b.Draw(textureBox, new Vector2(xOffset + boxWidth - 96, yOffset + 96 - Scroll), 
            new Rectangle(2 * textureBoxSize, textureBoxSize, textureBoxSize, textureBoxSize),
            scale: new Vector2(scale, heightScale));
        // bottom left corner
        b.Draw(textureBox, new Vector2(xOffset, yOffset + boxHeight - 96 - Scroll), 
            new Rectangle(0, 2 * textureBoxSize, textureBoxSize, textureBoxSize),
            scale: scale);
        // bottom line
        b.Draw(textureBox, new Vector2(xOffset + 96, yOffset + boxHeight - 96 - Scroll),
            new Rectangle(textureBoxSize, 2 * textureBoxSize, textureBoxSize, textureBoxSize),
            scale: new Vector2(widthScale, scale));
        // bottom right corner
        b.Draw(textureBox, new Vector2(xOffset + boxWidth - 96, yOffset + boxHeight - 96 - Scroll), 
            new Rectangle(2 * textureBoxSize, 2 * textureBoxSize, textureBoxSize, textureBoxSize),
            scale: scale);
    }
    
    private bool TryFindComponent(int x, int y, [MaybeNullWhen(false)]out IComponent component)
    {
        foreach (var damageResistanceComponent in _damageResistanceComponents)
        {
            if (damageResistanceComponent.Contains(x, y))
            {
                component = damageResistanceComponent;
                return true;
            }
        }
        foreach (var monsterBuffComponent in _monsterBuffComponents)
        {
            if (monsterBuffComponent.Contains(x, y))
            {
                component = monsterBuffComponent;
                return true;
            }
        }
        foreach (var monsterStatusComponent in _monsterStatusComponents)
        {
            if (monsterStatusComponent.Contains(x, y))
            {
                component = monsterStatusComponent;
                return true;
            }
        }
        component = null;
        return false;
    }

    public static void Register()
    {
        Helper.Events.Input.ButtonPressed += EventHandlers.OnButtonPressed;
        Helper.Events.Input.MouseWheelScrolled += EventHandlers.OnMouseWheelScrolled_ScrollMenu;
        Helper.Events.Input.CursorMoved += EventHandlers.OnCursorMoved;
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
            monsterInfoMenu.MarkDirty();
        }

        public static void OnCursorMoved(object? sender, CursorMovedEventArgs e)
        {
            if (Game1.activeClickableMenu is not MonsterInfoMenu monsterInfoMenu) return;
            var scaled = SUtility.ModifyCoordinatesForUIScale(e.NewPosition.ScreenPixels);
            var x = (int)scaled.X;
            var y = (int)scaled.Y;
            monsterInfoMenu.performHoverAction(x, y);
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
