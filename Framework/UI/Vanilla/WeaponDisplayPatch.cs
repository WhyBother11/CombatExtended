using System.Reflection.Emit;
using System.Text;
using CombatExtended.Framework.Core.Buffs;
using CombatExtended.Framework.Core.Damage;
using CombatExtended.Framework.Core.Weapons;
using CombatExtended.Framework.Data.Damage;
using CombatExtended.Framework.Data.Player.Items;
using HarmonyLib;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.Menus;
using StardewValley.Tools;

namespace CombatExtended.Framework.UI.Vanilla;

[HarmonyPatch]
public static class WeaponDisplayPatch
{

    /// <summary>
    /// Transpiler on MeleeWeapon.drawTooltip to draw extra damage instances and armour class icon display.
    /// </summary>
    /// <param name="instructions">The original IL instructions.</param>
    /// <returns>The modified IL instructions.</returns>
    [HarmonyPatch(typeof(MeleeWeapon), nameof(MeleeWeapon.drawTooltip))]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction>? MeleeWeapon_drawTooltip_Transpiler(
        IEnumerable<CodeInstruction> instructions)
    {
        try
        {
            var matcher = new CodeMatcher(instructions);
            // match Utility.drawTextWithShadow(spriteBatch, Game1.content.LoadString("Strings\\UI:ItemHover_Damage", ...)
            matcher.MatchStartForward(
                new CodeMatch(OpCodes.Ldarg_1),
                new CodeMatch(OpCodes.Ldsfld),
                new CodeMatch(OpCodes.Ldstr, "Strings\\UI:ItemHover_Damage")
            ).ThrowIfNotMatch("Failed to match part of weapon damage drawing code.");
            // match y += (int)Math.Max(font.MeasureString("TT").Y, 48f);
            matcher.MatchEndForward(
                new CodeMatch(OpCodes.Ldarg_3),
                new CodeMatch(OpCodes.Ldarg_3),
                new CodeMatch(OpCodes.Ldind_I4),
                new CodeMatch(OpCodes.Ldarg_S, (byte) 4),
                new CodeMatch(OpCodes.Ldstr, "TT"),
                new CodeMatch(OpCodes.Callvirt),
                new CodeMatch(OpCodes.Ldfld),
                new CodeMatch(OpCodes.Ldc_R4, 48f),
                new CodeMatch(OpCodes.Call),
                new CodeMatch(OpCodes.Conv_I4),
                new CodeMatch(OpCodes.Add),
                new CodeMatch(OpCodes.Stind_I4)
            ).ThrowIfNotMatch("Failed to match y adjustment for drawn weapon damage numbers.");
            matcher.Advance(1);
            matcher.Insert(
                new CodeInstruction(OpCodes.Ldarg_0),
                new CodeInstruction(OpCodes.Ldarg_1),
                new CodeInstruction(OpCodes.Ldarg_2),
                new CodeInstruction(OpCodes.Ldarg_3),
                new CodeInstruction(OpCodes.Ldarg_S, 4),
                new CodeInstruction(OpCodes.Ldarg_S, 5),
                new CodeInstruction(OpCodes.Call, 
                    AccessTools.Method(typeof(WeaponDisplayPatch), nameof(DrawExtraDamageTypeDamageNumbers)))
            );
            // match if (addedDefense.Value > 0)
            matcher.MatchStartForward(
                new CodeMatch(OpCodes.Ldarg_0),
                new CodeMatch(OpCodes.Ldfld, AccessTools.Field(typeof(MeleeWeapon), nameof(MeleeWeapon.addedDefense))),
                new CodeMatch(OpCodes.Callvirt),
                new CodeMatch(OpCodes.Ldc_I4_0),
                new CodeMatch(OpCodes.Ble)
            );
            var labels = matcher.Instruction.ExtractLabels();
            matcher.Insert(
                new CodeInstruction(OpCodes.Ldarg_0).WithLabels(labels),
                new CodeInstruction(OpCodes.Ldarg_1),
                new CodeInstruction(OpCodes.Ldarg_2),
                new CodeInstruction(OpCodes.Ldarg_3),
                new CodeInstruction(OpCodes.Ldarg_S, 4),
                new CodeInstruction(OpCodes.Ldarg_S, 5),
                new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(WeaponDisplayPatch), nameof(DrawExtraWeaponAttributes)))
            );
            return matcher.Instructions();
        }
        catch (Exception e)
        {
            Log.Error("Failed injecting patch for extra damage type tooltip displaying.", e);
            return instructions;
        }
    }

    /// <summary>
    /// Draw damage type icon and damage values on weapon tooltip for any extra damage added with
    /// <see cref="WeaponExtensionData.DamageTypes"/>.
    /// </summary>
    /// <param name="weapon">The hovered weapon.</param>
    /// <param name="spriteBatch">The sprite batch used to draw the tooltip.</param>
    /// <param name="x">The screen X coordinate to draw icon and damage values.</param>
    /// <param name="y">The screen Y coordinate to draw icon and damage values.</param>
    /// <param name="spriteFont">The font used to draw tooltip text.</param>
    /// <param name="alpha">The alpha value to apply to damage values.</param>
    private static void DrawExtraDamageTypeDamageNumbers(
        MeleeWeapon weapon, SpriteBatch spriteBatch, ref int x, ref int y, SpriteFont spriteFont, float alpha)
    {
        var extraDamageTypeData = WeaponStateEnabler.GetExtraDamageTypesWithState(weapon.ItemId);
        if (!extraDamageTypeData.Any()) return;
        foreach (var data in extraDamageTypeData)
        {
            var damageType = DamageTypeUtils.DamageTypes[data.Type];
            var text = $"{data.MinDamage}-{data.MaxDamage} {damageType.DisplayName}";
            var height = spriteFont.MeasureString(text).Y;
            var iconSize = Math.Max(height, 40f);
            var co = damageType.Color;
            var texture = damageType.Texture;
            SUtility.drawWithShadow(spriteBatch, texture, new Vector2(x + 16, y + 16 + 4),
                Game1.getSourceRectForStandardTileSheet(texture, DamageTypeDataAsset.Data[data.Type].SpriteIndex, 10, 10),
                Color.White, 0, Vector2.Zero, flipped: false, layerDepth: 1f, scale: 4f
            );
            SUtility.drawTextWithShadow(spriteBatch, text, spriteFont, new Vector2(x + 16 + 12 + iconSize, y + 16 + 12), 
                co * 0.9f * alpha);
            y += (int)Math.Max(spriteFont.MeasureString("TT").Y, 48f);
        }
    }

    /// <summary>
    /// Draw extra weapon attributes (see <see cref="WeaponExtensionData.ArmorClass"/>).
    /// </summary>
    /// <param name="weapon">The hovered weapon.</param>
    /// <param name="spriteBatch">The sprite batch used to draw the tooltip.</param>
    /// <param name="x">The screen X coordinate to draw weapon attributes.</param>
    /// <param name="y">The screen Y coordinate to draw weapon attributes.</param>
    /// <param name="spriteFont">The font used to draw tooltip text.</param>
    /// <param name="alpha">The alpha value to apply to attribute text.</param>
    private static void DrawExtraWeaponAttributes(
        MeleeWeapon weapon, SpriteBatch spriteBatch, ref int x, ref int y, SpriteFont spriteFont, float alpha)
    {
        if (!WeaponExtensionDataAsset.Data.TryGetValue(weapon.ItemId, out var data)) return;
        var weaponState = WeaponStateEnabler.GetWeaponState(weapon.ItemId);
        var armourClass = weaponState is WeaponStateEnabler.DefaultState
            ? data.ArmorClass
            : WeaponStateEnabler.GetWeaponStateData(weapon.ItemId, weaponState).ArmorClass ?? 0;
        if (armourClass is 0) return;
        var texture = BuffTypeFacade.GetTexture(BuffType.ArmourClass);
        var sourceRect = BuffTypeFacade.GetTextureRectangle(BuffType.ArmourClass);
        var str = BuffTypeFacade.GetStatBonusString(BuffType.ArmourClass, armourClass.ToString());
        if (texture is null || sourceRect is null || str is null) return;
        SUtility.drawWithShadow(spriteBatch, texture, new Vector2(x + 16 + 4, y + 16 + 4), sourceRect.Value, 
            Color.White, 0f, Vector2.Zero, 4f, flipped: false, 1f);
        SUtility.drawTextWithShadow(spriteBatch, str, spriteFont, new Vector2(x + 16 + 52, y + 16 + 12), Game1.textColor * 0.9f * alpha);
        y += (int)Math.Max(spriteFont.MeasureString("TT").Y, 48f);
    }

    /// <summary>
    /// Transpiler on IClickableMenu.drawHoverText to adjust tooltip height to account for extra elements.
    /// </summary>
    /// <param name="instructions">The original IL instructions.</param>
    /// <returns>The modified IL instructions.</returns>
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
            matcher.MatchTooltipBoxSizeInDrawHoverText();
            matcher.Insert(
                new CodeInstruction(OpCodes.Ldarg_S, 9),
                new CodeInstruction(OpCodes.Ldarg_2),
                new CodeInstruction(OpCodes.Ldloc_2),
                new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(WeaponDisplayPatch), nameof(AdjustTooltipHeight))),
                new CodeInstruction(OpCodes.Stloc_2),
                new CodeInstruction(OpCodes.Ldarg_S, 9),
                new CodeInstruction(OpCodes.Ldarg_2),
                new CodeInstruction(OpCodes.Ldloc_S, 6),
                new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(WeaponDisplayPatch), nameof(AdjustTooltipY))),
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
    /// Adjust <paramref name="height"/> to account for weapon damage dealt by extra damage types.
    /// </summary>
    /// <param name="hoverItem">The hovered item.</param>
    /// <param name="spriteFont">The font used to draw hovered text.</param>
    /// <param name="height">The height of tooltip box.</param>
    private static int AdjustTooltipHeight(Item? hoverItem, SpriteFont spriteFont, int height) => 
        AdjustHeightValue(hoverItem, spriteFont, height, true);

    /// <summary>
    /// Adjust <paramref name="y"/> to make extra height be considered when adjusting tooltip box position so it does not go out of screen.
    /// </summary>
    /// <param name="hoverItem">The hovered item.</param>
    /// <param name="spriteFont">The font used to draw hovered text.</param>
    /// <param name="y">The y offest of tooltip box.</param>
    private static int AdjustTooltipY(Item? hoverItem, SpriteFont spriteFont, int y) =>
        AdjustHeightValue(hoverItem, spriteFont, y, false);
    
    /// <summary>
    /// Generic method to adjust <paramref name="value"/> to account for weapon extra damage types. 
    /// </summary>
    /// <param name="hoverItem">The hovered item.</param>
    /// <param name="spriteFont">The font used to draw hovered text.</param>
    /// <param name="value">The value to adjusted, if necessary.</param>
    /// <param name="shouldAdd">Whether adjustment should be added to or subtracted from <paramref name="value"/>.</param>
    /// <returns>Adjusted <paramref name="value"/>.</returns>
    private static int AdjustHeightValue(Item? hoverItem, SpriteFont spriteFont, int value, bool shouldAdd)
    {
        if (hoverItem is not MeleeWeapon weapon || !WeaponExtensionDataAsset.Data.TryGetValue(weapon.ItemId, out var data)) 
            return value;
        var extraDamageTypeData = WeaponStateEnabler.GetExtraDamageTypesWithState(weapon.ItemId);
        var weaponState = WeaponStateEnabler.GetWeaponState(weapon.ItemId);
        var armourClass = weaponState is WeaponStateEnabler.DefaultState
            ? data.ArmorClass
            : WeaponStateEnabler.GetWeaponStateData(weapon.ItemId, weaponState).ArmorClass ?? 0;
        if (!extraDamageTypeData.Any() && armourClass is 0) return value;
        
        var extraHeightPerLineWithIcon = (int)Math.Max(spriteFont.MeasureString("TT").Y, 48f);
        var extraHeight = extraHeightPerLineWithIcon * extraDamageTypeData.Count;
        if (armourClass is not 0) 
            extraHeight += extraHeightPerLineWithIcon;
        
        return shouldAdd ? value + extraHeight : value - extraHeight;
    }
}
