using CombatExtended.Framework.Util;

namespace CombatExtended.Framework.Data.Misc;

public class KeywordData
{
    #nullable disable
    public string DisplayName;
    
    public string Description;
    #nullable enable
}

[DataAsset("Keywords")]
public class KeywordDataAsset : DataAsset<KeywordData>
{
    private KeywordDataAsset(string path) : base(path) { }
    
    public static void RegisterAsset(string path)
    {
        _instance = new KeywordDataAsset(path);
        DataAsset<KeywordData>.RegisterAsset();
    }
}
