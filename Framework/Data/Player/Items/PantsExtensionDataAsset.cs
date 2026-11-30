using CombatExtended.Framework.Util;

namespace CombatExtended.Framework.Data.Player.Items;

public class PantsExtensionData : WearableExtensionData {}

[DataAsset("PantsExtensionData")]
public class PantsExtensionDataAsset : DataAsset<PantsExtensionData>
{
    private PantsExtensionDataAsset(string path) : base(path) {}

    public static void RegisterAsset(string path)
    {
        _instance = new PantsExtensionDataAsset(path);
        DataAsset<PantsExtensionData>.RegisterAsset();
    }
}
