using System.Reflection.Emit;
using CombatExtended.Framework.Core.Buffs;
using CombatExtended.Framework.Core.Misc.Keywords;
using CombatExtended.Framework.Data;
using CombatExtended.Framework.Util;
using HarmonyLib;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.GameData.Buffs;
using StardewValley.Menus;

namespace CombatExtended.Framework.UI;

public static class DrawUtil
{

    public const int MaxTooltipWidth = 400;

    #region BuffTooltipIcons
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

    public static CodeMatcher MatchTooltipBoxSizeInDrawHoverText(this CodeMatcher matcher)
    {
        // match int boxHeight = ((boxHeightOverride != -1) ? boxHeightOverride : height);
        matcher.MatchEndForward(
            new CodeMatch(OpCodes.Ldarg_S),
            new CodeMatch(OpCodes.Ldc_I4_M1),
            new CodeMatch(OpCodes.Bne_Un_S),
            new CodeMatch(OpCodes.Ldloc_2),
            new CodeMatch(OpCodes.Br_S),
            new CodeMatch(OpCodes.Ldarg_S),
            new CodeMatch(instr => instr.opcode == OpCodes.Stloc_S && instr.MatchByIndex(25))
        ).ThrowIfNotMatch("Failed to match boxHeight variable assignment.");
        // match end of width += 4;
        matcher.MatchEndBackwards(
            new CodeMatch(OpCodes.Stloc_1)
        ).ThrowIfNotMatch("Failed to match width adjustment right before boxHeight variable assignment.");
        matcher.Advance(1);
        return matcher;
    }
    
    public static void DrawTooltipWithKeywords(SpriteBatch b, string text, string? title, int tooltipWidth, List<Keyword> keywords)
    {
        IClickableMenu.drawToolTip(b, text, title, null);
        var safe = SUtility.getSafeArea();
        var xOffset = Game1.getOldMouseX() + 32 + 28 + tooltipWidth <= safe.Right
            ? Game1.getOldMouseX() + 32 + 28 + tooltipWidth 
            : Game1.getOldMouseX() + 32 - MaxTooltipWidth;
        var yOffset = Game1.getOldMouseY() + 32;
        foreach (var keyword in keywords)
        {
            DrawKeyword(b, xOffset, ref yOffset, keyword);
        }
    }

    public static void DrawKeyword(SpriteBatch b, int x, ref int y, Keyword keyword)
    {
        var font = Game1.tinyFont;
        const float titleScale = 0.9f;
        const float textScale = 0.6f;
        var title = Game1.parseText(keyword.DisplayName, font, (int)((MaxTooltipWidth - 32)/titleScale));
        var text = Game1.parseText(keyword.Description, font, (int)((MaxTooltipWidth - 32)/textScale));
        var titleMeasurements = font.MeasureString(title) * titleScale;
        var textMeasurements = font.MeasureString(text) * textScale;
        var height = (int)(titleMeasurements.Y + textMeasurements.Y + 32);
        IClickableMenu.drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), x, y, 
            MaxTooltipWidth, height, Color.White, drawShadow: false);
        b.DrawString(font, title, new Vector2(x + 16, y + 16 + 4) + new Vector2(2f, 2f), Game1.textShadowColor, scale: titleScale);
        b.DrawString(font, title, new Vector2(x + 16, y + 16 + 4) + new Vector2(0f, 2f), Game1.textShadowColor, scale: titleScale);
        b.DrawString(font, title, new Vector2(x + 16, y + 16 + 4), Game1.textColor, scale: titleScale);
        b.DrawString(font, text, new Vector2(x + 16, y + 16 + 4 + titleMeasurements.Y) + new Vector2(2f, 2f), Game1.textShadowColor, scale: textScale);
        b.DrawString(font, text, new Vector2(x + 16, y + 16 + 4 + titleMeasurements.Y) + new Vector2(0f, 2f), Game1.textShadowColor, scale: textScale);
        b.DrawString(font, text, new Vector2(x + 16, y + 16 + 4 + titleMeasurements.Y) + new Vector2(2f, 0f), Game1.textShadowColor, scale: textScale);
        b.DrawString(font, text, new Vector2(x + 16, y + 16 + 4 + titleMeasurements.Y), Game1.textColor * 0.9f, scale: textScale);
        y += height;
    }
}
