using CombatExtended.Framework.Util;

namespace CombatExtended.Framework.Data.Player.Items;

public class BootsExtensionData : WearableExtensionData {}

[DataAsset("BootsExtensionData")]
public class BootsExtensionDataAsset : DataAsset<BootsExtensionData>
{
    private BootsExtensionDataAsset(string path) : base(path) {}

    public static void RegisterAsset(string path)
    {
        _instance = new BootsExtensionDataAsset(path);
        DataAsset<BootsExtensionData>.RegisterAsset();
    }
}
