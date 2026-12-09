using StardewModdingAPI.Events;

namespace CombatExtended.Framework.Data;

public class DataAsset<TD> : ISubscriptableDataAsset
{
    public event Action? EventsOnRequested;
    
    public event Action? EventsOnReady;

    public event Action? EventsOnInvalidated;
    
    public static Dictionary<string, TD> Data => _instance.InstanceData;
    
    protected Dictionary<string, TD>? InstanceDataBacking;
    protected Dictionary<string, TD> InstanceData => InstanceDataBacking ??= Helper.GameContent.Load<Dictionary<string, TD>>(_path);

    public static DataAsset<TD> _instance;

    private readonly string _path;
    
    protected DataAsset(string path) => _path = path;

    public static void SubscribeOn(SubscribeTo subscribeTo, Action subscribeHandler)
    {
        _instance.Subscribe(subscribeTo, subscribeHandler);
    }

    protected static void RegisterAsset()
    {
        Helper.Events.Content.AssetRequested += _instance.OnAssetRequested;
        Helper.Events.Content.AssetReady += _instance.OnAssetReady;
        Helper.Events.Content.AssetsInvalidated += _instance.OnAssetInvalidated;
    }

    public void Subscribe(SubscribeTo subscribeTo, Action subscribeHandler)
    {
        switch (subscribeTo)
        {
            case <= SubscribeTo.Requested: EventsOnRequested += subscribeHandler; break;
            case SubscribeTo.Ready: EventsOnReady += subscribeHandler; break;
            case >= SubscribeTo.Invalidated: EventsOnInvalidated += subscribeHandler; break;
        }
    }

    /// <summary>
    /// Load associated data asset. By default, empty dictionary is loaded.
    /// </summary>
    /// <param name="e"><see cref="AssetRequestedEventArgs"/>.</param>
    protected virtual void Load(AssetRequestedEventArgs e)
    {
        e.LoadFrom(() => new Dictionary<string, TD>(), AssetLoadPriority.Exclusive);
    }
    
    /// <summary>
    /// Raised when associated data asset is requested.
    /// </summary>
    protected virtual void OnRequested() {}
    
    /// <summary>
    /// Raised when associated data asset is ready.
    /// </summary>
    protected virtual void OnReady() {}
    
    /// <summary>
    /// Raised when associated data asset is invalidated.
    /// </summary>
    protected virtual void OnInvalidated() {}
    
    private void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
    {
        if (e.NameWithoutLocale.IsEquivalentTo(_path))
        {
            Load(e);
            OnRequested();
            EventsOnRequested?.Invoke();
        }
    }
    
    private void OnAssetReady(object? sender, AssetReadyEventArgs e)
    {
        if (e.NameWithoutLocale.IsEquivalentTo(_path))
        {
            InstanceDataBacking = Helper.GameContent.Load<Dictionary<string, TD>>(_path);
            OnReady();
            EventsOnReady?.Invoke();
        }
    }

    private void OnAssetInvalidated(object? sender, AssetsInvalidatedEventArgs e)
    {
        foreach (var assetName in e.NamesWithoutLocale)
        {
            if (assetName.IsEquivalentTo(_path))
            {
                Log.Trace($"Invalidated asset {assetName}");
                InstanceDataBacking = null;
                OnInvalidated();
                EventsOnInvalidated?.Invoke();
            }
        }
    }
}
