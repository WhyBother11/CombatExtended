using CombatExtended.Framework.Util;
using Microsoft.Xna.Framework.Content;

namespace CombatExtended.Framework.Data.Player;

public class RangeTileData
{
    #nullable disable
    public string Id;
    
    public string Type;

    public string RelativeTo;
    #nullable restore

    [ContentSerializer(Optional = true)] 
    public List<Rectangle>? Rectangles;

    [ContentSerializer(Optional = true)] 
    public List<Circle>? Circles;

    [ContentSerializer(Optional = true)]
    public List<Line>? Lines;

    [ContentSerializer(Optional = true)] 
    public List<CursorLine>? CursorLines;
    
    public class Line
    {
        #nullable disable
        public string Id;
        
        [ContentSerializer(Optional = true)] 
        public Coordinate Delta = new ();
        #nullable restore
        
        public int Angle;
        
        [ContentSerializer(Optional = true)]
        public int MaxLength = 30;
        
        [ContentSerializer(Optional = true)] 
        public int Width = 1;
    }
    
    public class Circle
    {
        #nullable disable
        public string Id;
        
        public int Radius;
        
        [ContentSerializer(Optional = true)] 
        public Coordinate Delta = new ();
        #nullable restore
    }
    
    public class Rectangle
    {
        #nullable disable
        public string Id;
        
        public Coordinate From;

        public Coordinate To;
        
        [ContentSerializer(Optional = true)] 
        public Coordinate Delta = new ();
        #nullable restore
    }
    
    public class Coordinate
    {
        public int X = 0;

        public int Y = 0;
    }
    
    public class CursorLine
    {
        #nullable disable
        public string Id;
        
        [ContentSerializer(Optional = true)] 
        public Coordinate Delta = new ();
        #nullable restore
        
        [ContentSerializer(Optional = true)]
        public int MaxLength = 30;

        [ContentSerializer(Optional = true)] 
        public int Width = 1;
    }
}

public class RangeAnimationTileData
{
    #nullable disable
    public string Id;

    public string RelativeTo;
    #nullable restore
    
    [ContentSerializer(Optional = true)]
    public RangeTileData.Coordinate Delta = new ();
}

public class RangeData
{
    #nullable disable
    public List<RangeTileData> Tiles = new ();
    
    public List<RangeAnimationTileData> AnimationTiles = new ();
    #nullable restore
}

[DataAsset("Ranges")]
public class RangeDataAsset : DataAsset<RangeData>
{
    private RangeDataAsset(string path) : base(path) {}
    
    public static void RegisterAsset(string path)
    {
        _instance = new RangeDataAsset(path);
        DataAsset<RangeData>.RegisterAsset();
    }
    
    public static bool Exists(string rangeId)
    {
        return Data.ContainsKey(rangeId);
    }

    /// <summary>
    /// Whether range tiles should not be cached by ability and instead recalculated whenever cursor or player position changes
    /// (as for now for any range containing CursorTiles property).
    /// </summary>
    /// <param name="rangeId">Range id.</param>
    /// <returns><c>true</c> if range is considered non-static, <c>false</c> otherwise.</returns>
    public static bool NonStaticRange(string rangeId)
    {
        if (!Exists(rangeId)) return true;
        return Data[rangeId].Tiles.Any(data => data.CursorLines is not null);
    }
}
