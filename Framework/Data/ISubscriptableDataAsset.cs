namespace CombatExtended.Framework.Data;

public enum SubscribeTo
{
    Requested,
    Ready,
    Invalidated
}

public interface ISubscriptableDataAsset
{
    public event Action EventsOnRequested;
    
    public event Action EventsOnReady;

    public event Action EventsOnInvalidated;

    public void Subscribe(SubscribeTo subscribeTo, Action subscribeHandler);
}
