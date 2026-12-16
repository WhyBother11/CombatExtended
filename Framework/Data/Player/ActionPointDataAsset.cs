using CombatExtended.Framework.Util;
using Microsoft.Xna.Framework.Content;

namespace CombatExtended.Framework.Data.Player;

public class ActionPointData : KeywordDisplayableDataModel
{
    #nullable disable
    public int MaxAmount;

    [ContentSerializer(Optional = true)]
    public float ReplenishTime = -1f;

    [ContentSerializer(Optional = true)]
    public bool ReplenishInInventory = true;
    #nullable restore
}

[DataAsset("ActionPoints")]
public class ActionPointDataAsset : DataAsset<ActionPointData>
{
    private ActionPointDataAsset(string path) : base(path) {}
    
    public static void RegisterAsset(string path)
    {
        _instance = new ActionPointDataAsset(path);
        DataAsset<ActionPointData>.RegisterAsset();
    }
    
    public static bool Exists(string id) => Data.ContainsKey(id);
}
