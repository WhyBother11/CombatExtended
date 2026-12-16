using System.Runtime.CompilerServices;
using CombatExtended.Framework.Core.Misc.Animations;
using CombatExtended.Framework.Core.Weapons;
using CombatExtended.Framework.Core.Wearables;
using CombatExtended.Framework.Data;
using CombatExtended.Framework.Data.Effects;
using CombatExtended.Framework.Data.Player;
using CombatExtended.Framework.Data.Player.Items;
using CombatExtended.Framework.Util;
using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI.Utilities;
using StardewValley;
using StardewValley.Buffs;
using StardewValley.Extensions;
using StardewValley.GameData.Objects;
using StardewValley.Menus;
using Utility = CombatExtended.Framework.Util.Utility;

namespace CombatExtended.Framework.Core.Buffs;

[Registrable]
[HarmonyPatch]
public static class BuffExtensionEnabler
{

    private static readonly string BuffCustomFieldsArmourClassKey = "ArmorClass".PrependId();
    private static readonly string BuffCustomFieldsFlatCritChanceKey = "FlatCriticalChance".PrependId();
    private static readonly string BuffCustomFieldsFlatCritMultKey = "FlatCriticalMultiplier".PrependId();
    
    private static readonly PerScreen<ConditionalWeakTable<Buff, BuffExtension>> Extensions = new (
        () => new ConditionalWeakTable<Buff, BuffExtension>());

    private static readonly PerScreen<ExtraBuffAttributes> ExtraBuffAttributesValue = new(() => new ExtraBuffAttributes());

    public static void Register()
    {
        BuffsDisplay.displayAttributes.Add(new BuffAttributeDisplay(
            texture: () => Helper.ModContent.Load<Texture2D>("assets/buff_icons.png"),
            spriteIndex: 0,
            value: buff => GetBuffArmourClass(buff),
            description: value => 
                string.Format(Helper.Translation.Get("string.buff.armor-class.description"), 
                (int) value)
            ));
        Helper.Events.GameLoop.DayEnding += (_, _) =>
        {
            Extensions.Value.Clear();
            ArmourClass.ClearFarmerArmourClass();
            ExtraBuffAttributesValue.Value = new ExtraBuffAttributes();
        };
    }

    /// <summary>
    /// Add <paramref name="armourClass"/> attached to applied <paramref name="buff"/>.
    /// </summary>
    /// <param name="buff">The applied buff.</param>
    /// <param name="armourClass">Armour class to be added.</param>
    public static void AddArmourClass(Buff buff, int armourClass) =>
        Extensions.Value.GetValue(buff, _ => new BuffExtension()).ArmourClass += armourClass;

    /// <summary>
    /// Add <paramref name="flatCritChance"/> attached to applied <paramref name="buff"/>.
    /// </summary>
    /// <param name="buff">The applied buff.</param>
    /// <param name="flatCritChance">Flat critical chance to be added.</param>
    public static void AddFlatCritChance(Buff buff, float flatCritChance) =>
        Extensions.Value.GetValue(buff, _ => new BuffExtension()).FlatCritChance += flatCritChance;
    
    /// <summary>
    /// Add <paramref name="flatCritMult"/> attached to applied <paramref name="buff"/>.
    /// </summary>
    /// <param name="buff">The applied buff.</param>
    /// <param name="flatCritMult">Flat critical multiplier to be added.</param>
    public static void AddFlatCritMult(Buff buff, float flatCritMult) =>
        Extensions.Value.GetValue(buff, _ => new BuffExtension()).FlatCritMultiplier += flatCritMult;

