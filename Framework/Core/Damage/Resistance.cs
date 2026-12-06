using CombatExtended.Framework.Core.Monsters.Tags;
using CombatExtended.Framework.Data.Monsters;
using CombatExtended.Framework.Util;

namespace CombatExtended.Framework.Core.Damage;

/// <summary>
/// Enum for storing different values of damage resistances.
/// </summary>
public enum Resistance
{ 
    /// <summary>
    /// Immune to damage.
    /// </summary>
    Immune = 999,
    /// <summary>
    /// Takes 0.5x of normal damage.
    /// </summary>
    Resistant = 2,
    /// <summary>
    /// Takes 0.75x of normal damage.
    /// </summary>
    Enduring = 1,
    /// <summary>
    /// Takes normal damage.
    /// </summary>
    Normal = 0,
    /// <summary>
    /// Takes 1.5x of normal damage.
    /// </summary>
    Weak = -1,
    /// <summary>
    /// Takes 2x of normal damage.
    /// </summary>
    Vulnerable = -2
}

public static class ResistanceExtensions
{
    
    /// <summary>
    /// Get damage multiplier for given <see cref="Resistance"/>.
    /// </summary>
    /// <param name="resistance">The resistance whose mult to get.</param>
    /// <returns>The damage multiplier.</returns>
    public static double GetMult(this Resistance resistance)
    {
        return resistance switch
        {
            Resistance.Immune => 0.0,
            >= Resistance.Resistant => 0.5,
            Resistance.Enduring => 0.75,
            Resistance.Normal => 1.0,
            Resistance.Weak => 1.5,
            <= Resistance.Vulnerable => 2.0,
        };
    }

    /// <summary>
    /// Get resistance lower than given <paramref name="resistance"/>.
    /// </summary>
    /// <param name="resistance">The resistance relative to which to get resistance instance.</param>
    /// <returns>The resistance with lower value.</returns>
    public static Resistance Lower(this Resistance resistance)
    {
        return resistance switch
        {
            Resistance.Immune => Resistance.Immune,
            Resistance.Resistant => Resistance.Enduring,
            Resistance.Enduring => Resistance.Normal,
            Resistance.Normal => Resistance.Weak,
            Resistance.Weak or <= Resistance.Vulnerable => Resistance.Vulnerable,
            > Resistance.Resistant => Resistance.Resistant,
        };
    }

    /// <summary>
    /// Get resistance higher than given <paramref name="resistance"/>.
    /// </summary>
    /// <param name="resistance">The resistance relative to which to get resistance instance.</param>
    /// <returns>The resistance with higher value.</returns>
    public static Resistance Higher(this Resistance resistance)
    {
        return resistance switch
        {
            Resistance.Immune => Resistance.Immune,
            Resistance.Enduring or >= Resistance.Resistant => Resistance.Resistant,
            Resistance.Normal => Resistance.Enduring,
            Resistance.Weak => Resistance.Normal,
            Resistance.Vulnerable => Resistance.Weak,
            < Resistance.Vulnerable => Resistance.Vulnerable
        };
    }

    /// <summary>
    /// Get resistance by its <paramref name="code"/>.
    /// </summary>
    /// <param name="code">The code according to which to get resistance instance.</param>
    /// <returns>The resistance with <paramref name="code"/>.</returns>
    public static Resistance GetByCode(int code)
    {
        return code switch
        {
            999 => Resistance.Immune,
            <= -2 => Resistance.Vulnerable,
            -1 => Resistance.Weak,
            0 => Resistance.Normal,
            1 => Resistance.Enduring,
            >= 2 => Resistance.Resistant
        };
    }

    /// <summary>
    /// Get code of given <paramref name="resistance"/>.
    /// </summary>
    /// <param name="resistance">The resistance which code to get.</param>
    /// <returns>The code of <paramref name="resistance"/>.</returns>
    public static int GetCode(this Resistance resistance)
    {
        return resistance switch
        {
            Resistance.Immune => 999,
            <= Resistance.Vulnerable => -2,
            Resistance.Weak => -1,
            Resistance.Normal => 0,
            Resistance.Enduring => 1,
            >= Resistance.Resistant => 2,
        };
    }

