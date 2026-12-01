using CombatExtended.Framework.Core.Buffs;
using CombatExtended.Framework.Data;
using CombatExtended.Framework.Util;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.GameData.Buffs;

namespace CombatExtended.Framework.UI;

public static class DrawUtil
{
    
    private static Texture2D? _cursorsTexture;
    private static Texture2D CursorsTexture => _cursorsTexture ??= 
        Helper.GameContent.Load<Texture2D>(Path.Combine("LooseSprites", "Cursors"));
    
    private static Texture2D? _modCursorsTexture;
    public static Texture2D ModCursorsTexture => _modCursorsTexture ??=
        Helper.ModContent.Load<Texture2D>("assets/cursors.png");
    
    public const int DigitWidth = 5;
    public const int DigitHeight = 7;

    public const int TooltipWidth = 260;

    public static void DrawNumber(this SpriteBatch batch, char number, Vector2 position, float scale)
    {
        var num = int.Parse(number.ToString());
        batch.Draw(
            texture: CursorsTexture,
            position: position,
            sourceRectangle: new Rectangle(368 + num * DigitWidth, 56, DigitWidth, DigitHeight),
            scale: scale
        );
    }
    
    /// <summary>
    /// Utility call to <see cref="SpriteBatch.Draw(Texture2D, Vector2, Rectangle?, Color, float, Vector2, float, SpriteEffects, float"/> with most arguments with default values.
    /// </summary>
    /// <param name="batch">Sprite batch that should be drawn upon.</param>
    /// <param name="texture">See aforementioned method.</param>
    /// <param name="position">See aforementioned method.</param>
    /// <param name="sourceRectangle">See aforementioned method.</param>
    /// <param name="color">See aforementioned method.</param>
    /// <param name="rotation">See aforementioned method.</param>
    /// <param name="origin">See aforementioned method.</param>
    /// <param name="scale">See aforementioned method.</param>
    /// <param name="effects">See aforementioned method.</param>
    /// <param name="layerDepth">See aforementioned method.</param>
    public static void Draw(
        this SpriteBatch batch,
        Texture2D texture,
        Vector2 position,
        Rectangle? sourceRectangle,
        Color? color = null,
        float rotation = 0f,
        Vector2? origin = null,
        float scale = 1f,
        SpriteEffects? effects = null,
        float layerDepth = 1f)
    {
        batch.Draw(
            texture,
            position,
            sourceRectangle,
            color ?? Color.White,
            rotation,
            origin ?? Vector2.Zero,
            scale,
            effects ?? SpriteEffects.None,
            layerDepth);
    }
    
    /// <summary>
    /// Utility call to <see cref="SpriteBatch.Draw(Texture2D, Vector2, Rectangle?, Color, float, Vector2, Vector2, SpriteEffects, float"/> with most arguments with default values.
    /// </summary>
    /// <param name="batch">Sprite batch that should be drawn upon.</param>
    /// <param name="texture">See aforementioned method.</param>
    /// <param name="position">See aforementioned method.</param>
    /// <param name="sourceRectangle">See aforementioned method.</param>
    /// <param name="color">See aforementioned method.</param>
    /// <param name="rotation">See aforementioned method.</param>
    /// <param name="origin">See aforementioned method.</param>
    /// <param name="scale">See aforementioned method.</param>
    /// <param name="effects">See aforementioned method.</param>
    /// <param name="layerDepth">See aforementioned method.</param>
    public static void Draw(
        this SpriteBatch batch,
        Texture2D texture,
        Vector2 position,
        Rectangle? sourceRectangle,
        Color? color = null,
        float rotation = 0f,
        Vector2? origin = null,
        Vector2? scale = null,
        SpriteEffects? effects = null,
        float layerDepth = 1f)
    {
        batch.Draw(
            texture,
            position,
            sourceRectangle,
            color ?? Color.White,
            rotation,
            origin ?? Vector2.Zero,
            scale ?? Vector2.One,
            effects ?? SpriteEffects.None,
            layerDepth);
    }

    #region BuffTooltipIcons
    public static Rectangle? GetRectangleForBuff(BuffType type)
    {
        const int size = 10;
        return type switch
        {
            BuffType.FarmingLevel => new Rectangle(10, 428, size, size),
            BuffType.FishingLevel => new Rectangle(20, 428, size, size),
            BuffType.MiningLevel => new Rectangle(30, 428, size, size),
            BuffType.CombatLevel => new Rectangle(40, 428, size, size),
            BuffType.LuckLevel => new Rectangle(50, 428, size, size),
            BuffType.ForagingLevel => new Rectangle(60, 428, size, size),
            BuffType.KnockbackMultiplier => new Rectangle(70, 428, size, size),
            BuffType.MaxStamina => new Rectangle(80, 428, size, size),
            BuffType.MagneticRadius => new Rectangle(90, 428, size, size),
            BuffType.Speed => new Rectangle(100, 428, size, size),
            BuffType.Defense => new Rectangle(110, 428, size, size),
            BuffType.Attack => new Rectangle(120, 428, size, size),
            BuffType.WeaponSpeedMultiplier => new Rectangle(130, 428, size, size),
            BuffType.CriticalPowerMultiplier => new Rectangle(140, 428, size, size),
            BuffType.Immunity => new Rectangle(150, 428, size, size),
            BuffType.CriticalChanceMultiplier => new Rectangle(160, 428, size, size),
            BuffType.AttackMultiplier => new Rectangle(96, 38, size, size),
            BuffType.WeaponPrecisionMultiplier => new Rectangle(106, 38, size, size),
            // extra
            BuffType.ArmourClass => new Rectangle(116, 38, size, size),
            BuffType.FlatCritPowerMultiplier => new Rectangle(126, 38, size, size),
            BuffType.FlatCritChanceMultiplier => new Rectangle(136, 38, size, size),
            _ => null
        };
    }

