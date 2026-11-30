using CombatExtended.Framework.Util;
using Microsoft.Xna.Framework.Content;
using StardewValley;

namespace CombatExtended.Framework.Data.Player.Items;

public class RingExtensionData : WearableExtensionData
{
    [ContentSerializer(Optional = true)]
    public string? CopyFrom;
}

[DataAsset("RingExtensionData")]
public class RingExtensionDataAsset : DataAsset<RingExtensionData>
{

    private Dictionary<string, HashSet<string>> _invertedRingEffects = new ();
    public static Dictionary<string, HashSet<string>> InvertedRingEffects => ((RingExtensionDataAsset)_instance)._invertedRingEffects;
    
    private RingExtensionDataAsset(string path) : base(path) {}

    public static void RegisterAsset(string path)
    {
        _instance = new RingExtensionDataAsset(path);
        DataAsset<RingExtensionData>.RegisterAsset();
    }

    protected override void OnReady()
    {
        base.OnReady();
        var rings = new Dictionary<string, HashSet<string>>();
        foreach (var (id, data) in Data.Where(entry => entry.Value.CopyFrom is not null))
        {
            var copyFrom = data.CopyFrom!;
            foreach (var ring in ArgUtility.SplitBySpace(copyFrom))
            {
                if (!rings.TryAdd(ring, new HashSet<string> { id }))
                    rings[ring].Add(id);
            }
        }

        _invertedRingEffects = rings;
    }

    protected override void OnInvalidated()
    {
        base.OnInvalidated();
        _invertedRingEffects = new Dictionary<string, HashSet<string>>();
    }
}
