using CombatExtended.Framework.Util;
using Microsoft.Xna.Framework.Content;

namespace CombatExtended.Framework.Data.Damage;

#pragma warning disable CS8618
public class ProjectileData
{
    
    [ContentSerializer(Optional = true)]
    public int MinDamage = 0;
    
    [ContentSerializer(Optional = true)]
    public int MaxDamage = 0;

    [ContentSerializer(Optional = true)] 
    public string DamageType = Core.Damage.DamageTypeUtils.Physical;
    
    [ContentSerializer(Optional = true)]
    public int Bounces = 0;

    [ContentSerializer(Optional = true)] 
    public int Pierces = 1;
    
    [ContentSerializer(Optional = true)]
    public int MaxDistance = 4;
    
    [ContentSerializer(Optional = true)]
    public float Velocity = 10;
    
    [ContentSerializer(Optional = true)]
    public float RotationVelocity = 32f;
    
    [ContentSerializer(Optional = true)]
    public int TailLength = 1;

    [ContentSerializer(Optional = true)] 
    public string? ItemId;
    
    [ContentSerializer(Optional = true)] 
    public string? Texture;

    [ContentSerializer(Optional = true)] 
    public int? SpriteIndex;

    [ContentSerializer(Optional = true)] 
    public string? Animation;

    [ContentSerializer(Optional = true)] 
    public string? LinkEffect;

    [ContentSerializer(Optional = true)] 
    public bool DestroyOnWarp = false;

    [ContentSerializer(Optional = true)]
    public float DoTriggerEverySec = 0;
}

[DataAsset("Projectiles")]
public class ProjectileDataAsset : DataAsset<ProjectileData>
{
    private ProjectileDataAsset(string path) : base(path) {}
    
    public static void RegisterAsset(string path)
    {
        _instance = new ProjectileDataAsset(path);
        DataAsset<ProjectileData>.RegisterAsset();
    }
    
    public static bool Exists(string projectileId)
    {
        return Data.ContainsKey(projectileId);
    }
}