    public static Texture2D? GetTextureForBuff(BuffType type)
    {
        return type switch
        {
            BuffType.FarmingLevel => Game1.mouseCursors,
            BuffType.FishingLevel => Game1.mouseCursors,
            BuffType.MiningLevel => Game1.mouseCursors,
            BuffType.CombatLevel => Game1.mouseCursors,
            BuffType.LuckLevel => Game1.mouseCursors,
            BuffType.ForagingLevel => Game1.mouseCursors,
            BuffType.KnockbackMultiplier => Game1.mouseCursors,
            BuffType.MaxStamina => Game1.mouseCursors,
            BuffType.MagneticRadius => Game1.mouseCursors,
            BuffType.Speed => Game1.mouseCursors,
            BuffType.Defense => Game1.mouseCursors,
            BuffType.Attack => Game1.mouseCursors,
            BuffType.WeaponSpeedMultiplier => Game1.mouseCursors,
            BuffType.CriticalPowerMultiplier => Game1.mouseCursors,
            BuffType.Immunity => Game1.mouseCursors,
            BuffType.CriticalChanceMultiplier => Game1.mouseCursors,
            BuffType.AttackMultiplier => ModCursorsTexture,
            BuffType.WeaponPrecisionMultiplier => ModCursorsTexture,
            // extra
            BuffType.ArmourClass => ModCursorsTexture,
            BuffType.FlatCritChanceMultiplier => ModCursorsTexture,
            BuffType.FlatCritPowerMultiplier => ModCursorsTexture,
            _ => null
        };
    }

    public static string? GetStringForBuff(BuffType type, string value)
    {
        return type switch
        {
            BuffType.FarmingLevel => Game1.content.LoadString("Strings\\UI:ItemHover_Buff0", value),
            BuffType.FishingLevel => Game1.content.LoadString("Strings\\UI:ItemHover_Buff1", value),
            BuffType.MiningLevel => Game1.content.LoadString("Strings\\UI:ItemHover_Buff2", value),
            BuffType.CombatLevel => Game1.content.LoadString("Strings\\UI:ItemHover_Buff3", value),
            BuffType.LuckLevel => Game1.content.LoadString("Strings\\UI:ItemHover_Buff4", value),
            BuffType.ForagingLevel => Game1.content.LoadString("Strings\\UI:ItemHover_Buff5", value),
            BuffType.KnockbackMultiplier => string.Format(Helper.Translation.Get("string.item-hover.knockback-mult"), value),
            BuffType.MaxStamina => "+" + Game1.content.LoadString("Strings\\UI:ItemHover_Buff6", value),
            BuffType.MagneticRadius => "+" + Game1.content.LoadString("Strings\\UI:ItemHover_Buff8", value),
            BuffType.Speed => Game1.content.LoadString("Strings\\1_6_Strings:SpeedEnchantment", value),
            BuffType.Defense => Game1.content.LoadString("Strings\\UI:ItemHover_DefenseBonus", value),
            BuffType.Attack => Game1.content.LoadString("Strings\\1_6_Strings:AttackEnchantment", value),
            BuffType.WeaponSpeedMultiplier => string.Format(Helper.Translation.Get("string.item-hover.speed-mult"), value),
            BuffType.CriticalPowerMultiplier => string.Format(Helper.Translation.Get("string.item-hover.crit-power-mult"), value),
            BuffType.Immunity => Game1.content.LoadString("Strings\\UI:ItemHover_ImmunityBonus", value),
            BuffType.CriticalChanceMultiplier => string.Format(Helper.Translation.Get("string.item-hover.crit-chance-mult"), value),
            BuffType.AttackMultiplier => string.Format(Helper.Translation.Get("string.item-hover.attack-mult"), value),
            BuffType.WeaponPrecisionMultiplier => string.Format(Helper.Translation.Get("string.item-hover.weapon-precision"), value),
            // extra
            BuffType.ArmourClass => string.Format(Helper.Translation.Get("string.item-hover.armour-class"), value),
            BuffType.FlatCritChanceMultiplier => string.Format(Helper.Translation.Get("string.item-hover.flat-crit-chance"), value),
            BuffType.FlatCritPowerMultiplier => string.Format(Helper.Translation.Get("string.item-hover.flat-crit-mult"), value),
            _ => null
        };
    }

    public static int GetBuffAttributesToDrawAmount(this BuffAttributesData data)
    {
        var num = 0;
        data.ForEachBuffAttribute((_, value) =>
        {
            if (value is not 0) num++;
        });
        
        return num;
    }
    
    public static int GetBuffAttributesToDrawAmount(this ExtraBuffAttributesData data)
    {
        var num = 0;
        data.ForEachBuffAttribute((_, value) =>
        {
            if (value is not 0) num++;
        });
        
        return num;
    }
    #endregion
}
