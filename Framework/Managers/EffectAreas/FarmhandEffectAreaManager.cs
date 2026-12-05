using CombatExtended.Framework.TriggersActionsGSQ.Util;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using Utility = CombatExtended.Framework.Util.Utility;

namespace CombatExtended.Framework.Managers.EffectAreas;

public class FarmhandEffectAreaManager : IEffectAreaManager
{
    public void Register()
    {
        Helper.Events.Multiplayer.ModMessageReceived += OnMessageReceived_CheckHostEffectAreaManagerMessages;
    }

    public void Unregister()
    {
        Helper.Events.Multiplayer.ModMessageReceived -= OnMessageReceived_CheckHostEffectAreaManagerMessages;
    }

    public void CreateArea(string areaId, GameLocation loc, Vector2? specialTile = null,
        string? creator = null, string? creatorId = null)
    {
        var request = new CreateAreaRequest(areaId, loc, creator, creatorId);
        Helper.Multiplayer.SendMessage(request, Messages.CreateAreaMessageType, modIDs: new []{ Id });
    }

    private static void OnMessageReceived_CheckHostEffectAreaManagerMessages(object? sender, ModMessageReceivedEventArgs e)
    {
        if (e.FromModID != Id || Context.IsOnHostComputer) return;
        if (e.Type == Messages.EffectAreaTriggerMessageType)
        {
            var message = e.ReadAs<EffectAreaTriggerMessage>();
            Log.Trace($"Received {e.Type} message for trigger '{message.Trigger}'");
            var location = Game1.getLocationFromName(message.LocationName);
            if (message.Trigger == Triggers.EffectAreaTriggered || message.Trigger == Triggers.EffectAreaEnded)
            {
                Utility.RaiseEffectAreaTrigger(message.Trigger, location);
                return;
            }
            // MonsterInEffectAreaOnCreated, MonsterInEffectAreaOnTriggered or MonsterInEffectAreaOnEnded
            foreach (var monsterId in message.AffectedMonsterIds)
            {
                if (Utility.TryFindMonster(monsterId, location.Name, out var monster))
                    Utility.RaiseEffectAreaTrigger(monsterId, location, monster);
            }
        }
    }
}
