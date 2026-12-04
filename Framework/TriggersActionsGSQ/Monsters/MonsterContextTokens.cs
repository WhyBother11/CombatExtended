using static CombatExtended.Framework.TriggersActionsGSQ.Util.TriggerActionGSQTokenUtils;
using System.Diagnostics.CodeAnalysis;
using CombatExtended.Framework.Core.Monsters.Stats;
using CombatExtended.Framework.TriggersActionsGSQ.ContextTokens;
using CombatExtended.Framework.TriggersActionsGSQ.Util;
using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.Monsters;

namespace CombatExtended.Framework.TriggersActionsGSQ.Monsters;

[TriggerActionGSQToken_Holder]
public class MonsterContextTokens
{
    [ContextToken]
    [MonsterContextAware]
    private static bool MonsterStat(string[] query, [NotNullWhen(true)] out string? replacement, ContextTokenContext ctx,
        Monster? monster)
    {
        if (!ArgUtility.TryGet(query, 1, out var type, out var error))
            return ContextTokenParser.LogContextTokenError(query, error, out replacement);
        if (!Enum.TryParse<MonsterStatType>(type, out var statType))
            return ContextTokenParser.LogContextTokenError(query, $"Cannot parse monster stat type: '{type}'.", out replacement);
        if (monster is not null)
        {
            var statValue = MonsterStatTypeFacade.GetValue(monster, statType);
            if (statValue is null)
                return ContextTokenParser.LogContextTokenError(query, $"Unsupported stat type: '{type}'", out replacement);
            replacement = statValue.ToString();
            #pragma warning disable CS8762
            // why
            return true;
            #pragma warning restore CS8762
        }
        if (!RequireContextModData(ctx.TargetItem?.modData, ModDataKeys.MonsterStatItemKeyFactory(statType),
                out var value, "Monster", out error))
        {
            return ContextTokenParser.LogContextTokenError(query, error, out replacement);
        }
        replacement = value;
        return true;
    }

    [ContextToken]
    [MonsterContextAware]
    private static bool MonsterBuffStacks(string[] query, [NotNullWhen(true)] out string? replacement,
        ContextTokenContext ctx, Monster? monster)
    {
        if (!ArgUtility.TryGet(query, 1, out var monsterBuffId, out var error))
            return ContextTokenParser.LogContextTokenError(query, error, out replacement);
        if (monster is not null)
        {
            replacement = monster.modData.TryGetValue($"{Id}_Stacks_{monsterBuffId}", out var value)
                ? value : "0";
            return true;
        }
        if (!RequireContextModData(ctx.TargetItem?.modData, ModDataKeys.MonsterBuffStacksItemKey, out var monsterBuffsStacksStr,
                "Monster", out error))
            return ContextTokenParser.LogContextTokenError(query, error, out replacement);
        var itemMonsterBuffStacks = monsterBuffsStacksStr.Split(' ');
        for (var i = 0; i < itemMonsterBuffStacks.Length; i+=2)
        {
            var itemMonsterBuffId = itemMonsterBuffStacks[i];
            var stackAmount = itemMonsterBuffStacks[i+1];
            if (itemMonsterBuffId == monsterBuffId)
            {
                replacement = stackAmount;
                return true;
            }
        }

        var buffs = ctx.TargetItem!.modData[ModDataKeys.MonsterBuffsItemKey].Split(' ');
        foreach (var buff in buffs)
        {
            if (buff == monsterBuffId)
            {
                replacement = "1";
                return true;
            }
        }
        replacement = "0";
        return true;
    }
}
