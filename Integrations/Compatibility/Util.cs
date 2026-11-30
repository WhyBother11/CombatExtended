using StardewValley.Monsters;

namespace CombatExtended.Integrations.Compatibility;

public static class Util
{
    public static string GetNameFromTexture(this Monster monster) =>
        monster.Sprite.textureName.Value
            .Replace('_', ' ')
            .Split('\\').Last()
            .Split('/').Last(); // maybe it'd be okay in 99% cases?
}
