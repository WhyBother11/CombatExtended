using System.Text;
using CombatExtended.Framework.Data.Monsters;
using CombatExtended.Framework.Util;
using StardewValley.Monsters;

namespace CombatExtended.Framework.Core.Monsters.Buffs;

/// <summary>
/// The implementation of monster buff that can be stacked.
/// </summary>
public class StackableMonsterBuff : MonsterBuff
{
    
    public const string StackableMonsterBuffType = "Stackable";
    
    /// <summary>
    /// The current amount of this monster buff's stacks.
    /// </summary>
    public int Stacks { get; set; }
    
    /// <summary>
    /// The maximum possible amount of this monster buff's stacks.
    /// </summary>
    public int MaxStacks { get; set; }
    
    /// <summary>
    /// The buff attributes to apply to affected monster for every additional stack (that is, not the first one).
    /// </summary>
    public MonsterBuffAttributes AttributesPerStack { get; set; }
    
    /// <summary>
    /// The buff attributes to apply to affected monster for every additional stack (that is, not the first one), whenever
    /// this monster buff is triggered.
    /// </summary>
    public MonsterBuffAttributes TriggerAttributesPerStack { get; set; }

    private int _maxStacksPure;

    protected StackableMonsterBuff(string id, MonsterBuffData data) : base(id, data)
    {
        if (data.StackableData is null)
        {
            Log.Error($"Stackable buff {id} has not stackable data.");
            AttributesPerStack = MonsterBuffAttributes.CreateEmpty();
            TriggerAttributesPerStack = MonsterBuffAttributes.CreateEmpty();
            return;
        }

        var stackableData = data.StackableData;
        MaxStacks = stackableData.MaxStacks.CheckIfIndefiniteAndModify(v => v);
        _maxStacksPure = MaxStacks;
        AttributesPerStack = stackableData.AttributesPerStack is not null
            ? MonsterBuffAttributes.Create(stackableData.AttributesPerStack) : MonsterBuffAttributes.CreateEmpty();
        TriggerAttributesPerStack = stackableData.TriggerAttributesPerStack is not null
            ? MonsterBuffAttributes.Create(stackableData.TriggerAttributesPerStack) : MonsterBuffAttributes.CreateEmpty();
    }

    public override void Apply(Monster monster)
    {
        base.Apply(monster);
        Stacks += 1;
        monster.modData[$"{ModBindings.Id}_Stacks_{Id}"] = Stacks.ToString();
    }

    public override void Trigger(Monster monster)
    {
        base.Trigger(monster);
        var effectiveStacks = Stacks - 1;
        if (effectiveStacks <= 0) return;
        monster.ApplyMonsterBuffAttributes(GetAttributesWithStacks(TriggerAttributesPerStack, effectiveStacks));
    }

    public override void Renew(Monster monster)
    {
        base.Renew(monster);
        if (Stacks != MaxStacks) 
            UpdateMonsterBuffAttributesForExtraStacks(monster, 1);
        OnStackApplied(monster);
    }

    protected override StringBuilder AppendDescription(StringBuilder description)
    {
        return description
            .If(_maxStacksPure > 0,
                value => value.OnNewLine(string.Format(
                    Helper.Translation.Get("string.monster-buff.description.stackable.max-stacks"),
                    _maxStacksPure.ToString()
                )))
            .If(_maxStacksPure is Utility.Indefinite, 
                value => value.OnNewLine(
                Helper.Translation.Get("string.monster-buff.description.stackable.max-stacks.indefinite"))
            );
    }

    protected override void AddBuffToMonster(Monster monster)
    {
        base.AddBuffToMonster(monster);
        // will be called only when buff is applied but not on additional stacks
        monster.modData[$"{ModBindings.Id}_Stacks_{Id}"] = Stacks.ToString();
    }

