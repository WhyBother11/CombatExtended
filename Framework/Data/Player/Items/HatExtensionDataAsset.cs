using CombatExtended.Framework.Util;

namespace CombatExtended.Framework.Data.Player.Items;

public class HatExtensionData : WearableExtensionData {}

[DataAsset("HatExtensionData")]
public class HatExtensionDataAsset : DataAsset<HatExtensionData>
{
    private HatExtensionDataAsset(string path) : base(path) {}

    public static void RegisterAsset(string path)
    {
        _instance = new HatExtensionDataAsset(path);
        DataAsset<HatExtensionData>.RegisterAsset();
    }
}