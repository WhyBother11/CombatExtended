using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using CombatExtended.Framework.Core.Damage;
using CombatExtended.Framework.Core.Monsters.Buffs;
using CombatExtended.Framework.Core.Monsters.Stats;
using CombatExtended.Framework.Core.Monsters.Statuses;
using CombatExtended.Framework.Core.Monsters.Tags;
using CombatExtended.Framework.Data.Damage;
using CombatExtended.Framework.Data.Monsters;
using CombatExtended.Framework.TriggersActionsGSQ.Util;
using CombatExtended.Framework.Util;
using CombatExtended.Integrations.Compatibility;
using StardewValley;
using StardewValley.Monsters;
using Utility = CombatExtended.Framework.Util.Utility;

namespace CombatExtended.Framework.Core.Monsters;

public static class Extensions
{
    /// <summary>
    /// Get resistance data from <paramref name="monster"/>'s <see cref="Monster.modData"/>.
    /// </summary>
    /// <param name="monster">Monster instance.</param>
    /// <returns><see cref="CombinedResistance"/> of <paramref name="monster"/></returns>
    public static CombinedResistance GetResistances(this Monster monster)
    {
        var serialized = monster.modData["Resistance".PrependId()];
        var dict = JsonSerializer.Deserialize<Dictionary<string, int>>(serialized) 
                   ?? new Dictionary<string, int>();
        return new CombinedResistance(dict.ToDictionary(kvp => kvp.Key, kvp => ResistanceExtensions.GetByCode(kvp.Value)));
    }

    /// <summary>
    /// Update resistance data or add to <paramref name="monster"/>'s <see cref="Monster.modData"/>.
    /// </summary>
    /// <param name="monster">Monster instance.</param>
    /// <param name="resistance"><see cref="CombinedResistance"/>.</param>
    public static void UpdateResistance(this Monster monster, CombinedResistance resistance)
    {
        var serialized = JsonSerializer.Serialize(resistance.Resistances);
        monster.modData["Resistance".PrependId()] = serialized;
    }

    public static void ApplyArmourClass(this Monster monster, int ac)
    {
        monster.modData[MonsterStats.ArmourClassModDataKey] = ac.ToString();
        monster.missChance.Value = MonsterStats.MissChanceWithArmourClass(monster, ac);
    }

    public static void AddArmourClass(this Monster monster, int delta)
    {
        var resultAc = monster.GetArmourClass() + delta;
        monster.modData[MonsterStats.ArmourClassModDataKey] = resultAc.ToString();
        monster.missChance.Value = MonsterStats.MissChanceWithArmourClassDelta(monster, delta);
    }

    [SuppressMessage("ReSharper", "SpecifyACultureInStringConversionExplicitly",
        Justification = "Not displayed, for internal use.")]
    public static void ApplyWeight(this Monster monster, float weight)
    {
        monster.modData[MonsterStats.WeightModDataKey] = weight.ToString();
    }

    public static void AddWeight(this Monster monster, float delta)
    {
        var resultWeight = monster.GetWeight() + delta;
        monster.ApplyWeight(resultWeight);
    }
    
    [SuppressMessage("ReSharper", "SpecifyACultureInStringConversionExplicitly",
        Justification = "Not displayed, for internal use.")]
    public static void ApplyHitMissRate(this Monster monster, float rate)
    {
        monster.modData[MonsterStats.HitMissRateModDataKey] = rate.ToString();
    }

    public static void AddHitMissRate(this Monster monster, float delta)
    {
        var resultRate = monster.GetHitMissRate() + delta;
        monster.ApplyHitMissRate(resultRate);
    }

    public static int GetArmourClass(this Monster monster)
    {
        if (monster.modData.TryGetValue(MonsterStats.ArmourClassModDataKey, out var ac))
            return int.Parse(ac);
        return MonsterStats.DefaultArmourClass;
    }

    public static float GetWeight(this Monster monster)
    {
        if (monster.modData.TryGetValue(MonsterStats.WeightModDataKey, out var weight))
            return MathF.Max(-6, float.Parse(weight));
        return MonsterStats.DefaultWeight;
    }

    [SuppressMessage("ReSharper", "SpecifyACultureInStringConversionExplicitly",
        Justification = "Not displayed, for internal use.")]
    public static float GetHitMissRate(this Monster monster)
    {
        var value = float.Parse(
            monster.modData.GetValueOrDefault(MonsterStats.HitMissRateModDataKey,
                MonsterStats.DefaultHitMissRate.ToString())
        );
        return Math.Clamp(value, 0f, 1f);
    }
    
