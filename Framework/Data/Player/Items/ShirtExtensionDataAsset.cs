using CombatExtended.Framework.Util;

namespace CombatExtended.Framework.Data.Player.Items;

public class ShirtExtensionData : WearableExtensionData {}

[DataAsset("ShirtExtensionData")]
public class ShirtExtensionDataAsset : DataAsset<ShirtExtensionData>
{
    private ShirtExtensionDataAsset(string path) : base(path) {}

    public static void RegisterAsset(string path)
    {
        _instance = new ShirtExtensionDataAsset(path);
        DataAsset<ShirtExtensionData>.RegisterAsset();
    }
}
