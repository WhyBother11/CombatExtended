using CombatExtended.Framework.Core.Projectiles;
using CombatExtended.Framework.Data.Areas;
using StardewValley;
using StardewValley.Extensions;
using StardewValley.Monsters;

namespace CombatExtended.Framework.Core.Areas.Ranges;

public static class RangeUtil
{
    public static void GetAffectedByRange(string rangeId, Farmer player, Monster? monster, CustomProjectile? projectile,
        out List<Farmer> affectedFarmers, out List<Monster> affectedMonsters)
    {
        var playerTile = player.Tile;
        var cursorTile = Helper.Input.GetCursorPosition().Tile;
        var monsterTile = monster?.Tile;
        var projectileTile = projectile?.Tile;
        var parsedTiles = RangeBuilder.BuildRange(rangeId, RangeDataAsset.Data[rangeId]);
        var tiles = GetTilesFromRelative(parsedTiles, cursorTile, playerTile, monsterTile, projectileTile);
        GetAffectedByRange(player.currentLocation, tiles, out affectedFarmers, out affectedMonsters);
    }
    
    
    public static HashSet<Vector2> GetTilesFromRelative(HashSet<ParsedVector> relativeTiles, Vector2 cursorTile,
        Vector2 playerTile, Vector2? monsterTile = null, Vector2? projectileTile = null)
    {
        var tiles = new HashSet<Vector2>();
        foreach (var tile in relativeTiles)
        {
            switch (tile.RelativeTo)
            {
                case RelativeToType.Cursor:
                    tiles.Add(
                        new Vector2(tile.Tile.X + cursorTile.X, tile.Tile.Y + cursorTile.Y)
                    ); break;
                case RelativeToType.Player:
                    tiles.Add(
                        new Vector2(tile.Tile.X + playerTile.X, tile.Tile.Y + playerTile.Y)
                    ); break;
                case RelativeToType.Monster:
                    if (monsterTile is null)
                    {
                        Log.Error("One of range builders has 'monster' type but was not used in monster context.");
                        break;
                    }
                    tiles.Add(
                        new Vector2(tile.Tile.X + monsterTile.Value.X, tile.Tile.Y + monsterTile.Value.Y)
                    ); break;
                case RelativeToType.Projectile:
                    if (projectileTile is null)
                    {
                        Log.Error("One of range builders has 'projectile' type but was not used in projectile context.");
                        break;
                    }
                    tiles.Add(
                        new Vector2(tile.Tile.X + projectileTile.Value.X, tile.Tile.Y + projectileTile.Value.Y)
                    ); break;
            }
        }
        return tiles;
    }


    /// <summary>
    /// Utility method to get affected tiles and affected entities.
    /// </summary>
    /// <param name="location">The location containing given <paramref name="tiles"/>.</param>
    /// <param name="tiles">List of affected by this skill tiles.</param>
    /// <param name="affectedFarmers">List of affected (including the one who triggered skill) farmers.</param>
    /// <param name="affectedMonsters">List of affected by this skill monsters.</param>
    public static void GetAffectedByRange(GameLocation location, HashSet<Vector2> tiles,
        out List<Farmer> affectedFarmers, out List<Monster> affectedMonsters)
    {
        affectedMonsters = new List<Monster>();
        affectedFarmers = new List<Farmer>();
        var monsters = location.characters.OfType<Monster>().ToList();
        var farmers = location.farmers;
        foreach (var vector2 in tiles)
        {
            var tileX = (int)vector2.X;
            var tileY = (int)vector2.Y;
            foreach (var monster in monsters)
            {
                if ((int)monster.Tile.X == tileX && (int)monster.Tile.Y == tileY)
                {
                    affectedMonsters.Add(monster);
                }
            }
            foreach (var farmer in farmers)
            {
                if ((int)farmer.Tile.X == tileX && (int)farmer.Tile.Y == tileY)
                {
                    affectedFarmers.Add(farmer);
                }
            }
        }
    }

    public static void BuildUpon(this BuilderType builderType, HashSet<ParsedVector> target, 
        IEnumerable<ParsedVector> input)
    {
        switch (builderType)
        {
            case BuilderType.Add:
                target.AddRange(input);
                break;
            case BuilderType.Remove:
                target.RemoveWhere(vector => input.Any(inp => 
                    inp.Tile.X.Equals(vector.Tile.X) && inp.Tile.Y.Equals(vector.Tile.Y)));
                break;
            default: 
                Log.Error($"Ignored unknown range action type: {builderType}.");
                break;
        }
    }

    public static HashSet<Vector2> GetAnimationTiles(string rangeId, Vector2 cursorTile,
        Vector2 playerTile, Vector2? specialTile = null)
    {
        var data = RangeDataAsset.Data[rangeId];
        var parsedVectors = data.AnimationTiles.Select(animationTile =>
            new ParsedVector(Enum.Parse<RelativeToType>(animationTile.RelativeTo),
                new Vector2(animationTile.Delta.X, animationTile.Delta.Y))).ToHashSet();
        return GetTilesFromRelative(parsedVectors, cursorTile, playerTile, specialTile);
    }
}
