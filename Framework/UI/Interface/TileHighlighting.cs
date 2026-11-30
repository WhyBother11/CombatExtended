using CombatExtended.Framework.Core.Abilities;
using CombatExtended.Framework.Util;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace CombatExtended.Framework.UI.Interface;

[Registrable]
public static class TileHighlighting
{
    
    /// <summary>
    /// List of tiles that should currently be highlighted.
    /// </summary>
    private static readonly List<Vector2> TilesToHighlight = new();

    public static void Register()
    {
        Helper.Events.Display.RenderedWorld += OnRenderedWorld_DrawHighlightedTiles;
        Helper.Events.Player.Warped += OnWarped_ClearHighlightedTiles;
        Helper.Events.GameLoop.DayEnding += (_, _) => { ClearHighlightedTiles(); };
        Helper.Events.GameLoop.ReturnedToTitle += (_, _) => { ClearHighlightedTiles(); };
    }
    
    /// <summary>
    /// Initiate highlighting <paramref name="ability"/>'s tiles from its <see cref="Ability.GetHighlightedTiles"/>
    /// </summary>
    /// <param name="ability">The ability to highlight.</param>
    public static void HighlightAbility(Ability ability)
    {
        var player = Game1.player;
        var cursorTile = Helper.Input.GetCursorPosition().Tile;
        var tiles = ability.GetHighlightedTiles(
            player,
            player.currentLocation,
            cursorTile,
            player.Tile);
        ClearHighlightedTiles();
        TilesToHighlight.AddRange(tiles);
    }
    
    /// <summary>
    /// Clear list of tiles that should be highlighted.
    /// </summary>
    public static void ClearHighlightedTiles()
    {
        TilesToHighlight.Clear();
    }
    
    /// <summary>
    /// Highlight tiles in <see cref="TilesToHighlight"/>.
    /// </summary>
    /// <param name="sender">Event sender.</param>
    /// <param name="e"><see cref="RenderedWorldEventArgs"/>.</param>
    private static void OnRenderedWorld_DrawHighlightedTiles(object? sender, RenderedWorldEventArgs e)
    {
        if (!TilesToHighlight.Any() || !Context.IsPlayerFree) return;
        var b = e.SpriteBatch;
        TilesToHighlight.ForEach(tile =>
        {
            var screenPosition = new Vector2(tile.X * Game1.tileSize - Game1.viewport.X, tile.Y * Game1.tileSize - Game1.viewport.Y);
            var rect = new Rectangle((int)screenPosition.X, (int)screenPosition.Y, Game1.tileSize, Game1.tileSize);
            b.Draw(Game1.staminaRect, rect, Color.Red * 0.25f);
        });
    }
    
    /// <summary>
    /// Clear all highlighted tiles whenever current player warps.
    /// </summary>
    /// <param name="sender">Event sender.</param>
    /// <param name="e"><see cref="WarpedEventArgs"/>.</param>
    private static void OnWarped_ClearHighlightedTiles(object? sender, WarpedEventArgs e)
    {
        if (!e.IsLocalPlayer) return;
        ClearHighlightedTiles();
    }
}
