using CombatExtended.Framework.Core.Monsters;
using CombatExtended.Framework.Util;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Monsters;

namespace CombatExtended.Framework.ModDebug.UI;

[Registrable]
public static class CharacterOverlay
{
    
    public static bool PlayerSpriteOverlay { get; set; }
    
    public static bool MonsterSpriteOverlay { get; set; }
    
    public static bool MonsterBoundingBoxOverlay { get; set; }
    
    public static void Register()
    {
        Helper.Events.Display.RenderedWorld += OnRenderedWorld_DrawMonsterOverlay;
    }

    private static void OnRenderedWorld_DrawMonsterOverlay(object? sender, RenderedWorldEventArgs e)
    {
        if (PlayerSpriteOverlay)
        {
            var player = Game1.player;
            var pos = Game1.GlobalToLocal(player.Position);
            var rect = new Rectangle((int)pos.X, (int)pos.Y, player.Sprite.SpriteWidth * 4, player.Sprite.SpriteHeight * 4);
            e.SpriteBatch.Draw(Game1.staminaRect, rect, Color.Red * 0.5f);
        }
        foreach (var monster in Game1.player.currentLocation.characters.OfType<Monster>())
        {
            if (MonsterSpriteOverlay)
            {
                var pos = Game1.GlobalToLocal(monster.GetTopLeftCorner());
                var rect = new Rectangle((int)pos.X, (int)pos.Y, monster.Sprite.SpriteWidth * 4, monster.Sprite.SpriteHeight * 4);
                e.SpriteBatch.Draw(Game1.staminaRect, rect, Color.Red * 0.5f);
            }
            if (MonsterBoundingBoxOverlay)
            {
                var bb = monster.GetBoundingBox();
                var (localX, localY) = Game1.GlobalToLocal(new Vector2(bb.X, bb.Y));
                bb.X = (int)localX;
                bb.Y = (int)localY;
                e.SpriteBatch.Draw(Game1.staminaRect, bb, Color.Green * 0.5f);
            }
        }
    }
}