    /// <summary>
    /// Get unsorted monster specific list of <see cref="Tag"/> based on <see cref="Monster.Name"/>.
    /// </summary>
    /// <param name="monster">Monster instance.</param>
    /// <returns>List of monster specific tags.</returns>
    public static List<Tag> GetTags(this Monster monster)
    {
        return Tag.GetTags(monster).WithCompatibility(monster,
            m => (Tag.TryGetTags(m.Name, out var tags), tags ?? new List<Tag>()),
            t => (Tag.TryGetTags(t, out var tags), tags ?? new List<Tag>()),
            tags => tags
        );
    }
    
    public static Dictionary<string, MonsterStatusData> GetDataMonsterStatuses(this Monster monster)
    {
        if (!MonsterExtensionDataAsset.Data.ContainsKey(monster.Name) || 
            MonsterExtensionDataAsset.Data[monster.Name].Statuses == null)
            return new Dictionary<string, MonsterStatusData>();
        var monsterStatuses = ArgUtility.SplitBySpace(MonsterExtensionDataAsset.Statuses[monster.Name]);
        return monsterStatuses.Select(id =>
                (id, MonsterStatusDataAsset.Data.GetValueOrDefault(id))
            ).Where(tuple => tuple.Item2 != null)
            .Select(tuple => (tuple.id, tuple.Item2!))
            .ToDictionary(tuple => tuple.id, tuple => tuple.Item2);
    }

    /// <summary>
    /// Get monster's armour class based on monster extension data.
    /// </summary>
    /// <param name="monster">Monster instance.</param>
    /// <returns>Monster's armour class.</returns>
    public static int GetDataArmourClass(this Monster monster)
    {
        return (MonsterStats.DefaultArmourClass + MonsterStats.GetMonsterStat<int>(MonsterStatType.ArmorClass, monster))
            .WithCompatibility(monster,
                m => (MonsterStats.TryGetMonsterStat(MonsterStatType.ArmorClass, m.Name, out int? armourClass), armourClass ?? -1),
                t => (MonsterStats.TryGetMonsterStat(MonsterStatType.ArmorClass, t, out int? armourClass), armourClass ?? -1),
                extraAc => MonsterStats.DefaultArmourClass + extraAc
            );
    }

    public static float GetDataWeight(this Monster monster)
    {
        return (MonsterStats.DefaultWeight + MonsterStats.GetMonsterStat<float>(MonsterStatType.Weight, monster))
            .WithCompatibility(monster,
                m => (MonsterStats.TryGetMonsterStat(MonsterStatType.Weight, m.Name, out float? weight), weight ?? -1),
                t => (MonsterStats.TryGetMonsterStat(MonsterStatType.Weight, t, out float? weight), weight ?? -1),
                extraWeight => MonsterStats.DefaultWeight + extraWeight
            );
    }

    public static float GetDataHitMissRate(this Monster monster)
    {
        return (MonsterStats.DefaultHitMissRate + MonsterStats.GetMonsterStat<float>(MonsterStatType.HitMissRate, monster))
            .WithCompatibility(monster,
                m => (MonsterStats.TryGetMonsterStat(MonsterStatType.HitMissRate, m.Name, out float? rate), rate ?? -1),
                t => (MonsterStats.TryGetMonsterStat(MonsterStatType.HitMissRate, t, out float? rate), rate ?? -1),
                extraRate => MonsterStats.DefaultHitMissRate + extraRate
            );
    }

    /// <summary>
    /// Whether monster should be interacted with (receive damage, buffs, and so on).
    /// </summary>
    /// <param name="monster">Monster instance.</param>
    /// <returns>If monster should be interacted with.</returns>
    public static bool ShouldBeInteractedWith(this Monster monster)
    {
        if (monster.IsInvisible) return false;
        return monster switch
        {
            Mummy { reviveTimer.Value: > 0 } => false,
            RockCrab { waiter: true } => false,
            Spiker => false,
            Bug { isArmoredBug.Value: true } => false,
            _ => true
        };
    }
    
    /// <summary>
    /// Check if monster buff should be applied to the given <paramref name="monster"/>, based on <see cref="MonsterBuffData.ApplyCondition"/>.
    /// </summary>
    /// <param name="monster">The monster to apply monster buff to.</param>
    /// <param name="monsterBuffId">ID of monster buff to be applied.</param>
    /// <returns>Whether monster buff should be applied.</returns>
    public static bool CheckMonsterBuffApplyCondition(this Monster monster, string monsterBuffId)
    {
        var condition = MonsterBuffDataAsset.Data[monsterBuffId].ApplyCondition;
        if (condition is null) return true;
        
        var item = ItemRegistry.Create("(O)168");
        item.PackMonsterInfo(monster);
        return GameStateQuery.CheckConditions(condition, location: monster.currentLocation, targetItem: item);
    }
    
