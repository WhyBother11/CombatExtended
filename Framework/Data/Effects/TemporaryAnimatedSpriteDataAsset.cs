using CombatExtended.Framework.Util;
using Microsoft.Xna.Framework.Content;

namespace CombatExtended.Framework.Data.Effects;

#pragma warning disable CS8618
public class TemporaryAnimatedSpriteData
{
    public string Texture;
    
    public Rectangle SourceRect;

    [ContentSerializer(Optional = true)]
    public bool Attached;

    [ContentSerializer(Optional = true)]
    public TokenizedVector PlacementForCharacter = new () { X = "0", Y = "0" };
    
    [ContentSerializer(Optional = true)] 
    public Vector2 Delta = Vector2.Zero;

    [ContentSerializer(Optional = true)] 
    public Dictionary<string, Vector2>? DeltaByCharacter;

    [ContentSerializer(Optional = true)]
    public TokenizedVector Movement = new() { X = "0", Y = "0" };
    
    [ContentSerializer(Optional = true)]
    public Dictionary<string, Vector2>? MovementByCharacter;
    
    [ContentSerializer(Optional = true)]
    public bool RandomSpawn = false;

    [ContentSerializer(Optional = true)]
    public TokenizedRectangle RandomBounds = new () { Width = "0", Height = "0" };
    
    [ContentSerializer(Optional = true)]
    public Dictionary<string, Rectangle>? RandomBoundsByCharacter;
    
    [ContentSerializer(Optional = true)]
    public float Interval = 100f;
    
    [ContentSerializer(Optional = true)]
    public int Frames = 1;
    
    [ContentSerializer(Optional = true)]
    public int Loops = 1;
    
    [ContentSerializer(Optional = true)]
    public string? Color;
    
    [ContentSerializer(Optional = true)]
    public bool Flicker;
    
    [ContentSerializer(Optional = true)]
    public bool Flip;
    
    [ContentSerializer(Optional = true)]
    public float AlphaFade;
    
    [ContentSerializer(Optional = true)]
    public float Scale = 1f;
    
    [ContentSerializer(Optional = true)]
    public float ScaleChange;
    
    [ContentSerializer(Optional = true)]
    public float Rotation;
    
    [ContentSerializer(Optional = true)]
    public float RotationChange;
    
    public class TokenizedVector
    {
        public string X;
        
        public string Y;
    }
    
    public class TokenizedRectangle
    {
        public string Width;
        
        public string Height;
    }
}
#pragma warning restore CS8618

[DataAsset("TemporaryAnimatedSprites")]
public class TemporaryAnimatedSpriteDataAsset : DataAsset<TemporaryAnimatedSpriteData>
{
    private TemporaryAnimatedSpriteDataAsset(string path) : base(path) {}
    
    public static void RegisterAsset(string path)
    {
        _instance = new TemporaryAnimatedSpriteDataAsset(path);
        DataAsset<TemporaryAnimatedSpriteData>.RegisterAsset();
    }
}
