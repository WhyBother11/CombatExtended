using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.TokenizableStrings;

namespace CombatExtended.Framework.TriggersActionsGSQ.Tokenizables;

[TriggerActionGSQToken_Holder]
public class TokenizableStrings
{

    [TokenizableString]
    private static bool Query(string[] query, out string replacement, Random random, Farmer player)
    {
        var num = float.Parse(query[1]);
        for (var i = 2; i < query.Length; i+=2)
        {
            var op = query[i];
            switch (op)
            {
                case "Add": num += float.Parse(query[i + 1]); break;
                case "Sub": num -= float.Parse(query[i + 1]); break;
                case "Mul": num *= float.Parse(query[i + 1]); break;
                case "Div": num /= float.Parse(query[i + 1]); break;
                case "Pow": num = MathF.Pow(num, float.Parse(query[i + 1])); break;
            }
        }

        replacement = num.ToString("0.###");
        return true;
    }

    [TokenizableString]
    private static bool QueryInt(string[] query, out string replacement, Random random, Farmer player)
    {
        var result = Query(query, out replacement, random, player);
        if (result) 
            replacement = ((int)float.Parse(replacement)).ToString();
        return result;
    }
    
    [TokenizableString]
    public static bool Int(string[] query, out string replacement, Random random, Farmer player)
    {
        if (!ArgUtility.TryGetFloat(query, 1, out var value, out var error))
            return TokenParser.LogTokenError(query, error, out replacement);
        replacement = ((int) value).ToString();
        return true;
    }

    [TokenizableString]
    public static bool Max(string[] query, out string replacement, Random random, Farmer player)
    {
        if (!ArgUtility.TryGetFloat(query, 1, out var num1, out var error) ||
            !ArgUtility.TryGetFloat(query, 2, out var num2, out error))
            return TokenParser.LogTokenError(query, error, out replacement);
        replacement = Math.Max(num1, num2).ToString("0.###");
        return true;
    }
        
    [TokenizableString]
    public static bool Min(string[] query, out string replacement, Random random, Farmer player)
    {
        if (!ArgUtility.TryGetFloat(query, 1, out var num1, out var error) ||
            !ArgUtility.TryGetFloat(query, 2, out var num2, out error))
            return TokenParser.LogTokenError(query, error, out replacement);
        replacement = Math.Max(num1, num2).ToString("0.###");
        return true;
    }
    
    [TokenizableString]
    public static bool Clamp(string[] query, out string replacement, Random random, Farmer player)
    {
        if (!ArgUtility.TryGetFloat(query, 1, out var value, out var error) ||
            !ArgUtility.TryGetFloat(query, 2, out var min, out error) ||
            !ArgUtility.TryGetFloat(query, 3, out var max, out error))
            return TokenParser.LogTokenError(query, error, out replacement);
        replacement = Math.Clamp(value, min, max).ToString("0.###");
        return true;
    }
}