    /// <summary>
    /// Recalculate all sources of extra buff attributes except from applied buffs (in other words, wearables).
    /// </summary>
    public static void RecalculateExtraBuffAttributes()
    {
        var result = new ExtraBuffAttributes();
        var player = Game1.player;
        foreach (var equippedItem in player.GetEquippedItems())
        {
            var data = WearableTypeFacade.GetExtensionData(equippedItem);
            if (data?.ExtraBuffAttributes is null) continue;
            result.ArmourClass += (int)data.ExtraBuffAttributes.ArmorClass;
            result.FlatCritChance += data.ExtraBuffAttributes.FlatCriticalChance;
            result.FlatCritMultiplier += data.ExtraBuffAttributes.FlatCriticalMultiplier;
        }

        if (Utility.TryGetCurrentWeapon(out var weapon) && 
            WeaponExtensionDataAsset.Data.TryGetValue(weapon.ItemId, out var weaponData))
        {
            var state = WeaponStateEnabler.GetWeaponState(weapon.ItemId);
            if (state is WeaponStateEnabler.DefaultState)
                result.ArmourClass += weaponData.ArmorClass;
            else result.ArmourClass += WeaponStateEnabler.GetWeaponStateData(weapon.ItemId, state).ArmorClass ?? 0;
        }
        ExtraBuffAttributesValue.Value = result;
    }

    public static void RemoveBuffExtension(Buff buff)
    {
        Extensions.Value.Remove(buff);
    }

    public static int CalculateTotalArmourClass()
    {
        var buffArmourClass = 0;
        foreach (var (_, playerBuff) in Game1.player.buffs.AppliedBuffs)
        {
            buffArmourClass += GetBuffArmourClass(playerBuff);
        }

        return buffArmourClass + ExtraBuffAttributesValue.Value.ArmourClass;
    }

    public static float CalculateTotalFlatCritChance()
    {
        var buffFlatCritChance = 0f;
        foreach (var (_, playerBuff) in Game1.player.buffs.AppliedBuffs)
        {
            buffFlatCritChance += GetBuffFlatCritChance(playerBuff);
        }
        return buffFlatCritChance + ExtraBuffAttributesValue.Value.FlatCritChance;
    }

    public static float CalculateTotalFlatCritMultiplier()
    {
        var buffFlatCritMult = 0f;
        foreach (var (_, playerBuff) in Game1.player.buffs.AppliedBuffs)
        {
            buffFlatCritMult += GetBuffFlatCritMult(playerBuff);
        }
        return buffFlatCritMult + ExtraBuffAttributesValue.Value.FlatCritMultiplier;
    }
    
    /// <summary>
    /// Get armour class attached to given <paramref name="buff"/>.
    /// </summary>
    /// <param name="buff">Buff instance.</param>
    /// <returns>Buff's armour class.</returns>
    private static int GetBuffArmourClass(Buff buff) => 
        Extensions.Value.TryGetValue(buff, out var extension) ? extension.ArmourClass : 0;
    
    /// <summary>
    /// Get flat critical strike chance attached to given <paramref name="buff"/>.
    /// </summary>
    /// <param name="buff">Buff instance.</param>
    /// <returns>Buff's flat crit chance.</returns>
    private static float GetBuffFlatCritChance(Buff buff) => 
        Extensions.Value.TryGetValue(buff, out var extension) ? extension.FlatCritChance : 0f;
    
    /// <summary>
    /// Get flat critical strike multiplier attached to given <paramref name="buff"/>.
    /// </summary>
    /// <param name="buff">Buff instance.</param>
    /// <returns>Buff's flat crit multiplier.</returns>
    private static float GetBuffFlatCritMult(Buff buff) => 
        Extensions.Value.TryGetValue(buff, out var extension) ? extension.FlatCritMultiplier : 0f;
    