    /// <summary>
    /// Get display name of given <paramref name="resistance"/>.
    /// </summary>
    /// <param name="resistance">The resistance whose display name to get.</param>
    /// <returns>The display name of <paramref name="resistance"/>.</returns>
    public static string GetDisplayName(this Resistance resistance) =>
        Helper.Translation.Get($"string.resistance.{resistance.ToString().ToLower()}");
    
    /// <summary>
    /// Get description of given <paramref name="resistance"/>.
    /// </summary>
    /// <param name="resistance">The resistance whose description to get.</param>
    /// <returns>The description of <paramref name="resistance"/>.</returns>
    public static string GetDescription(this Resistance resistance) => 
        Helper.Translation.Get($"string.resistance.{resistance.ToString().ToLower()}.description");

}

/// <summary>
/// Class combining resistances to different damage types applied to a certain entity.
/// </summary>
public class CombinedResistance
{
    
    /// <summary>
    /// The dictionary with keys being damage type IDs and values being resistance codes.
    /// </summary>
    public Dictionary<string, int> Resistances { get; }

    public CombinedResistance()
    {
        Resistances = new Dictionary<string, int>();
    }

    public CombinedResistance(Dictionary<string, Resistance> resistances)
    {
        Resistances = resistances.ToDictionary(entry => entry.Key, entry => entry.Value.GetCode());
    }
    
    /// <summary>
    /// Change all applied resistance to be lower than <see cref="Resistance.Immune"/>.
    /// </summary>
    public void NoImmunities()
    {
        var resistanceLowerThanImmune = Resistance.Immune.Lower();
        foreach (var (id, resistance) in Resistances)
        {
            if (resistance != 999) continue;
            Resistances[id] = resistanceLowerThanImmune.GetCode();
        }
    }

    public double GetMult(string damageTypeId)
    {
        if (Resistances.TryGetValue(damageTypeId, out var res))
            return ResistanceExtensions.GetByCode(res).GetMult();
        return 1.0;
    }

    public int Get(string damageTypeId) => Resistances.GetValueOrDefault(damageTypeId, 0);

    public void LowerResistance(string damageTypeId, int amount)
    {
        if (Get(damageTypeId) == 999) return;
        var newRes = Get(damageTypeId) - amount;
        if (newRes == 999) newRes = 998;
        Resistances[damageTypeId] = newRes;
    }

    public void IncreaseResistance(string damageTypeId, int amount)
    {
        if (Get(damageTypeId) == 999) return;
        var newRes = Get(damageTypeId) + amount;
        if (newRes == 999) newRes = 1000;
        Resistances[damageTypeId] = newRes;
    }
    
    /// <summary>
    /// Apply resistances defined by <param name="tag"></param>.
    /// </summary>
    /// <param name="tag">The tag whose resistances should be applied.</param>
    public void ApplyTag(Tag tag)
    {
        var otherCombinedResistance = tag.Resistance;
        foreach (var (damageTypeId, resistance) in otherCombinedResistance.Resistances)
        {
            Resistances[damageTypeId] = resistance;
        }
    }

    /// <summary>
    /// Apply tag resistance for each tag in <param name="tags"></param>.
    /// </summary>
    /// <param name="tags">The collection of tags, sorted by priority ascending, whose resistances should be applied.</param>
    public void ApplyTags(IEnumerable<Tag> tags)
    {
        foreach (var tag in tags)
        {
            ApplyTag(tag);
        }
    }
    
    /// <summary>
    /// Construct combined resistance based on given <param name="tagData"></param>.
    /// </summary>
    /// <param name="tagData">The tag data used to construct combined resistances.</param>
    /// <returns>Constructed <see cref="CombinedResistance"/>.</returns>
    public static CombinedResistance FromTag(TagData tagData)
    {
        var resistances = new Dictionary<string, Resistance>();
        tagData.Resistances?.ForEach(rData =>
        {
            Utility.TryWithWarning<ArgumentException>(Log, () =>
                {
                    var resistance = Enum.Parse<Resistance>(rData.Value);
                    resistances.Add(rData.Type, resistance);
                }, $"Cannot parse resistance value {rData.Value}");
        });
        return new CombinedResistance(resistances);
    }
}
