using System.Reflection;
using CombatExtended.Framework.Core.Projectiles;
using CombatExtended.Framework.Managers;
using CombatExtended.Framework.Managers.EffectAreas;
using CombatExtended.Framework.Managers.MonsterBuffs;
using CombatExtended.Framework.TriggersActionsGSQ.Sequence;
using CombatExtended.Framework.TriggersActionsGSQ.Tokenizables;
using CombatExtended.Framework.TriggersActionsGSQ.Util;
using CombatExtended.Framework.UI.Interface;
using CombatExtended.Framework.Util;
using CombatExtended.Integrations.GMCM;
using HarmonyLib;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Delegates;
using StardewValley.Monsters;
using StardewValley.TokenizableStrings;
using StardewValley.Triggers;
using AbilityManager = CombatExtended.Framework.Managers.AbilityManager;
using ActionPointManager = CombatExtended.Framework.Managers.ActionPointManager;
using SequenceOrchestratorManager = CombatExtended.Framework.Managers.SequenceOrchestratorManager;
using StackableBuffManager = CombatExtended.Framework.Managers.StackableBuffManager;
using LinkEffectManager = CombatExtended.Framework.Managers.LinkEffectManager;
using MiscActionManager = CombatExtended.Framework.Managers.MiscActionManager;

namespace CombatExtended;

public class ModEntry : Mod
{
    #nullable disable
    public static ModEntry Instance { get; private set; }
    
    public ModConfig Config { get; private set; }
    
    public ModLog Log { get; private set; }
    
    public Harmony Harmony { get; private set; }
    
    public IMonsterBuffManager MonsterBuffManager { get; private set; }
    
    public MonsterStatusManager MonsterStatusManager { get; private set; }
    
    public IEffectAreaManager EffectAreaManager { get; private set; }
    #nullable restore

    private static readonly Dictionary<string, List<string>> ContextAwareTriggerActionArgumentsOrders = new ();
    private static readonly Dictionary<string, List<string>> ContextAwareTokenizableStringArgumentsOrders = new ();

    public override void Entry(IModHelper helper)
    {
        Instance = this;
        Config = helper.ReadConfig<ModConfig>();
        Log = new ModLog(Monitor);
        Harmony harmony = new(ModManifest.UniqueID);
        Harmony = harmony;
        harmony.PatchAll();
        
        var annotatedMethods = Assembly.GetExecutingAssembly().GetTypes()
            .Where(t => t.IsDefined(typeof(TriggerActionGSQToken_Holder)))
            .SelectMany(t => t.GetMethods(BindingFlags.NonPublic | BindingFlags.Static)).ToList();
        RegisterMethods(annotatedMethods);

        var dataAssetClasses = Assembly.GetExecutingAssembly().GetTypes()
            .Where(t => t.IsDefined(typeof(DataAsset)));
        RegisterDataAssets(dataAssetClasses);
        
        var registrableClasses = Assembly.GetExecutingAssembly().GetTypes()
            .Where(t => t.IsDefined(typeof(Registrable)));
        Register(registrableClasses);
        
        AbilityHotbar.Register();
        ActionPointIcons.Register();
        
        SequenceOrchestratorManager.Register();
        
        helper.Events.GameLoop.DayStarted += OnDayStarted_RegisterManagers;
        helper.Events.GameLoop.DayEnding += (_, _) => { UnregisterManagers(); };
        helper.Events.GameLoop.ReturnedToTitle += (_, _) => { UnregisterManagers(); };
        helper.Events.GameLoop.GameLaunched += OnGameLaunched_AddGmcmIntegration;
    }

    private static void Register(IEnumerable<Type> types)
    {
        foreach (var type in types)
        {
            var registerMethod = type.GetMethods(BindingFlags.Public | BindingFlags.Static)
                .First(m => m.Name == "Register");
            registerMethod.Invoke(null, Array.Empty<object>());
        }
    }
    
    private static void RegisterDataAssets(IEnumerable<Type> types)
    {
        foreach (var type in types)
        {
            var registerMethod = type.GetMethods(BindingFlags.Public | BindingFlags.Static)
                .First(m => m.Name == "RegisterAsset");
            registerMethod.Invoke(null, new object[]
            {
                type.GetCustomAttribute<DataAsset>()!.Name.Prepend($"Mods/{Id}/")
            });
        }
    }