    [HarmonyPatch(typeof(BuffManager), nameof(BuffManager.Apply))]
    [HarmonyPostfix]
    [HarmonyPriority(Priority.HigherThanNormal)]
    private static void BuffManager_Apply_Postfix(Buff buff)
    {
        RemoveBuffExtension(buff);
        if (BuffExtensionDataAsset.Data.TryGetValue(buff.id, out var data))
        {
            if (data.ExtraAttributes is not null) 
                buff.AddExtraBuffEffects(data.ExtraAttributes);
            if (data is { DoTriggerEverySec: > 0, ActionsOnTrigger: not null } or { DoAnimationEverySec: > 0 })
            {
                var buffExtension = Extensions.Value.GetValue(buff, _ => new BuffExtension());
                buffExtension.ActionsOnTriggered = data.ActionsOnTrigger ?? new List<string>();
                buffExtension.DoTriggerEveryMillis = data.DoTriggerEverySec.ToMilliseconds();
                buffExtension.MaxTimesTriggered = data.MaxTriggerAmount != -2
                    ? data.MaxTriggerAmount
                    : int.MaxValue;
                buffExtension.DoAnimationEveryMillis = data.DoAnimationEverySec.ToMilliseconds();
                buffExtension.TemporaryAnimatedSprites = data.AnimationTemporaryAnimatedSprites ?? new List<string>();
            }
            foreach (var tas in data.TemporaryAnimatedSprites ?? new List<string>())
            {
                if (TemporaryAnimatedSpriteDataAsset.Data.TryGetValue(tas, out var tasData))
                {
                    AnimationUtils.SpawnTemporaryAnimatedSpriteForCharacter(Game1.player, tasData);
                } else Log.Error($"Unknown temporary animated sprite: '{tas}'.");
            }
            return;
        }
        if (buff.customFields.TryGetValue(BuffCustomFieldsArmourClassKey, out var value))
        {
            buff.AddExtraBuffEffects(new ExtraBuffAttributesData { ArmorClass = float.Parse(value) });
        }
        if (buff.customFields.TryGetValue(BuffCustomFieldsFlatCritChanceKey, out value))
        {
            buff.AddExtraBuffEffects(new ExtraBuffAttributesData { FlatCriticalChance = float.Parse(value) });
        }
        if (buff.customFields.TryGetValue(BuffCustomFieldsFlatCritMultKey, out value))
        {
            buff.AddExtraBuffEffects(new ExtraBuffAttributesData { FlatCriticalMultiplier = float.Parse(value) });
        }
    }
    
    /// <summary>
    /// Postfix to include any buffs where extensions stats are present in custom fields, but were not handled by <see cref="SObject.TryCreateBuffsFromData"/>
    /// due to not having buff effects, so that they will be applied with <see cref="Farmer.applyBuff(Buff)"/>.
    /// </summary>
    /// <param name="values">The result buff iterator.</param>
    /// <param name="__instance">The object instance.</param>
    /// <returns>The modified buff iterator.</returns>
    [HarmonyPatch(typeof(SObject), nameof(SObject.GetFoodOrDrinkBuffs))]
    [HarmonyPostfix]
    private static IEnumerable<Buff> Object_GetFoodOrDrinkBuffs_Postfix(IEnumerable<Buff> values,
        SObject __instance)
    {
        foreach (var buff in values)
        {
            yield return buff;
        }

        if (__instance.Edibility <= -300 || !Game1.objectData.TryGetValue(__instance.ItemId, out var value))
            yield break;
        List<ObjectBuffData?>? buffs = value.Buffs;
        if (buffs is null || buffs.Count <= 0)
            yield break;
        var durationMultiplier = __instance.Quality != 0 ? 1.5f : 1f;
        
        foreach (var buffData in buffs)
        {
            if (buffData is null) continue;
            // already was handled, no need to handle again
            if (buffData.CustomAttributes is not null) continue;
            // not containing buff extensions
            if (!buffData.CustomFields.ContainsKey(BuffCustomFieldsArmourClassKey) &&
                !buffData.CustomFields.ContainsKey(BuffCustomFieldsFlatCritChanceKey) &&
                !buffData.CustomFields.ContainsKey(BuffCustomFieldsFlatCritMultKey))
            {
                continue;
            }
            // a food/drink buff with custom fields set with extensions, but no additional buff effects and thus was not handled in TryCreateBuffsFromData iterator
            var text = buffData.BuffId;
            // look i don't want to transpile whatever happens to iterator methods
            // todo: maybe do
            var num = !string.IsNullOrWhiteSpace(text);
            if (!num)
            {
                text = value.IsDrink ? "drink" : "food";
            }
            Texture2D? iconTexture = null;
            var iconSheetIndex = -1;
            if (buffData.IconTexture != null)
            {
                iconTexture = Game1.content.Load<Texture2D>(buffData.IconTexture);
                iconSheetIndex = buffData.IconSpriteIndex;
            }
            var duration = -1;
            if (buffData.Duration == -2)
            {
                duration = -2;
            }
            else if (buffData.Duration != 0)
            {
                duration = (int)(buffData.Duration * durationMultiplier) * Game1.realMilliSecondsPerGameMinute;
            }
            var isDebuff = buffData.IsDebuff;
            var color = SUtility.StringToColor(buffData.GlowColor);
            var buff = new Buff(text, __instance.name, __instance.displayName, duration, iconTexture, iconSheetIndex, isDebuff: isDebuff);
            buff.customFields.TryAddMany(buffData.CustomFields);
            if (color.HasValue)
            {
                buff.glow = color.Value;
            }

            yield return buff;
        }
    }
    
