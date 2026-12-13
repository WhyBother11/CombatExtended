using CombatExtended.Framework.Core.Monsters;
using CombatExtended.Framework.Data.Effects;
using StardewValley;
using StardewValley.Monsters;
using StardewValley.TokenizableStrings;

namespace CombatExtended.Framework.Core.Misc.Animations;

public static class AnimationUtils
{
    public static TextureTemporaryAnimatedSprite SpawnTemporaryAnimatedSpriteForCharacter(Character character, TemporaryAnimatedSpriteData data)
    {
        var position = character.Position;
        if (character is Monster monster)
            position = monster.GetTopLeftCorner();
        ParseTokenizedWithSize(character, data.PlacementForCharacter.X, data.PlacementForCharacter.Y,
            out var placementX, out var placementY);
        position.X += placementX;
        position.Y += placementY;
        var delta = GetWithByCharacter(character, data.DeltaByCharacter, data.Delta);
        position.X += delta.X;
        position.Y += delta.Y;
        if (data.RandomSpawn)
        {
            ParseTokenizedWithSize(character, data.RandomBounds.Width, data.RandomBounds.Height,
                out var boundsX, out var boundsY);
            var randomBounds = new Rectangle(0, 0, (int)boundsX, (int)boundsY);
            var bounds = GetWithByCharacter(character, data.RandomBoundsByCharacter, randomBounds);
            position.X += Game1.random.Next(0, bounds.Width);
            position.Y += Game1.random.Next(0, bounds.Height);
        }
        ParseTokenizedWithSize(character, data.Movement.X, data.Movement.Y,
            out var movementX, out var movementY);
        var defaultMovement = new Vector2(movementX, movementY);
        var movement = GetWithByCharacter(character, data.MovementByCharacter, defaultMovement);
        var tas = data.Attached
            ? AttachedTextureTemporaryAnimatedSprite.FromData(data, position, character)
            : TextureTemporaryAnimatedSprite.FromData(data, position);
        tas.motion = movement;
        return tas;
    }

    public static T GetWithByCharacter<T>(Character character, Dictionary<string, T>? data, T defaultValue)
    {
        if (character is Farmer player)
        {
            if (data is null) 
                return defaultValue;
            return data.GetValueOrDefault("Player", defaultValue);
        }
        if (character is not Monster monster) return defaultValue;
        if (data is not null)
        {
            var textureKey = $"Texture {monster.Sprite.textureName.Value}";
            if (data.TryGetValue(textureKey, out var delta))
                return delta;
            var nameKey = $"Name {monster.Name}";
            if (data.TryGetValue(nameKey, out delta))
                return delta;
            var sizeKey = $"Size {monster.Sprite.SpriteWidth}x{monster.Sprite.SpriteHeight}";
            if (data.TryGetValue(sizeKey, out delta))
                return delta;
        }
        return defaultValue;
    }

    private static void ParseTokenizedWithSize(Character character, string tokenized1, string tokenized2,
        out float parsed1, out float parsed2)
    {
        var substituted1 = tokenized1
            .Replace("<Width>", (character.Sprite.SpriteWidth * 4).ToString())
            .Replace("<Height>", (character.Sprite.SpriteHeight * 4).ToString());
        var substituted2 = tokenized2
            .Replace("<Width>", (character.Sprite.SpriteWidth * 4).ToString())
            .Replace("<Height>", (character.Sprite.SpriteHeight * 4).ToString());
        parsed1 = float.Parse(TokenParser.ParseText(substituted1));
        parsed2 = float.Parse(TokenParser.ParseText(substituted2));
    }
}