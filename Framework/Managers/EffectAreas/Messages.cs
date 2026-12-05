using CombatExtended.Framework.Util;
using StardewValley;

namespace CombatExtended.Framework.Managers.EffectAreas;

public static class Messages
{
    public static readonly string CreateAreaMessageType = "CreateArea".PrependId();

    public static readonly string EffectAreaTriggerMessageType = "EffectAreaTrigger".PrependId();
}

public class CreateAreaRequest
{
    
    public string AreaId { get; set; }
    
    public string LocationName { get; set; }
    
    public string? Creator { get; set; }
    
    public string? CreatorId { get; set; }

    public CreateAreaRequest(string areaId, GameLocation loc, string? creator = null, string? creatorId = null)
    {
        AreaId = areaId;
        LocationName = loc.Name;
        Creator = creator;
        CreatorId = creatorId;
    }
}

public class EffectAreaTriggerMessage
{
    public string Trigger { get; set; }
    
    public List<string> AffectedMonsterIds { get; set; }
    
    public string LocationName { get; set; }

    public EffectAreaTriggerMessage(string trigger, List<string> affectedMonsterIds, string locationName)
    {
        Trigger = trigger;
        AffectedMonsterIds = affectedMonsterIds;
        LocationName = locationName;
    }
}
