using static CombatExtended.Framework.TriggersActionsGSQ.Util.TriggerActionGSQTokenUtils;
using CombatExtended.Framework.Core.Monsters.Stats;
using CombatExtended.Framework.TriggersActionsGSQ.Tokenizables;
using CombatExtended.Framework.TriggersActionsGSQ.Util;
using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.Monsters;
using StardewValley.TokenizableStrings;

namespace CombatExtended.Framework.TriggersActionsGSQ.Monsters;

[TriggerActionGSQToken_Holder]
public class MonsterTokenizableStrings
{
    [TokenizableString]
    [MonsterContextAware]
    private static bool MonsterStat(string[] query, out string replacement, Random random, Farmer player, 
        Monster? monster)
    {
        if (!ArgUtility.TryGet(query, 1, out var type, out var error))
            return TokenParser.LogTokenError(query, error, out replacement);
        if (!Enum.TryParse<MonsterStatType>(type, out var statType))
            return TokenParser.LogTokenError(query, $"Cannot parse monster stat type: '{type}'.", out replacement);
        if (monster is not null)
        {
            var statValue = MonsterStatTypeFacade.GetValue(monster, statType);
            if (statValue is null)
                return TokenParser.LogTokenError(query, $"Unsupported stat type: '{type}'", out replacement);
            #pragma warning disable CS8601
            // why
            replacement = statValue.ToString();
            return true;
            #pragma warning restore CS8601
        }
        var ctx = TokenContext.Value;
        if (!RequireContextModData(ctx?.TargetItem?.modData, ModDataKeys.MonsterStatItemKeyFactory(statType),
                out var value, "Monster", out error))
        {
            return TokenParser.LogTokenError(query, error, out replacement);
        }
        replacement = value;
        return true;
    }

    [TokenizableString]
    [MonsterContextAware]
    private static bool MonsterBuffStacks(string[] query, out string replacement, Random random, Farmer player, 
        Monster? monster)
    {
        if (!ArgUtility.TryGet(query, 1, out var monsterBuffId, out var error))
            return TokenParser.LogTokenError(query, error, out replacement);
        if (monster is not null)
        {
            replacement = monster.modData.TryGetValue($"{Id}_Stacks_{monsterBuffId}", out var value)
                ? value : "0";
            return true;
        }
        var ctx = TokenContext.Value;
        if (!RequireContextModData(ctx?.TargetItem?.modData, ModDataKeys.MonsterBuffStacksItemKey, 
                out var monsterBuffsStacksStr, "Monster", out error))
            return TokenParser.LogTokenError(query, error, out replacement);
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
        var buffs = ctx!.TargetItem!.modData[ModDataKeys.MonsterBuffsItemKey].Split(' ');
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
    
    [TokenizableString]
    private static bool LocalizedMonsterTag(string[] query, out string replacement, Random random, Farmer player)
    {
        if (!ArgUtility.TryGet(query, 1, out var value, out var error))
            return TokenParser.LogTokenError(query, error, out replacement);
        var key = $"string.tag.{value}";
        replacement = Helper.Translation.Get(key);
        return true;
    }
}
