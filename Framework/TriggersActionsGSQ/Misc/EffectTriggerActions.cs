using CombatExtended.Framework.Core.Areas.Ranges;
using CombatExtended.Framework.Core.Misc.Animations;
using CombatExtended.Framework.Core.Projectiles;
using CombatExtended.Framework.Data.Areas;
using CombatExtended.Framework.Data.Effects;
using CombatExtended.Framework.TriggersActionsGSQ.Util;
using CombatExtended.Framework.Util;
using StardewValley;
using StardewValley.Delegates;
using StardewValley.Monsters;
using static CombatExtended.Framework.TriggersActionsGSQ.Util.TriggerActionGSQTokenUtils;

namespace CombatExtended.Framework.TriggersActionsGSQ.Misc;

[TriggerActionGSQToken_Holder]
public static class EffectTriggerActions
{

    [TriggerAction]
    [MonsterContextAware]
    [ProjectileContextAware]
    private static bool LightningStrike(string[] args, TriggerActionContext ctx, Monster? monster, 
        CustomProjectile? projectile, out string error)
    {
        if (ArgUtility.TryGet(args, 1, out var rangeId, out error))
        {
            var entity = "all";
            if (ArgUtility.TryGet(args, 2, out var target, out error))
                entity = target;
            var player = Game1.player;
            Action<Farmer>? playerHandler = null;
            Action<Monster>? monsterHandler = null;
            if (entity is "all" or "player")
                playerHandler = DrawLightningBoltForCharacter;
            if (entity is "all" or "monster")
                monsterHandler = DrawLightningBoltForCharacter;
            return TryHandleRange(rangeId, monster, projectile, player, out error, monsterHandler, playerHandler);
        }
        if (!RequireContext(monster, out error)) return false;
        SUtility.drawLightningBolt(new Vector2(monster.Position.X, monster.Position.Y - monster.Sprite.SpriteHeight / 2f), 
            monster.currentLocation);
        return true;

        void DrawLightningBoltForCharacter(Character character)
        {
            SUtility.drawLightningBolt(
                new Vector2(character.Position.X, character.Position.Y - character.Sprite.SpriteHeight / 2f),
                character.currentLocation
            );
        }
    }

    [TriggerAction]
    [MonsterContextAware]
    [ProjectileContextAware]
    private static bool StartAnimatedSprite(string[] args, TriggerActionContext ctx, Monster? monster, 
        CustomProjectile? projectile, out string error)
    {
        if (!ArgUtility.TryGet(args, 1, out var spriteId, out error))
            return false;
        if (!TemporaryAnimatedSpriteDataAsset.Data.TryGetValue(spriteId, out var spriteData))
        {
            error = $"Unknown temporary sprite ID: '{spriteId}'";
            return false;
        }
        var positions = new List<(Vector2, Character?)>();
        if (ArgUtility.TryGet(args, 2, out var rangeId, out error))
        {
            if (!RangeDataAsset.Data.TryGetValue(rangeId, out var rangeData))
            {
                error = $"Invalid range id: {rangeId}";
                return false;
            }
            if (!ArgUtility.TryGet(args, 3, out var spawnArea, out error))
                return false;
            var playerTile = Game1.player.Tile;
            var cursorTile = Helper.Input.GetCursorPosition().Tile;
            var tiles = RangeUtil.GetTilesFromRelative(
                RangeBuilder.BuildRange(rangeId, rangeData), cursorTile, playerTile, monster?.Tile, projectile?.Tile);
            if (spawnArea is "tiles")
                positions.AddRange(tiles.Select(t => (t * 64f, (Character?)null)));
            else
            {
                RangeUtil.GetAffectedByRange(Game1.player.currentLocation, tiles, out var affectedFarmers, out var affectedMonsters);
                switch (spawnArea)
                {
                    case "monsters": positions.AddRange(GetPositionsWithCharacter(affectedMonsters)); break;
                    case "players": positions.AddRange(GetPositionsWithCharacter(affectedFarmers)); break;
                    case "allEntities":
                        positions.AddRange(GetPositionsWithCharacter(affectedMonsters));
                        positions.AddRange(GetPositionsWithCharacter(affectedFarmers));
                        break;
                    case "monsterTiles": positions.AddRange(GetPositionsWithCharacterForTiles(affectedMonsters)); break;
                    case "playerTiles": positions.AddRange(GetPositionsWithCharacterForTiles(affectedFarmers)); break;
                    case "allEntityTiles":
                        positions.AddRange(GetPositionsWithCharacterForTiles(affectedMonsters));
                        positions.AddRange(GetPositionsWithCharacterForTiles(affectedFarmers));
                        break;
                    case "rangeAnimationTiles":
                        positions.AddRange(
                            RangeUtil.GetAnimationTiles(rangeId, cursorTile, playerTile, monster?.Tile)
                                .Select(t => (t * 64f, (Character?)null))
                        );
                        break;
                }
            }
        }
        else if (RequireContext(monster, out error, contextName: "TAS monster"))
        {
            positions.Add((monster.Position, monster));
        }
        foreach (var (position, character) in positions)
        {
            var tas = spriteData.Attached && character is not null
                ? AttachedTextureTemporaryAnimatedSprite.FromData(spriteData, position, character)
                : TextureTemporaryAnimatedSprite.FromData(spriteData, position);
            Game1.player.currentLocation.temporarySprites.Add(tas);
        }
        return true;

        IEnumerable<(Vector2, Character?)> GetPositionsWithCharacter<TC>(List<TC> characters) where TC : Character =>
            characters.Select(c => (c.Position, (Character?)c));
        IEnumerable<(Vector2, Character?)> GetPositionsWithCharacterForTiles<TC>(List<TC> characters) where TC : Character =>
            characters.Select(c => (c.Tile * 64f, (Character?)null));
    }
}