    protected override void RemoveBuffFromMonster(Monster monster)
    {
        base.RemoveBuffFromMonster(monster);
        monster.modData[$"{ModBindings.Id}_Stacks_{Id}"] = null;
    }

    /// <summary>
    /// Recalculate total monster buff effects for given <paramref name="monster"/> once the amount of stacks of this monster
    /// buff is changed by <paramref name="delta"/>.
    /// </summary>
    /// <param name="monster">The monster to which this monster buff was applied.</param>
    /// <param name="delta">The difference between previous and current amount of stacks.</param>
    protected void UpdateMonsterBuffAttributesForExtraStacks(Monster monster, int delta)
    {
        var effectiveStacks = Stacks - 1;
        if (effectiveStacks > 0)
        {
            monster.RemoveMonsterBuffAttributes(GetAttributesWithStacks(AttributesPerStack, effectiveStacks));
            for (var i = 0; i < TimesTriggered; i++)
            {
                monster.RemoveMonsterBuffAttributes(GetAttributesWithStacks(TriggerAttributesPerStack, effectiveStacks));
            }
        }
        Stacks = Math.Clamp(0, Stacks + delta, MaxStacks);
        monster.modData[$"{ModBindings.Id}_Stacks_{Id}"] = Stacks.ToString();
        effectiveStacks = Stacks - 1;
        if (effectiveStacks <= 0) return;
        // recalculate revertable buff attributes
        monster.ApplyMonsterBuffAttributesRevertable(GetAttributesWithStacks(AttributesPerStack, effectiveStacks));
        for (var i = 0; i < TimesTriggered; i++)
        {
            monster.ApplyMonsterBuffAttributesRevertable(GetAttributesWithStacks(TriggerAttributesPerStack, effectiveStacks));
        }
    }

    /// <summary>
    /// Raised when additional stack of this monster buff is applied.
    /// </summary>
    /// <param name="monster">The monster to which this monster buff was applied.</param>
    protected virtual void OnStackApplied(Monster monster) {}

    public override void End(Monster monster)
    {
        base.End(monster);
        UpdateMonsterBuffAttributesForExtraStacks(monster, -Stacks);
    }

    private static MonsterBuffAttributes GetAttributesWithStacks(MonsterBuffAttributes attributes, int stacks)
    {
        var effectiveStacks = stacks - 1;
        if (effectiveStacks <= 0) return MonsterBuffAttributes.CreateEmpty();
        return new MonsterBuffAttributes
        {
            Attack = attributes.Attack * effectiveStacks,
            Resilience = attributes.Resilience * effectiveStacks,
            Health = attributes.Health * effectiveStacks,
            MaxHealth = attributes.MaxHealth * effectiveStacks,
            MissChance = attributes.MissChance * effectiveStacks,
            ArmourClass = attributes.ArmourClass * effectiveStacks,
            Weight = attributes.Weight * effectiveStacks,
            HitMissRate = attributes.HitMissRate * effectiveStacks,
            StunTime = attributes.StunTime * effectiveStacks,
            Speed = attributes.Speed * effectiveStacks,
            Damages = attributes.Damages.Select(damage => new MonsterAttributes.DamageData
            {
                DamageType = damage.DamageType,
                // yeah...
                MinDamage = $"<Query {damage.MinDamage} Mul {effectiveStacks}>",
                MaxDamage = $"<Query {damage.MaxDamage} Mul {effectiveStacks}>"
            }).ToList(),
            Resistances = attributes.Resistances.Select(resistance => new MonsterAttributes.ResistanceData
            {
                DamageType = resistance.DamageType,
                Delta = resistance.Delta * effectiveStacks,
            }).ToList()
        };
    }

    public static StackableMonsterBuff Create(string id, MonsterBuffData data)
    {
        if (data.StackableData is not null && data.StackableData.IndependentStacks)
            return IndependentlyStackableMonsterBuff.Create(id, data);
        return new StackableMonsterBuff(id, data);
    }
}
