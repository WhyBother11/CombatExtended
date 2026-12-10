using System.Text;
using CombatExtended.Framework.Data.Monsters;
using StardewValley.Monsters;

namespace CombatExtended.Framework.Core.Monsters.Buffs;

/// <summary>
/// The implementation of stackable monster buff with stack timers being independent.
/// </summary>
public class IndependentlyStackableMonsterBuff : StackableMonsterBuff
{
    
    /// <summary>
    /// The list of timers for all of independent stacks.
    /// </summary>
    public readonly LinkedList<int> StackTimers = new ();
    
    protected IndependentlyStackableMonsterBuff(string id, MonsterBuffData data) : base(id, data) {}

    /// <summary>
    /// Raised when <paramref name="expiredAmount"/> of stack timers expire, to update monster buff attributes.
    /// </summary>
    /// <param name="monster">The monster to which this monster buff was applied.</param>
    /// <param name="expiredAmount">The expired amount of stacks.</param>
    public void OnIndependentStacksExpired(Monster monster, int expiredAmount)
    {
        if (expiredAmount <= 0) return;
        UpdateMonsterBuffAttributesForExtraStacks(monster, -expiredAmount);
    }

    public override void Apply(Monster monster)
    {
        base.Apply(monster);
        StackTimers.AddLast(DurationTicks);
    }

    protected override void OnStackApplied(Monster monster)
    {
        if (Stacks == MaxStacks) StackTimers.RemoveFirst();
        StackTimers.AddLast(DurationTicks);
    }

    public override string Update(Monster monster, int elapsedTicks)
    {
        var result = base.Update(monster, elapsedTicks);
        if (result is MonsterBuffUpdateConstants.AlreadyEnded or MonsterBuffUpdateConstants.JustEnded)
            return result;
        var stacks = 0;
        for (var node = StackTimers.First; node is not null; node = node.Next)
        {
            if (node.Value > 0) stacks++;
            node.Value -= elapsedTicks;
        }
        var expired = Stacks - stacks;
        OnIndependentStacksExpired(monster, expired);
        return result;
    }

    protected override StringBuilder AppendDescription(StringBuilder description)
    {
        return description
            .Append(' ')
            .Append(Helper.Translation.Get("string.monster-buff.description.stackable.independent-stacks"));
    }

    public new static IndependentlyStackableMonsterBuff Create(string id, MonsterBuffData data)
    {
        return new IndependentlyStackableMonsterBuff(id, data);
    }
}