    private static void RegisterMethods(IEnumerable<MethodInfo> methods)
    {
        foreach (var method in methods)
        {
            switch (method)
            {
                case var _ when method.IsDefined(typeof(GSQ)): RegisterGameStateQuery(method); break;
                case var _ when method.IsDefined(typeof(Trigger)): RegisterTrigger(method); break;
                case var _ when method.IsDefined(typeof(TriggerAction)): RegisterTriggerAction(method); break;
                case var _ when method.IsDefined(typeof(TokenizableString)): RegisterTokenizableString(method); break;
            }
        }
    }

    private static void RegisterGameStateQuery(MethodInfo method)
    { 
        GameStateQuery.Register(method.Name.PrependId(), method.CreateDelegate<GameStateQueryDelegate>());
        GameStateQuery.RegisterAlias(method.Name.Prepend("WB11.CE_"), method.Name.PrependId());
    }

    private static void RegisterTrigger(MethodInfo method)
    {
        TriggerActionManager.RegisterTrigger(method.Name.PrependId());
    }

    private static void RegisterTriggerAction(MethodInfo method)
    {
        var actionName = method.Name.PrependId();
        if (!method.IsDefined(typeof(SequenceAware)) && !method.IsDefined(typeof(MonsterContextAware))) 
            TriggerActionManager.RegisterAction(actionName, method.CreateDelegate<TriggerActionDelegate>());
        else
        {
            if (method.IsDefined(typeof(SequenceAware))) 
                SequenceOrchestratorManager.SequenceAwareTriggerActions.Add(actionName);
            if (!ContextAwareTriggerActionArgumentsOrders.TryGetValue(actionName, out var args))
            {
                args = new List<string>();
                foreach (var parameterInfo in method.GetParameters())
                {
                    if (parameterInfo.ParameterType == typeof(string[]))
                        args.Add("args");
                    if (parameterInfo.ParameterType == typeof(TriggerActionContext))
                        args.Add("ctx");
                    if (parameterInfo.ParameterType == typeof(string).MakeByRefType())
                        args.Add("error");
                    if (parameterInfo.ParameterType == typeof(SequenceOrchestrator))
                        args.Add("sequenceOrchestrator");
                    if (parameterInfo.ParameterType == typeof(Monster))
                        args.Add("monster");
                    if (parameterInfo.ParameterType == typeof(CustomProjectile))
                        args.Add("projectile");
                }
                ContextAwareTriggerActionArgumentsOrders[actionName] = args;
            }
            TriggerActionManager.RegisterAction(method.Name.PrependId(), ContextAwareDelegate);
        }
        return;
        bool ContextAwareDelegate(string[] args, TriggerActionContext ctx, out string? error)
        {
            List<object?> arguments = new();
            var errorIdx = 0;
            ContextAwareTriggerActionArgumentsOrders[args[0]].ForEach(argName =>
            {
                switch (argName)
                {
                    case "args": arguments.Add(args); break;
                    case "ctx": arguments.Add(ctx); break;
                    case "error":
                        errorIdx = arguments.Count;
                        arguments.Add(null);
                        break;
                    case "sequenceOrchestrator": 
                        var orchestratorId = (int?) ctx.CustomFields?.GetValueOrDefault("orchestratorId".PrependId());
                        var orchestrator = orchestratorId is not null
                            ? ModBindings.SequenceOrchestratorManager.SequenceOrchestrators[orchestratorId.Value]
                            : null;
                        arguments.Add(orchestrator);
                        break;
                    case "monster":
                        var monster = ctx.TriggerArgs?.FirstOrDefault(obj => obj is Monster);
                        arguments.Add(monster);
                        break;
                    case "projectile":
                        var projectile = ctx.TriggerArgs?.FirstOrDefault(obj => obj is CustomProjectile);
                        arguments.Add(projectile);
                        break;
                }
            });
            var argArray = arguments.ToArray();
            var res = (bool)method.Invoke(null, argArray)!;
            error = (string?)argArray[errorIdx];
            return res;
        }
    }

