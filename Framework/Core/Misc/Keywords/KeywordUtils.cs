using CombatExtended.Framework.Data;
using CombatExtended.Framework.Data.Misc;
using CombatExtended.Framework.Util;

namespace CombatExtended.Framework.Core.Misc.Keywords;

[Registrable]
public static class KeywordUtils
{
    
    private static Dictionary<string, Keyword>? _keywords;
    public static Dictionary<string, Keyword> Keywords => _keywords ??= GetKeywords();
    
    public static void Register()
    {
        KeywordDataAsset.SubscribeOn(SubscribeTo.Ready, () => { _keywords = GetKeywords(); });
        KeywordDataAsset.SubscribeOn(SubscribeTo.Invalidated, () => { _keywords = null; });
    }

    public static List<Keyword> GetKeywordsById(List<string> keywordIds)
    {
        var keywords = new List<Keyword>();
        foreach (var id in keywordIds)
        {
            Utility.TryWithWarning<ArgumentException>(Log, () => keywords.Add(Keyword.Create(id)),
                $"Ignored unknown keyword ID: '{id}'.");
        }
        return keywords;
    }
    
    private static Dictionary<string, Keyword> GetKeywords()
    {
        var dict = new Dictionary<string, Keyword>();
        foreach (var (type, data) in KeywordDataAsset.Data)
        {
            dict[type] = Keyword.Create(type, data);
        }
        return dict;
    }
}
