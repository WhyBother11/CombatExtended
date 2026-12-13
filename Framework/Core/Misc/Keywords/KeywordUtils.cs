using CombatExtended.Framework.Data;
using CombatExtended.Framework.Data.Misc;
using CombatExtended.Framework.Util;
using StardewModdingAPI.Events;
using StardewValley.TokenizableStrings;

namespace CombatExtended.Framework.Core.Misc.Keywords;

[Registrable]
public static class KeywordUtils
{
    
    private static Dictionary<string, Keyword>? _keywords;
    public static Dictionary<string, Keyword> Keywords => _keywords ??= GetKeywords();
    
    public static void Register()
    {
        Helper.Events.Content.LocaleChanged += OnLocaleChanged_UpdateKeywords;
        KeywordDataAsset.SubscribeOn(SubscribeTo.Ready, () => { _keywords = GetKeywords(); });
        KeywordDataAsset.SubscribeOn(SubscribeTo.Invalidated, () => { _keywords = null; });
    }

    public static List<Keyword> GetKeywordsById(List<string> keywordIds)
    {
        var keywords = new List<Keyword>();
        foreach (var id in keywordIds)
        {
            Utility.TryWithWarning<KeyNotFoundException>(Log, () => keywords.Add(Keywords[id]),
                $"Ignored unknown keyword ID: '{id}'.");
        }
        return keywords;
    }

    private static void OnLocaleChanged_UpdateKeywords(object? sender, LocaleChangedEventArgs e)
    {
        foreach (var (id, keyword) in Keywords)
        {
            var data = KeywordDataAsset.Data[id];
            keyword.DisplayName = TokenParser.ParseText(data.DisplayName);
            keyword.Description = TokenParser.ParseText(data.Description);
        }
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
