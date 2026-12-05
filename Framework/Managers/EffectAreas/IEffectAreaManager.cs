using StardewValley;

namespace CombatExtended.Framework.Managers.EffectAreas;

public interface IEffectAreaManager
{

    public void Register();
    
    public void Unregister();
    
    public void CreateArea(string areaId, GameLocation loc, Vector2? specialTile = null,
        string? creator = null, string? creatorId = null);
}
