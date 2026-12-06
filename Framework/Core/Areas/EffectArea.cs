using CombatExtended.Framework.Core.Areas.Ranges;
using CombatExtended.Framework.Core.Monsters.Statuses;
using CombatExtended.Framework.Data.Effects;
using CombatExtended.Framework.Data.Player;
using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.Monsters;
using Utility = CombatExtended.Framework.Util.Utility;

namespace CombatExtended.Framework.Core.Areas;

public class EffectArea
{
    public string Id { get; set; }
    
    public int DurationTicks { get; set; }
    
    public HashSet<Vector2> Range { get; set; }
    
    public int DoEffectEveryTick { get; set; }

    public int EffectTicksElapsed { get; set; }

    public List<MonsterStatus> MonsterStatuses { get; set; } = new ();
    
    public int TicksElapsed { get; set; }
    
    public GameLocation? Location { get; set; }
    
    public List<Monster> AffectedMonsters { get; set; } = new();
    
    public bool IsDurationEndHandled { get; set; }
    
    /// <summary>
    /// The character that spawned this area.
    /// </summary>
    public Character? CreatedBy { get; set; }

    public EffectArea(string id, EffectAreaData data, Vector2? specialTile = null)
    {
        Id = id;
        DurationTicks = data.Duration.ToTicks();
        if (RangeDataAsset.Data.TryGetValue(data.RangeId, out var rangeData)) 
            Range = RangeUtil.GetTilesFromRelative(RangeBuilder.BuildRange(data.RangeId, rangeData),
                Helper.Input.GetCursorPosition().Tile, Game1.player.Tile, specialTile);
        else
        {
            Log.Warn($"Unknown range ID: '{data.RangeId}' for effect area '{id}', defaulting to empty range.");
            Range = new HashSet<Vector2>();
        }
        DoEffectEveryTick = data.DoEffectEverySec.ToTicks();
        data.MonsterStatuses.ForEach(status =>
            Utility.TryWithWarning<ArgumentException>(Log, () => MonsterStatuses.Add(MonsterStatus.Create(status)))
        );
    }

    public void Start()
    {
        IsDurationEndHandled = false;
        StartTemporaryAnimatedSprites();
        OnStarted();
    }
    
    public virtual void OnStarted() {}

    public virtual void DoEffect(List<Farmer> affectedFarmers, List<Monster> affectedMonsters) {}

    public void End()
    {
        IsDurationEndHandled = true;
        OnEnd();
    }
    
    protected virtual void OnEnd() {}

    private void StartTemporaryAnimatedSprites()
    {
        
    }

    public static EffectArea Create(string id, Vector2? specialTile = null)
    {
        if (!EffectAreaDataAsset.Data.TryGetValue(id, out var data))
            throw new ArgumentException($"Unknown effect area ID: '{id}'.");
        return new EffectArea(id, data, specialTile);
    }
}