    public static bool DoesOccupyTile(this Monster monster, Vector2 tile)
    {
        var monsterTile = monster.Tile;
        return monsterTile.Y >= tile.Y && 
               Math.Abs(monsterTile.X - tile.X) <= monster.Sprite.SpriteWidth / 16f &&
               Math.Abs(monsterTile.Y - tile.Y) <= monster.Sprite.SpriteHeight / 16f;
    }

    public static Vector2 GetTopLeftCorner(this Monster monster)
    {
        var position = monster.Position;
        var width = monster.Sprite.SpriteWidth;
        var height = monster.Sprite.SpriteHeight;
        switch (monster)
        {
            case GreenSlime: break;
            case Fly:
                position.Y -= 64; break;
            case Serpent:
                position.Y += 32; break;
            case Bat { magmaSprite.Value: true }:
                position.Y -= 16; break;
            case Bat:
                position.Y += 4; break;
            case BigSlime:
                position.Y += 16; break;
            case DinoMonster:
                position.Y -= 56; break;
            case SquidKid or DwarvishSentry or Bug:
                position.Y -= 32; break;
            case { Sprite: { SpriteWidth: 16, SpriteHeight: 16 } }: break;
            case { Sprite.SpriteHeight: > 16 }:
                position.Y -= (height - 16) * 4; break;
        }
        return position;
    }

    /// <summary>
    /// Get list of monster's buff from <paramref name="monster"/>'s mod data, taking most values from monster buff data,
    /// with only stack amount being actual value if the monster buff is stackable. That is, duration ticks elapsed and
    /// other values managed directly by <see cref="Managers.MonsterBuffs.HostMonsterBuffManager"/>.
    /// </summary>
    /// <param name="monster"></param>
    /// <returns></returns>
    public static List<MonsterBuff> GetMonsterBuffs(this Monster monster)
    {
        if (!monster.modData.TryGetValue(MonsterBuff.MonsterModDataBuffsKey, out var buffsStr))
            return new List<MonsterBuff>();
        var buffsIds = buffsStr.Split(' ');
        return buffsIds.Where(id => id.Any()).Select(id =>
        {
            var buff = MonsterBuff.Create(id);
            if (buff is StackableMonsterBuff stackableMonsterBuff && monster.modData.TryGetValue(
                    $"{Id}_Stacks_{stackableMonsterBuff.Id}", out var stacks))
            {
                stackableMonsterBuff.Stacks = int.Parse(stacks);
            }
            return buff;
        }).ToList();
    }

    #region MonsterAttributes
    /// <summary>
    /// Apply monster buff <paramref name="attributes"/> to given <paramref name="monster"/>.
    /// </summary>
    /// <param name="monster">The monster instance.</param>
    /// <param name="attributes">The monster buff attributes to apply.</param>
    public static void ApplyMonsterBuffAttributes(this Monster monster, MonsterBuffAttributes attributes)
    {
        monster.ApplyMonsterBuffAttributesRevertable(attributes);
        monster.ApplyMonsterBuffAttributesDamage(attributes);
    }

    public static void ApplyMonsterBuffAttributesRevertable(this Monster monster, MonsterBuffAttributes attributes)
    {
        monster.ApplyMonsterAttributesRevertable(attributes);
    }
    
    public static void ApplyMonsterBuffAttributesDamage(this Monster monster, MonsterBuffAttributes attributes)
    {
        monster.ApplyMonsterAttributesDamage(attributes);
    }
    
    /// <summary>
    /// Revert back monster buff <paramref name="attributes"/> from given <paramref name="monster"/>.
    /// </summary>
    /// <param name="monster">The monster instance.</param>
    /// <param name="attributes">The monster buff attributes to remove.</param>
    public static void RemoveMonsterBuffAttributes(this Monster monster, MonsterBuffAttributes attributes)
    {
        monster.RemoveMonsterAttributes(attributes);
    }
    
    /// <summary>
    /// Apply monster status <paramref name="attributes"/> to given <paramref name="monster"/>.
    /// </summary>
    /// <param name="monster">The monster instance.</param>
    /// <param name="attributes">The monster status attributes to apply.</param>
    public static void ApplyMonsterStatusAttributes(this Monster monster, MonsterStatusAttributes attributes)
    {
        monster.ApplyMonsterAttributesRevertable(attributes);
        monster.ApplyMonsterAttributesDamage(attributes);
    }
    
