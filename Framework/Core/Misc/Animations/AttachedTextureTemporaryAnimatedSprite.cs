using CombatExtended.Framework.Data.Effects;
using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.Monsters;

namespace CombatExtended.Framework.Core.Misc.Animations;

/// <summary>
/// <see cref="TextureTemporaryAnimatedSprite"/> that is attached to some <see cref="Character"/>.
/// </summary>
public class AttachedTextureTemporaryAnimatedSprite : TextureTemporaryAnimatedSprite
{

    private readonly Character _attached;

    private Vector2 _prevAttachedPosition;
    
    public AttachedTextureTemporaryAnimatedSprite(
        string texturePath,
        Rectangle sourceRect,
        float animationInterval,
        int animationLength,
        int numberOfLoops,
        Vector2 position,
        float layerDepth,
        Color color,
        Character attachTo,
        bool flicker = false,
        bool flipped = false,
        float alphaFade = 0.0f,
        float scale = 1f,
        float scaleChange = 0f,
        float rotation = 0f,
        float rotationChange = 0f
    ) : base(
        texturePath, sourceRect, animationInterval, animationLength, numberOfLoops, position, layerDepth, color, flicker,
        flipped, alphaFade, scale, scaleChange, rotation, rotationChange)
    {
        _attached = attachTo;
        _prevAttachedPosition = attachTo.Position;
    }

    public override bool update(GameTime time)
    {
        var attachedDeltaX = _attached.Position.X - _prevAttachedPosition.X;
        var attachedDeltaY = _attached.Position.Y - _prevAttachedPosition.Y;
        Position = new Vector2(
            Position.X + attachedCharacter.yJumpOffset + attachedDeltaX,
            Position.Y + attachedCharacter.yJumpOffset + attachedDeltaY
        );
        _prevAttachedPosition = _attached.Position;
        return base.update(time);
    }

    public static AttachedTextureTemporaryAnimatedSprite FromData(TemporaryAnimatedSpriteData data, 
        Vector2 position, Character charToAttach, float layerDepth = 1f)
    {
        var color = SUtility.StringToColor(data.Color);
        return new AttachedTextureTemporaryAnimatedSprite(
            texturePath: data.Texture,
            sourceRect: data.SourceRect,
            animationInterval: data.Interval,
            animationLength: data.Frames,
            numberOfLoops: data.Loops,
            position: position + data.Delta,
            layerDepth: layerDepth,
            color: color ?? Color.White,
            attachTo: charToAttach,
            scale: data.Scale,
            alphaFade: data.AlphaFade,
            flicker: data.Flicker,
            flipped: data.Flip,
            scaleChange: data.ScaleChange,
            rotation: data.Rotation,
            rotationChange: data.RotationChange
        );
    }
}
