# Projectiles

Projectile data is located in `Mods/WhyBother11.CombatExtended/Projectiles`. This is a dictionary with key being projectile id and value being
data model described below.

## ProjectileData

Either `ItemId` or `Texture` with `SpriteIndex` should be set.

| Field               | Type             | Description                                                                                                                                                                        |
|---------------------|------------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `MinDamage`         | `int`            | *(Optional)* The minimum amount of damage to the monster when this projectile hits it. Defaults to `0`.                                                                            |
| `MinDamage`         | `int`            | *(Optional)* The maximum amount of damage to the monster when this projectile hits it. Defaults to `0`.                                                                            |
| `DamageType`        | `string`         | *(Optional)* The [damage type](https://github.com/WhyBother11/CombatExtended/blob/master/docs/damage.md#damage-types) for damage dealt by this projectile. Defaults to `Physical`. |
| `Bounces`           | `int`            | *(Optional)* The number of times the projectile can bounce off walls before being destroyed. Defaults to `0`.                                                                      |
| `Pierces`           | `int`            | *(Optional)* The number of times the projectile can hit enemies before being destroyed. Defaults to `1`.                                                                           |
| `MaxDistance`       | `int`            | *(Optional)* The maximum distance in tiles this projectile can travel. Defaults to `4`.                                                                                            |
| `Velocity`          | `float`          | *(Optional)* The speed of this projectile. Defaults to `10`.                                                                                                                       |
| `RotationVelocity`  | `float`          | *(Optional)* The rotation speed of this projectile.Defaults to `32`.                                                                                                               |
| `TailLength`        | `int`            | *(Optional)* The amount of segments in projectile tail. Defaults to `1`.                                                                                                           |
| `ItemId`            | `string`         | *(Optional)* The *qualified* ID of item whose sprite should be drawn for this projectile. If set, overrides both `Texture` and `SpriteIndex`.                                      |
| `Texture`           | `string`         | *(Optional)* The asset name containing sprite for this projectile. The sprite should be 16x16.                                                                                     |
| `SpriteIndex`       | `int`            | *(Optional)* The index within `Texture` of sprite for this projectile.                                                                                                             |
| `Animation`         | `string`         | *(Optional)* A custom animation for this projectile. The format is described below.                                                                                                |
| `LinkEffect`        | `LinkEffectData` | *(Optional)* The [link effect](https://github.com/WhyBother11/CombatExtended/blob/master/docs/effects.md#link-effects) ID used for link between this projectile and player.        |
| `DestroyOnWarp`     | `bool`           | *(Optional)* Whether this projectile should be destroyed when player warps away from the location where it was launched. Defaults to `false`.                                      |
| `DoTriggerEverySec` | `float`          | *(Optional)* The period of time (in seconds) for this projectile to be triggered. If set to `0`, projectile effects are not triggered. Defaults to `0`.                            |

### Projectile animation

Projectile animation specs is a string in the format of `[<SpriteIndex> <FrameAmount>]+`. `SpriteIndex` corresponds to a
sprite from `Texture`. This sprite is drawn for `FrameAmount` for frames. Once it was drawn `FrameAmount` of times, the 
next pair is handled, looping back to the beginning if the end was reached.

Example:

```json
{
    "Changes": [
        {
            "Action": "EditData",
            "Target": "Mods/WhyBother11.CombatExtended/Projectiles",
            "Entries": {
                "{{ModID}}_YourProjectile": {
                    "MinDamage": 10,
                    "MaxDamage": 20,
                    "DamageType": "Poison",
                    "Bounces": 2,
                    "MaxDistance": 10,
                    "Texture": "Mods/{{ModID}}/Projectiles",
                    "SpriteIndex": 5,
                    "Animation": "5 10 6 10 7 15 6 10"
                }
            }
        }
    ]
}
```

# Triggers, trigger actions, GSQs, tokenizables stuff

## Projectile triggers

### `WhyBother11.CombatExtended_ProjectileMonsterHit`

Raised when *added by the mod* projectile hits the monster. Provides `Projectile context` and `Monster context`.

### `WhyBother11.CombatExtended_ProjectileTriggered`

Raised when *added by the mod* projectile is triggered (as per `DoTriggerEverySec` in its data). Provides `Projectile context`.

## Projectile trigger actions

Required arguments are surrounded with `<>`, while optional with `[]`. If optional argument has `*` after it, it is optional
only under certain conditions. If argument has `+` after it, then it can be added multiple times, and if argument is required,
it should be present at least one time. `int` type arguments are prefixed with `#`, `float` with `%`, `bool` with `?`.

### `WhyBother11.CombatExtended_LaunchProjectile <ProjectileId> <Direction> [%Rotation]`

Used to launch a projectile. `ProjectileId` corresponds to the projectile that should be launched. `Direction` handles in
which direction should projectile be fired. This can be one of following:

- `_cursor`: fires projectile from player position in direction of cursor.
- In other cases, `Direction` is assumed to be an angle in degrees, relative to the vector pointed up (e.g. `0` will 
launch projectile up, while `90` in the right direction).

The launched projectile is always rotated towards launch direction. However, it assumes that the projectile texture is
pointed upwards (for example, arrow and dagger projectiles in `TileSheets/Projectiles`). If the texture is not pointed as
such, use `Rotation` (angle in degrees) for initial texture rotation.

### `WhyBother11.CombatExtended_LaunchProjectileMonsterClosest <ProjectileId> <%Radius> [?FromMonster]`

Used to launch a projectile towards closest monster. `ProjectileId` corresponds to the projectile that should be launched.
`Radius` specifies a radius in tiles of closest monster search, and if there are any, the projectile will be sent towards
the closest one.

If used in `Monster context`, `FromMonster` specifies if projectile should be sent from monster's position, defaults to `false`.

## Projectile game state queries

Required arguments are surrounded with `<>`, while optional with `[]`. If optional argument has `*` after it, it is optional
only under certain conditions. If argument has `+` after it, then it can be added multiple times, and if argument is required,
it should be present at least one time. `int` type arguments are prefixed with `#`, `float` with `%`, `bool` with `?`.
Every game state query can be alternatively prefixed with `WB11.CE_` instead of `WhyBother11.CombatExtended_`.

### `WhyBother11.CombatExtended_PROJECTILE_ID <ProjectileId>+`

Can be used only in `Projectile context`. Used to check ID of projectile in context. `ProjectileId` corresponds to multiple 
possible projectile IDs to check against. Query returns `true` if any `ProjectileId` is equal to ID of projectile in context, 
`false` otherwise.

### `WhyBother11.CombatExtended_PIERCES_LEFT <#Min> [#Max]`

Can be used only in `Projectile context`. Used to check how many pierces is left for projectile (for `WhyBother11.CombatExtended_ProjectileMonsterHit`
the actual value is after monster was hit and one pierce was subtracted). `Min` and `Max` (defaults to `int` max value)
specify minimum and maximum amount of pierces left. Query returns `true` if amount of pierces left is between `Min` and `Max`
inclusively, `false` otherwise. 

### `WhyBother11.CombatExtended_BOUNCES_LEFT <#Min> [#Max]`

Can be used only in `Projectile context`. Used to check how many bounces is left for projectile. `Min` and `Max` (defaults
to `int` max value) specify minimum and maximum amount of bounces left. Query returns `true` if amount of bounces left is
between `Min` and `Max` inclusively, `false` otherwise.

## Projectile tokenizable strings

Required arguments are surrounded with `<>`, while optional with `[]`. If optional argument has `*` after it, it is optional
only under certain conditions. If argument has `+` after it, then it can be added multiple times, and if argument is required,
it should be present at least one time. `int` type arguments are prefixed with `#`, `float` with `%`, `bool` with `?`.
Every tokenizable string can be alternatively prefixed with `WB11.CE_` instead of `WhyBother11.CombatExtended_`.

### `WhyBother11.CombatExtended_PiercesLeft`

Can be used only in `Projectile context`. This tokenizable string will substitute in the amount of pierces left for the
context projectile.

### `WhyBother11.CombatExtended_BouncesLeft`

Can be used only in `Projectile context`. This tokenizable string will substitute in the amount of bounces left for the
context projectile.
