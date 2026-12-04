using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using StardewValley;

namespace CombatExtended.Framework.TriggersActionsGSQ.ContextTokens;

public class ContextTokenContext
{
    public readonly Farmer Player;

    public readonly Item? TargetItem;

    public readonly Item? InputItem;

    public readonly object[]? TriggerArgs;
    
    public readonly Dictionary<string, object?>? CustomFields;
    
    public ContextTokenContext(Farmer player, Item? targetItem = null, Item? inputItem = null,
        object[]? triggerArgs = null, Dictionary<string, object?>? customFields = null)
    {
        Player = player;
        CustomFields = customFields;
        TargetItem = targetItem;
        InputItem = inputItem;
        TriggerArgs = triggerArgs;
    }
}

// just a shameless copy (mostly) of TokenParser
public class ContextTokenParser
{
    public static class DefaultTokens
    {
        public static bool Query(string[] query, out string? replacement, ContextTokenContext ctx)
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

            replacement = ((int)num).ToString();
            return true;
        }
        
        public static bool Int(string[] query, out string? replacement, ContextTokenContext ctx)
        {
            if (!ArgUtility.TryGetFloat(query, 1, out var value, out var error))
                return LogContextTokenError(query, error, out replacement);
            replacement = ((int) value).ToString();
            return true;
        }

        public static bool Max(string[] query, out string? replacement, ContextTokenContext ctx)
        {
            if (!ArgUtility.TryGetFloat(query, 1, out var num1, out var error) ||
                !ArgUtility.TryGetFloat(query, 2, out var num2, out error))
                return LogContextTokenError(query, error, out replacement);
            replacement = ((int) Math.Max(num1, num2)).ToString();
            return true;
        }
        
        public static bool Min(string[] query, out string? replacement, ContextTokenContext ctx)
        {
            if (!ArgUtility.TryGetFloat(query, 1, out var num1, out var error) ||
                !ArgUtility.TryGetFloat(query, 1, out var num2, out error))
                return LogContextTokenError(query, error, out replacement);
            replacement = ((int) Math.Max(num1, num2)).ToString();
            return true;
        }
    }
    
    private static readonly Dictionary<string, ContextTokenParserDelegate> Parsers;
    
    private const char EscapedSpace = '\u00a0';

    private const char EscapedEmpty = '\u200b';

    private static readonly string EscapedEmptyStr;

    internal const char StartTokenChar = '<';

    internal const char EndTokenChar = '>';

    static ContextTokenParser()
    {
        Parsers = new Dictionary<string, ContextTokenParserDelegate>(StringComparer.OrdinalIgnoreCase);
        EscapedEmptyStr = EscapedEmpty.ToString();
        var methods = typeof(DefaultTokens).GetMethods(BindingFlags.Static | BindingFlags.Public);
        foreach (var methodInfo in methods)
        {
            var value = (ContextTokenParserDelegate)Delegate.CreateDelegate(typeof(ContextTokenParserDelegate), methodInfo);
            Parsers[methodInfo.Name] = value;
        }
    }
    
    public static void RegisterParser(string tokenKey, ContextTokenParserDelegate parserDelegate)
    {
        if (string.IsNullOrWhiteSpace(tokenKey))
        {
            throw new ArgumentException("The context token key can't be empty.", nameof(tokenKey));
        }
        if (parserDelegate is null)
        {
            throw new ArgumentException("The parser callback for context token key '" + tokenKey + "' can't be null.", nameof(parserDelegate));
        }
        tokenKey = tokenKey.Trim();
        if (!Parsers.TryAdd(tokenKey, parserDelegate))
        {
            throw new ArgumentException("Can't add context token parser for key '" + tokenKey + "' because one is already registered for it.");
        }
    }
    
    public static string EscapeSpaces(string text)
    {
        if (text.Length <= 0)
        {
            return EscapedEmptyStr;
        }
        return text.Replace(' ', EscapedSpace);
    }

    public static bool LogContextTokenError(string[] query, string error, out string? replacement)
    {
        Log.Error($"Failed parsing <{string.Join(" ", query)}>: {error}.");
        replacement = null;
        return false;
    }

    public static string Resolve(string text, ContextTokenContext? context = null)
    {
        context ??= new ContextTokenContext(Game1.player);
        var startIndex = text.IndexOf(StartTokenChar);
        if (startIndex == -1)
        {
            return text;
        }
        for (var i = startIndex; i < text.Length; i++)
        {
            if (text[i] == StartTokenChar)
            {
                i = ParseTagStartingAt(ref text, i, context);
            }
        }
        return UnescapeText(text.Replace("\\n", "\n"));
    }
    
    private static int ParseTagStartingAt(ref string text, int startIndex, ContextTokenContext ctx)
    {
        for (var i = startIndex + 1; i < text.Length; i++)
        {
            switch (text[i])
            {
                case StartTokenChar:
                    i = ParseTagStartingAt(ref text, i, ctx);
                    break;
                case EndTokenChar:
                {
                    if (ParseTag(text.Substring(startIndex + 1, i - startIndex - 1), out var replacement, ctx))
                    {
                        text = text.Remove(startIndex, i - startIndex + 1);
                        text = text.Insert(startIndex, replacement);
                        return startIndex + replacement.Length - 1;
                    }
                    return i;
                }
            }
        }
        return text.Length - 1;
    }
    
    private static bool ParseTag(string tag, [NotNullWhen(true)] out string? replacement, ContextTokenContext ctx)
    {
        string[] array = ArgUtility.SplitBySpace(tag);
        for (var i = 0; i < array.Length; i++)
        {
            array[i] = UnescapeText(array[i]);
        }

        if (Parsers.TryGetValue(array[0], out var value) && value(array, out replacement, ctx))
        {
            return true;
        }
        replacement = null;
        return false;
    }
    
    private static string UnescapeText(string text)
    {
        return text.Replace(EscapedSpace, ' ').Replace(EscapedEmptyStr, "");
    }
}

public delegate bool ContextTokenParserDelegate(string[] query, [NotNullWhen(true)] out string? replacement, 
    ContextTokenContext contextTokenContext);
