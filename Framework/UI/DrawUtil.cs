using System.Reflection.Emit;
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
    
    public static void DrawTooltipWithKeywords(SpriteBatch b, string text, string? title, List<Keyword> keywords)
    {
        IClickableMenu.drawToolTip(b, text, title, null);
        //var keywordText
        var safe = SUtility.getSafeArea();
        var xOffset = Game1.getOldMouseX() + 32 + MaxTooltipWidth <= safe.Right
            ? Game1.getOldMouseX() + 32 + MaxTooltipWidth 
            : Game1.getOldMouseX() + 32 - MaxTooltipWidth;
        var yOffset = Game1.getOldMouseY() + 32;
        foreach (var keyword in keywords)
        {
            DrawKeyword(b, xOffset, ref yOffset, keyword);
            //IClickableMenu.drawHoverText(b, description, keywordFont, boldTitleText: displayName, 
            //    xOffset: xOffset, yOffset: yOffset);
            //yOffset += height;
        }
    }

    public static void DrawKeyword(SpriteBatch b, int x, ref int y, Keyword keyword)
    {
        var font = Game1.smallFont;
        var title = Game1.parseText(keyword.DisplayName, font, MaxTooltipWidth);
        var text = Game1.parseText(keyword.Description, font, MaxTooltipWidth);
        var height = (int)(font.MeasureString(title).Y + font.MeasureString(text).Y + 32);
        IClickableMenu.drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), x, y, 
            MaxTooltipWidth, height, Color.White, drawShadow: false);
        //SUtility.drawTe
        y += height;
    }
}
