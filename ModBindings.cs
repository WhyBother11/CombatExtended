global using static CombatExtended.ModBindings;
global using SUtility = StardewValley.Utility;
global using SObject = StardewValley.Object;
global using Color = Microsoft.Xna.Framework.Color;
global using Rectangle = Microsoft.Xna.Framework.Rectangle;
global using Vector2 = Microsoft.Xna.Framework.Vector2;
global using Point = Microsoft.Xna.Framework.Point;
global using Event = CombatExtended.Framework.Events.Events;
using CombatExtended.Framework.Managers;
using CombatExtended.Framework.Managers.EffectAreas;
using CombatExtended.Framework.Managers.MonsterBuffs;
using HarmonyLib;
using StardewModdingAPI;

namespace CombatExtended;

public static class ModBindings
{
    public static IModHelper Helper => ModEntry.Instance.Helper;
    
    public static IManifest Manifest => ModEntry.Instance.ModManifest;
    
    public static ModLog Log => ModEntry.Instance.Log;
    
    public static ModConfig Config => ModEntry.Instance.Config;
    
    public static Harmony Harmony => ModEntry.Instance.Harmony;
    
    public static IMonsterBuffManager MonsterBuffManager => ModEntry.Instance.MonsterBuffManager;
    
    public static MonsterStatusManager MonsterStatusManager
    {
        get
        {
            if (!Context.IsMainPlayer)
                throw new InvalidOperationException("MonsterStatusManager requested for non-host player.");
            return ModEntry.Instance.MonsterStatusManager;
        }
    }

    public static AbilityManager AbilityManager => AbilityManager.Instance;
    
    public static StackableBuffManager StackableBuffManager => StackableBuffManager.Instance;
    
    public static ActionPointManager ActionPointManager => ActionPointManager.Instance;
    
    public static MiscActionManager MiscActionManager => MiscActionManager.Instance;
    
    public static SequenceOrchestratorManager SequenceOrchestratorManager => SequenceOrchestratorManager.Instance;
    
    public static LinkEffectManager LinkEffectManager => LinkEffectManager.Instance;
    
    public static IEffectAreaManager EffectAreaManager => ModEntry.Instance.EffectAreaManager;
    
    public static string Id => ModEntry.Instance.ModManifest.UniqueID;
}
