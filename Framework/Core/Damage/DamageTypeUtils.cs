using CombatExtended.Framework.Core.Monsters;
using CombatExtended.Framework.Data;
using CombatExtended.Framework.Data.Damage;
using CombatExtended.Framework.Util;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Monsters;
using StardewValley.TokenizableStrings;
using Utility = CombatExtended.Framework.Util.Utility;

namespace CombatExtended.Framework.Core.Damage;

[Registrable]
public static class DamageTypeUtils
{
    public const string Physical = "Physical";
    public const string Ice = "Ice";
    public const string Fire = "Fire";
    public const string Lightning = "Lightning";
    public const string Radiant = "Radiant";
    public const string Poison = "Poison";

    private static Dictionary<string, DamageType>? _damageTypes;
    public static Dictionary<string, DamageType> DamageTypes => _damageTypes ??= GetDamageTypes();

    private const string DamageTypeTexturePath = "assets/damage_types.png";

    public static void Register()
    {
        Helper.Events.Content.AssetRequested += OnAssetRequested_LoadDamageTypesTexture;
        Helper.Events.Content.LocaleChanged += OnLocaleChanged_UpdateDamageTypes;
        DamageTypeDataAsset.SubscribeOn(SubscribeTo.Ready, () => { _damageTypes = GetDamageTypes(); });
        DamageTypeDataAsset.SubscribeOn(SubscribeTo.Invalidated, () => { _damageTypes = null; });
    }
    
    /// <summary>
    /// Damage <paramref name="monster"/> directly with given <paramref name="damageType"/> and display <paramref name="damage"/>.
    /// </summary>
    /// <param name="location">Location with <paramref name="monster"/> to be damaged.</param>
    /// <param name="monster">The monster to be damaged.</param>
    /// <param name="damage">The damage to <paramref name="monster"/>.</param>
    /// <param name="player">The current player.</param>
    /// <param name="damageType">The type of damage.</param>
    public static void DamageMonsterDirectly(
        this GameLocation location,
        Monster monster,
        int damage,
        Farmer player,
        DamageType damageType
    )
    {
        var actual = monster.TakeDamageWithDamageType(damage, damageType, player);
        DamageNumbersDebris.Display(location, monster, actual, damageType.Color);
    }
    
    public static int TakeDamageWithDamageType(
        this Monster monster,
        int damage,
        DamageType damageType,
        Farmer? who)
    {
        if (!monster.ShouldBeInteractedWith()) return -1;
        var actualDamage = GetDamageWithResistances(monster, damage, damageType.Type, who);
        monster.Health -= actualDamage;
        if (monster.Health <= 0)
        {
            monster.deathAnimation();
            Utility.RaiseMonsterDeathTrigger(monster, monster.currentLocation);
        }

        return actualDamage;
    }

    /// <summary>
    /// Modify <paramref name="damage"/> based on <paramref name="monster"/>'s damage resistances.
    /// </summary>
    /// <param name="monster">The monster to be damaged.</param>
    /// <param name="damage">The amount of damage.</param>
    /// <param name="damageTypeId">The type of damage to the <paramref name="monster"/>.</param>
    /// <param name="who">The damager player.</param>
    /// <returns>The modified amount of damage with damage resistances applied.</returns>
    public static int GetDamageWithResistances(
        Monster monster,
        int damage,
        string damageTypeId,
        Farmer? who)
    {
        var resistance = monster.GetResistances();
        var mult = resistance.GetMult(damageTypeId);
        if (mult.Equals(0.0)) return 0;
        return (int) Math.Max(1, damage * mult);
    }

    /// <summary>
    /// Load texture of default damage types.
    /// </summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">See <see cref="AssetRequestedEventArgs"/>.</param>
    private static void OnAssetRequested_LoadDamageTypesTexture(object? sender, AssetRequestedEventArgs e)
    {
        if (e.NameWithoutLocale.IsEquivalentTo($"Mods/{Id}/DamageTypeTexture"))
        {
            e.LoadFromModFile<Texture2D>(DamageTypeTexturePath, AssetLoadPriority.Exclusive);
        }
    }

    private static void OnLocaleChanged_UpdateDamageTypes(object? sender, LocaleChangedEventArgs e)
    {
        foreach (var (id, damageType) in DamageTypes)
        {
            var data = DamageTypeDataAsset.Data[id];
            damageType.DisplayName = TokenParser.ParseText(data.DisplayName);
            damageType.Description = TokenParser.ParseText(data.Description);
        }
    }

    private static Dictionary<string, DamageType> GetDamageTypes()
    {
        var dict = new Dictionary<string, DamageType>();
        foreach (var (type, data) in DamageTypeDataAsset.Data)
        {
            dict[type] = DamageType.Create(type, data);
        }
        return dict;
    }
}
