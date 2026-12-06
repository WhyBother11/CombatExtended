using CombatExtended.Framework.Data.Monsters;

namespace CombatExtended.Framework.Core.Monsters.Buffs;

#pragma warning disable CS8618
/// <summary>
/// The class encapsulating monster attributes altered by monster buff.
/// </summary>
public class MonsterBuffAttributes : MonsterAttributes
{

    public static MonsterBuffAttributes CreateEmpty()
    {
        return new MonsterBuffAttributes();
    }

    public static MonsterBuffAttributes Create(MonsterBuffAttributesData data)
    {
        var attrs = new MonsterBuffAttributes();
        if (data.Attack is not null) attrs.Attack = data.Attack.Value;
        if (data.Resilience is not null) attrs.Resilience = data.Resilience.Value;
        if (data.Health is not null) attrs.Health = data.Health.Value;
        if (data.MaxHealth is not null) attrs.MaxHealth = data.MaxHealth.Value;
        if (data.MissChance is not null) attrs.MissChance = data.MissChance.Value;
        if (data.ArmorClass is not null) attrs.ArmourClass = data.ArmorClass.Value;
        if (data.Weight is not null) attrs.Weight = data.Weight.Value;
        if (data.HitMissRate is not null) attrs.HitMissRate = data.HitMissRate.Value;
        if (data.StunTime is not null) attrs.StunTime = data.StunTime.Value;
        if (data.Speed is not null) attrs.Speed = data.Speed.Value;
        if (data.DamageData is not null) attrs.Damages = data.DamageData.Select(GetDamageData).ToList();
        if (data.ResistanceData is not null) attrs.Resistances = data.ResistanceData.Select(GetResistanceData).ToList();
        return attrs;
    }
}
