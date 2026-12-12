using CombatExtended.Framework.Data.Effects;
using StardewValley;
using StardewValley.Monsters;

namespace CombatExtended.Framework.Core.Misc.Animations;

public static class AnimationUtils
{
    public static TextureTemporaryAnimatedSprite SpawnTemporaryAnimatedSpriteForCharacter(Character character, TemporaryAnimatedSpriteData data)
    {
        var position = character.Position;
        var delta = GetWithByCharacter(character, data.DeltaByCharacter, data.Delta);
        position.X += delta.X;
        position.Y += delta.Y;
        if (data.RandomSpawn)
        {
            var bounds = GetWithByCharacter(character, data.RandomBoundsByCharacter, data.RandomBounds);
            position.X += Game1.random.Next(0, bounds.Width);
            position.Y += Game1.random.Next(0, bounds.Height);
        }
        var movement = GetWithByCharacter(character, data.MovementByCharacter, data.Movement ?? Vector2.Zero);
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
            return data.GetValueOrDefault("Size 16x32", defaultValue);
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
}