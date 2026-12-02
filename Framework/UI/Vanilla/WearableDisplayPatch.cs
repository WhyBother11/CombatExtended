using System.Reflection.Emit;
using System.Text;
using CombatExtended.Framework.Core.Buffs;
using CombatExtended.Framework.Core.Wearables;
using CombatExtended.Framework.Data;
using CombatExtended.Framework.Util;
using HarmonyLib;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.Menus;
using StardewValley.Objects;

namespace CombatExtended.Framework.UI.Vanilla;

[HarmonyPatch]
public class WearableDisplayPatch
{
    [HarmonyPatch(typeof(Item), nameof(Item.getExtraSpaceNeededForTooltipSpecialIcons))]
    [HarmonyPostfix]
    private static void Item_getExtraSpaceNeededForTooltipSpecialIcons_Postfix(Item __instance, SpriteFont font, ref Point __result)
    {
        var data = WearableTypeFacade.GetExtensionData(__instance);
        var amount = 0;
        if (data?.BuffAttributes is not null)
            amount += data.BuffAttributes.GetBuffAttributesToDrawAmount();
        if (data?.ExtraBuffAttributes is not null)
            amount += data.ExtraBuffAttributes.GetBuffAttributesToDrawAmount();
        if (amount is 0) return;
        __result.Y += amount * Math.Max((int)font.MeasureString("TT").Y, 48);
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(Ring), nameof(Ring.drawTooltip))]
    private static void Ring_drawTooltip_Postfix(Ring __instance, SpriteBatch spriteBatch, SpriteFont font, 
        ref int x, ref int y, float alpha)
    {
        var data = WearableTypeFacade.GetExtensionData(__instance);
        if (data is null) return;
        DrawGenericTooltip(spriteBatch, font, ref x, ref y, alpha, data);
    }
    
    [HarmonyPostfix]
    [HarmonyPatch(typeof(Boots), nameof(Boots.drawTooltip))]
    private static void Boots_drawTooltip_Postfix(Boots __instance, SpriteBatch spriteBatch, SpriteFont font, 
        ref int x, ref int y, float alpha)
    {
        var data = WearableTypeFacade.GetExtensionData(__instance);
        if (data is null) return;
        DrawGenericTooltip(spriteBatch, font, ref x, ref y, alpha, data);
    }
    
    [HarmonyPostfix]
    [HarmonyPatch(typeof(Item), nameof(Item.drawTooltip))]
    private static void Item_drawTooltip_Postfix(Item __instance, SpriteBatch spriteBatch, SpriteFont font, 
        ref int x, ref int y, float alpha)
    {
        if (__instance is Ring or Boots) return;
        var data = WearableTypeFacade.GetExtensionData(__instance);
        if (data is null) return;
        DrawGenericTooltip(spriteBatch, font, ref x, ref y, alpha, data);
    }
    
    [HarmonyPatch(typeof(IClickableMenu), nameof(IClickableMenu.drawHoverText),
        typeof(SpriteBatch), typeof(StringBuilder), typeof(SpriteFont), typeof(int), typeof(int), typeof(int), typeof(string),
        typeof(int), typeof(string[]), typeof(Item), typeof(int), typeof(string), typeof(int), typeof(int), typeof(int),
        typeof(float), typeof(CraftingRecipe), typeof(IList<Item>), typeof(Texture2D), typeof(Rectangle?), typeof(Color?),
        typeof(Color?), typeof(float), typeof(int), typeof(int))]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction>? IClickableMenu_drawHoverText_Transpiler(
        IEnumerable<CodeInstruction> instructions)
    {
        try
        {
            var matcher = new CodeMatcher(instructions);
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
            matcher.Insert(
                new CodeInstruction(OpCodes.Ldarg_S, 9),
                new CodeInstruction(OpCodes.Ldarg_2),
                new CodeInstruction(OpCodes.Ldloc_2),
                new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(WearableDisplayPatch), nameof(AdjustTooltipHeight))),
                new CodeInstruction(OpCodes.Stloc_2),
                new CodeInstruction(OpCodes.Ldarg_S, 9),
                new CodeInstruction(OpCodes.Ldarg_2),
                new CodeInstruction(OpCodes.Ldloc_1),
                new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(WearableDisplayPatch), nameof(AdjustTooltipWidth))),
                new CodeInstruction(OpCodes.Stloc_1),
                new CodeInstruction(OpCodes.Ldarg_S, 9),
                new CodeInstruction(OpCodes.Ldarg_2),
                new CodeInstruction(OpCodes.Ldloc_S, 6),
                new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(WearableDisplayPatch), nameof(AdjustTooltipY))),
                new CodeInstruction(OpCodes.Stloc_S, 6)
            );
            return matcher.Instructions();
        }
        catch (Exception e)
        {
            Log.Error("Failed injecting patch for weapon tooltip height adjustment.", e);
            return instructions;
        }
    }

    /// <summary>
    /// Adjust <paramref name="height"/> to account for weapon damage for extra damage types.
    /// </summary>
    /// <param name="hoverItem">The hovered item.</param>
    /// <param name="spriteFont">The font used when drawing hovered text.</param>
    /// <param name="height">The height of tooltip box.</param>
    /// <returns>Adjusted height of tooltip.</returns>
    private static int AdjustTooltipHeight(Item? hoverItem, SpriteFont spriteFont, int height) =>
        AdjustHeightValue(hoverItem, spriteFont, height, true);

    private static int AdjustTooltipWidth(Item? hoverItem, SpriteFont spriteFont, int width)
    {
        if (hoverItem is null) return width;
        var data = WearableTypeFacade.GetExtensionData(hoverItem);
        if (data?.BuffAttributes is null && data?.ExtraBuffAttributes is null) return width;
        var adjusted = width;
        data.BuffAttributes?.ForEachBuffAttribute(Adjust);
        data.ExtraBuffAttributes?.ForEachBuffAttribute(Adjust);
        return adjusted;

        void Adjust(BuffType buffType, float value)
        {
            var str = BuffTypeFacade.GetStatBonusString(buffType, value.ToString("0.##"));
            adjusted = Math.Max(adjusted, 92 + (int)spriteFont.MeasureString(str).X);
        }
    }
    
    /// <summary>
    /// Adjust <paramref name="y"/> to make extra height be considered when adjusting tooltip box position so it does not go out of screen.
    /// </summary>
    /// <param name="hoverItem">The hovered item.</param>
    /// <param name="spriteFont">The font used when drawing hovered text.</param>
    /// <param name="y">The y offest of tooltip box.</param>
    /// <returns>Adjusted value of <paramref name="y"/>.</returns>
    private static int AdjustTooltipY(Item? hoverItem, SpriteFont spriteFont, int y) => 
        AdjustHeightValue(hoverItem, spriteFont, y, false);

    /// <summary>
    /// Generic method to adjust <paramref name="value"/> to account for wearable buff attributes. 
    /// </summary>
    /// <param name="hoverItem">The hovered item.</param>
    /// <param name="spriteFont">The font used when drawing hovered text.</param>
    /// <param name="value">The value to adjusted, if necessary.</param>
    /// <param name="shouldAdd">Whether adjustment should be added to or subtracted from <paramref name="value"/>.</param>
    /// <returns>Adjusted <paramref name="value"/>.</returns>
    private static int AdjustHeightValue(Item? hoverItem, SpriteFont spriteFont, int value, bool shouldAdd)
    {
        if (hoverItem is null) return value;
        var data = WearableTypeFacade.GetExtensionData(hoverItem);
        var amount = 0;
        if (data?.BuffAttributes is not null)
            amount += data.BuffAttributes.GetBuffAttributesToDrawAmount();
        if (data?.ExtraBuffAttributes is not null)
            amount += data.ExtraBuffAttributes.GetBuffAttributesToDrawAmount();
        if (amount is 0) return value;
        var extraHeightPerAttr = (int)Math.Max(spriteFont.MeasureString("TT").Y, 48f);
        return shouldAdd ? value + extraHeightPerAttr * amount
                : value - extraHeightPerAttr * amount;
    }

    private static void DrawGenericTooltip(SpriteBatch spriteBatch, SpriteFont font, ref int x, ref int y,
        float alpha, WearableExtensionData data)
    {
        if (data.BuffAttributes is null && data.ExtraBuffAttributes is null) return;
        var localX = x;
        var localY = y;
        data.BuffAttributes?.ForEachBuffAttribute(DrawBuffAttribute);
        data.ExtraBuffAttributes?.ForEachBuffAttribute(DrawBuffAttribute);
        x = localX;
        y = localY;
        return;

        void DrawBuffAttribute(BuffType buffType, float value)
        {
            if (value is 0) return;
            var texture = BuffTypeFacade.GetTexture(buffType);
            var rect = BuffTypeFacade.GetTextureRectangle(buffType);
            if (buffType is BuffType.FlatCritChanceMultiplier) 
                value *= 100;
            var str = BuffTypeFacade.GetStatBonusString(buffType, value.ToString("0.##"));
            if (texture is null || rect is null || str is null) return;
            SUtility.drawWithShadow(spriteBatch, texture, new Vector2(localX + 16 + 4, localY + 16 + 4), rect.Value, 
                Color.White, 0f, Vector2.Zero, 4f, flipped: false, 1f);
            SUtility.drawTextWithShadow(spriteBatch, str, font, new Vector2(localX + 16 + 52, localY + 16 + 12), 
                Game1.textColor * 0.9f * alpha);
            localY += (int)Math.Max(font.MeasureString("TT").Y, 48f);
        }
    }
}
