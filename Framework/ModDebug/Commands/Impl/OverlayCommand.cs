using CombatExtended.Framework.ModDebug.UI;
using CombatExtended.Framework.Util;
using StardewValley;

namespace CombatExtended.Framework.ModDebug.Commands.Impl;

[Command]
public class OverlayCommand : ICommand
{
    
    private const string MonsterOverlay = "m_sprite";
    private const string MonsterBoundingBoxOverlay = "m_bb";
    private const string PlayerOverlay = "p_sprite";

    public string Name => "overlay";

    public string Documentation => 
        @"
Toggle display of overlay of certain in-game things.

Usage: wb11.ce overlay <type> [value]

- type: the type of overlay to display. Can be one of:
    - m_sprite: display the overlay of monster sprite. The top left corner of overlay is where the mod considers the top left corner of the monster to be. The bounds of overlay is where scaled sprite of monster ends. The color of overlay is red.
    - m_bb: display the overlay of monster bounding box bounds. The color of overlay is green.
    - p_sprite: display the overlay of current player sprite. The top left corner of overlay is where the mod considers the top left corner of the monster to be. The bounds of overlay is where scaled sprite of player ends. The color of overlay is red.
- value: bool value, if set will set corresponding overlay to the specified value. If omitted, overlay display will be toggled.
        ";

    public void Execute(string command, string[] args)
    {
        switch (args[0])
        {
            case MonsterOverlay:
                ArgUtility.TryGetOptionalBool(args, 0, out var value, out _, !CharacterOverlay.MonsterSpriteOverlay);
                CharacterOverlay.MonsterSpriteOverlay = value;
                Log.Info($"Set monster sprite overlay to '{value}'.");
                break;
            case MonsterBoundingBoxOverlay:
                ArgUtility.TryGetOptionalBool(args, 0, out value, out _, !CharacterOverlay.MonsterBoundingBoxOverlay);
                CharacterOverlay.MonsterBoundingBoxOverlay = value;
                Log.Info($"Set monster bounding box overlay to '{value}'.");
                break;
            case PlayerOverlay:
                ArgUtility.TryGetOptionalBool(args, 0, out value, out _, !CharacterOverlay.PlayerSpriteOverlay);
                CharacterOverlay.PlayerSpriteOverlay = value;
                Log.Info($"Set monster sprite overlay to '{value}'.");
                break;
            default:
                Log.Error($"Unknown overlay type: '{args[0]}'.");
                break;
        }
    }
}