    /// <summary>
    /// Revert back monster status <paramref name="attributes"/> from given <paramref name="monster"/>.
    /// </summary>
    /// <param name="monster">The monster instance.</param>
    /// <param name="attributes">The monster status attributes to remove.</param>
    public static void RemoveMonsterStatusAttributes(this Monster monster, MonsterStatusAttributes attributes)
    {
        monster.RemoveMonsterAttributes(attributes);
    }
    
    public static void ApplyMonsterAttributesRevertable(this Monster monster, MonsterAttributes attributes)
    {
        monster.DamageToFarmer += (int) attributes.Attack;
        monster.resilience.Value += (int) attributes.Resilience;
        monster.MaxHealth += (int) attributes.MaxHealth;
        monster.Health += (int) attributes.Health;
        monster.missChance.Value += (int) attributes.MissChance;
        monster.AddArmourClass((int) attributes.ArmourClass);
        monster.AddWeight(attributes.Weight);
        monster.AddHitMissRate(attributes.HitMissRate);
        if (attributes.StunTime.Equals(-2f)) monster.stunTime.Value = int.MaxValue;
        else monster.stunTime.Value += (int) attributes.StunTime;
        //monster.Speed += (int)attributes.Speed;
        monster.addedSpeed += attributes.Speed;
        foreach (var attributesResistance in attributes.Resistances)
        {
            if (!DamageTypeDataAsset.Exists(attributesResistance.DamageType))
            {
                Log.Warn($"Unknown damage type ID: {attributesResistance.DamageType}.");
                continue;
            }

            var current = monster.GetResistances();
            if (attributesResistance.Delta >= 0) current.IncreaseResistance(attributesResistance.DamageType, 
                (int) attributesResistance.Delta);
            else current.LowerResistance(attributesResistance.DamageType, (int) Math.Abs(attributesResistance.Delta));
        }
    }

    public static void ApplyMonsterAttributesDamage(this Monster monster, MonsterAttributes attributes)
    {
        foreach (var attributesDamage in attributes.Damages)
        {
            Utility.TryWithWarning<KeyNotFoundException>(Log, () =>
            {
                Utility.GetTokenizableMinMaxValues(monster, attributesDamage.MinDamage, attributesDamage.MaxDamage,
                    out var minDamage, out var maxDamage);
                var damageRoll = Game1.random.Next(minDamage, maxDamage + 1);
                var damageType = DamageTypeUtils.DamageTypes[attributesDamage.DamageType];
                monster.currentLocation.DamageMonsterDirectly(monster, damageRoll, Game1.player, damageType);
            }, $"Ignored unknown damage type ID: '{attributesDamage.DamageType}'.");
        }
    }
    
    /// <summary>
    /// Revert back monster <paramref name="attributes"/> from given <paramref name="monster"/>.
    /// </summary>
    /// <param name="monster">The monster instance.</param>
    /// <param name="attributes">The monster attributes to remove.</param>
    public static void RemoveMonsterAttributes(this Monster monster, MonsterAttributes attributes)
    {
        monster.DamageToFarmer -= (int) attributes.Attack;
        monster.resilience.Value -= (int) attributes.Resilience;
        monster.MaxHealth -= (int) attributes.MaxHealth;
        monster.missChance.Value -= (int) attributes.MissChance;
        monster.AddArmourClass((int) -attributes.ArmourClass);
        monster.AddWeight(-attributes.Weight);
        monster.AddHitMissRate(-attributes.HitMissRate);
        if (attributes.StunTime.Equals(-2f)) monster.stunTime.Value = 0;
        else monster.stunTime.Value -= (int) attributes.StunTime;
        //monster.Speed -= (int)attributes.Speed;
        monster.addedSpeed -= attributes.Speed;
        foreach (var attributesResistance in attributes.Resistances)
        {
            if (!DamageTypeDataAsset.Exists(attributesResistance.DamageType))
            {
                Log.Warn($"Unknown damage type ID: {attributesResistance.DamageType}.");
                continue;
            }

            var current = monster.GetResistances();
            if (attributesResistance.Delta >= 0) current.LowerResistance(attributesResistance.DamageType, 
                (int) attributesResistance.Delta);
            else current.IncreaseResistance(attributesResistance.DamageType, (int) Math.Abs(attributesResistance.Delta));
        }
    }
    #endregion
}