    private static void RegisterTokenizableString(MethodInfo method)
    {
        if (!method.IsDefined(typeof(MonsterContextAware)) && !method.IsDefined(typeof(DamageContextAware)) &&
            !method.IsDefined(typeof(ProjectileContextAware)))
        {
            TokenParser.RegisterParser(method.Name.PrependId(), method.CreateDelegate<TokenParserDelegate>());
            TokenParser.RegisterParser(method.Name.Prepend("WB11.CE_"), method.CreateDelegate<TokenParserDelegate>());
        }
        else
        {
            if (!ContextAwareTokenizableStringArgumentsOrders.TryGetValue(method.Name.PrependId(), out var args))
            {
                args = new List<string>();
                foreach (var parameterInfo in method.GetParameters())
                {
                    if (parameterInfo.ParameterType == typeof(string[]))
                        args.Add("query");
                    if (parameterInfo.ParameterType == typeof(string).MakeByRefType())
                        args.Add("replacement");
                    if (parameterInfo.ParameterType == typeof(Random))
                        args.Add("random");
                    if (parameterInfo.ParameterType == typeof(Farmer))
                        args.Add("player");
                    if (parameterInfo.ParameterType == typeof(Monster))
                        args.Add("monster");
                    if (parameterInfo.ParameterType == typeof(DamageWrapper)) 
                        args.Add("damage");
                    if (parameterInfo.ParameterType == typeof(CustomProjectile))
                        args.Add("projectile");
                }
                ContextAwareTokenizableStringArgumentsOrders[method.Name.PrependId()] = args;
                ContextAwareTokenizableStringArgumentsOrders[method.Name.Prepend("WB11.CE_")] = args;
            }
            TokenParser.RegisterParser(method.Name.PrependId(), ContextAwareDelegate);
            TokenParser.RegisterParser(method.Name.Prepend("WB11.CE_"), ContextAwareDelegate);
        }
        return;
        
        bool ContextAwareDelegate(string[] query, out string? replacement, Random random, Farmer player)
        {
            List<object?> arguments = new();
            var replacementIdx = 0;
            var tokenContext = TokenContext.Value;
            ContextAwareTokenizableStringArgumentsOrders[query[0]].ForEach(argName =>
            {
                switch (argName)
                {
                    case "query": arguments.Add(query); break;
                    case "replacement":
                        replacementIdx = arguments.Count;
                        arguments.Add(null); 
                        break;
                    case "random": arguments.Add(random); break;
                    case "player": arguments.Add(player); break;
                    case "monster":
                        var monster = tokenContext?.TriggerArgs?.FirstOrDefault(obj => obj is Monster);
                        arguments.Add(monster);
                        break;
                    case "damage":
                        var damageWrapper = tokenContext?.TriggerArgs?.FirstOrDefault(obj => obj is DamageWrapper);
                        arguments.Add(damageWrapper);
                        break;
                    case "projectile":
                        var projectile = tokenContext?.TriggerArgs?.FirstOrDefault(obj => obj is CustomProjectile);
                        arguments.Add(projectile);
                        break;
                }
            });
            var argArray = arguments.ToArray();
            var res = (bool)method.Invoke(null, argArray)!;
            replacement = (string?)argArray[replacementIdx];
            return res;
        }
    }
    
    private void OnDayStarted_RegisterManagers(object? sender, DayStartedEventArgs e)
    {
        if (Context.IsMainPlayer)
        {
            MonsterBuffManager = new HostMonsterBuffManager();
            MonsterBuffManager.Register();
        } 
        else if (!Context.IsOnHostComputer)
        {
            MonsterBuffManager = new FarmhandMonsterBuffManager();
            MonsterBuffManager.Register();
        }
        if (Context.IsMainPlayer)
        {
            EffectAreaManager = new HostEffectAreaManager();
            EffectAreaManager.Register();
        } 
        else if (!Context.IsOnHostComputer)
        {
            EffectAreaManager = new FarmhandEffectAreaManager();
            EffectAreaManager.Register();
        }

        if (Context.IsMainPlayer)
        {
            MonsterStatusManager = new MonsterStatusManager();
            MonsterStatusManager.Register();
        }
        
        MiscActionManager.Register();
        AbilityManager.Register();
        StackableBuffManager.Register();
        ActionPointManager.Register();
        LinkEffectManager.Register();
    }

    private void UnregisterManagers()
    {
        MonsterBuffManager.Unregister();
        EffectAreaManager.Unregister();
        if (Context.IsMainPlayer)
            MonsterStatusManager.Unregister();
        
        MiscActionManager.Unregister();
        AbilityManager.Unregister();
        StackableBuffManager.Unregister();
        ActionPointManager.Unregister();
        LinkEffectManager.Unregister();
    }
    
    private void OnGameLaunched_AddGmcmIntegration(object? sender, GameLaunchedEventArgs e)
    {
        var configMenu = Helper.ModRegistry.GetApi<IGenericModConfigMenu>("spacechase0.GenericModConfigMenu");
        if (configMenu is null)
            return;

        configMenu.Register(
            mod: ModManifest,
            reset: () => Config = new ModConfig(),
            save: () => Helper.WriteConfig(Config)
        );

        this.AddGmcmOptions(
            configMenu: configMenu
        );
    }
}