    [HarmonyPatch(typeof(Buff), nameof(Buff.update))]
    [HarmonyPostfix]
    private static void Buff_update_Postfix(Buff __instance, bool __result, GameTime time)
    {
        if (!__result)
        {
            if (Extensions.Value.TryGetValue(__instance, out var buffExtension))
            {
                if (buffExtension.DoTriggerEveryMillis > 0)
                {
                    buffExtension.TriggerMillisElapsed += time.ElapsedGameTime.Milliseconds;
                    if (buffExtension.TriggerMillisElapsed >= buffExtension.DoTriggerEveryMillis)
                    {
                        buffExtension.TriggerMillisElapsed = 0;
                        if (buffExtension.TimesTriggered < buffExtension.MaxTimesTriggered)
                        {
                            buffExtension.ActionsOnTriggered.ForEach(action =>
                                Utility.RunAndLogAction(action, $"buff '{__instance.id}'"));
                            buffExtension.TimesTriggered += 1;
                        }
                        
                    }
                }
                if (buffExtension.DoAnimationEveryMillis > 0)
                {
                    buffExtension.AnimationTicksElapsed += time.ElapsedGameTime.Milliseconds;
                    if (buffExtension.AnimationTicksElapsed >= buffExtension.DoAnimationEveryMillis)
                    {
                        foreach (var tas in buffExtension.TemporaryAnimatedSprites)
                        {
                            if (TemporaryAnimatedSpriteDataAsset.Data.TryGetValue(tas, out var tasData))
                            {
                                AnimationUtils.SpawnTemporaryAnimatedSpriteForCharacter(Game1.player, tasData);
                            } else Log.Error($"Unknown temporary animated sprite: '{tas}'.");
                        }
                        buffExtension.AnimationTicksElapsed = 0;
                    }
                }
            }
            return;
        }
        RemoveBuffExtension(__instance);
    }
    
    private class BuffExtension : ExtraBuffAttributes
    {

        public int DoTriggerEveryMillis;
        
        public List<string> ActionsOnTriggered = new ();

        public int TimesTriggered;
        
        public int MaxTimesTriggered;

        public int TriggerMillisElapsed;
        
        public int DoAnimationEveryMillis;
        
        public int AnimationTicksElapsed;

        public List<string> TemporaryAnimatedSprites = new ();
    }
    
    private class ExtraBuffAttributes
    {
        public int ArmourClass;
        
        public float FlatCritChance;
        
        public float FlatCritMultiplier;
    }
}
