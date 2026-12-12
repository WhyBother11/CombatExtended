# Effects (temporary animated sprites and other cool stuff)

This doc contains info on different type of effects that can be used in conjunction with other systems.

# Temporary animated sprites

Temporary animated sprites can be spawned with some of mod mechanics. Data to spawn them is located in
`Mods/WhyBother11.CombatExtended/TemporaryAnimatedSprites`, which is a dictionary with key being temporary animated sprite ID
and value being data model described below.

## TemporaryAnimatedSpriteData

Some fields have type being `Dictionary<string, *>`. Such fields are intended to be used in a context where TAS can be spawned
relative to character (player or monster) position and to finely specify the spawn position depending on character. To determine
it, the keys are checked in the following order. In every key template symbols `<` and `>` should *NOT* be present in the
actual key, as they are served only for highlighting purposes.

- `Texture <Value>`. This is checked for monster whose texture is equal to `Value`. This is primarily intended for modded
monsters added via frameworks (`FTM` or `SpaceCore`). This should be used if for such monsters the TAS spawn position may
differ from spawn positions for their vanilla counterpart.
- `Name <Value>`. This is checked for monster whose name is equal to `Value`. Those names are the same ones as defined in
`Data/Monsters`, plus `Haunted Skull` for haunted skulls (as they are not present in the monster data).
- `Size <Value>`. This is checked against character's sprite size. `Value` should be in the format of `<Width>x<Height>`,
with `<` and `>` symbols *NOT* being present in `Value` (they are served only for highlighting purposes). `Width` and
`Height` are width and height of character's sprite, respectively. For player the size should be `16x32`, for monsters,
accordingly with their sprite sizes.

| Field                     | Type                            | Description                                                                                                                                                                                                                                                                                            |
|---------------------------|---------------------------------|--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `Texture`                 | `string`                        | The asset name containing this temporary animated sprite.                                                                                                                                                                                                                                              |
| `SourceRect`              | `Rectangle`                     | The pixel area for the first animated frame within `Texture`.                                                                                                                                                                                                                                          |
| `Attached`                | `bool`                          | *(Optional)* Whether this TAS should be attached to a character, if it is used in a context where it can be (such as in `MonsterBuffData`). Defaults to `false`.                                                                                                                                       |
| `Delta`                   | `Vector2`                       | *(Optional)* The delta to apply to the spawn position of this TAS. This is used when there's no character to spawn TAS relative to, or none of `DeltaByCharacter` entries apply to the character relative to which TAS should be spawned. Defaults to zero `Vector2` (`X` and `Y` being equal to `0`). |
| `DeltaByCharacter`        | `Dictionary<string, Vector2>`   | *(Optional)* If specified, the delta to apply to the spawn position of this TAS. Used to finely specify position delta depending on the character relative to which TAS should be spawned.                                                                                                             |
| `Movement`                | `Vector2`                       | *(Optional)* If specified, the rate of how much shoud TAS be moved on every tick, by `X` or `Y` axis. This is used when there's no character to spawn TAS relative to, or none of `MovementByCharacter` entries apply to the character relative to which TAS should be spawned.                        |
| `MovementByCharacter`     | `Dictionary<string, Vector2>`   | *(Optional)* If specified, the rate of how much shoud TAS be moved on every tick, by `X` or `Y` axis. Used to finely specify movement depending on the character relative to which TAS should be spawned.                                                                                              |
| `RandomSpawn`             | `bool`                          | *(Optional)* Whether this TAS spawn position should be randomised according to `RandomBounds` or `RandomBoundsByCharacter` sizes (the left corner of spawn bounds is still determined by spawn position and `Delta` or `DeltaByCharacter`). Defaults to `false`.                                       |
| `RandomBounds`            | `Rectangle`                     | *(Optional)* The size of bounds for randomized spawn position. Defaults to empty rectangle (with `Width` and `Height` equal to `0` which results in TAS spawned on initial spawn position). This is applied after `Delta` or `DeltaByCharacter`.                                                       |
| `RandomBoundsByCharacter` | `Dictionary<string, Rectangle>` | *(Optional)* If specified, the size of bounds for randomized spawn position. Used to finely specify random spawn bounds depending on the character relative to which TAS should be spawned. This is applied after `Delta` or `DeltaByCharacter`.                                                       |
| `Interval`                | `int`                           | *(Optional)* The duration (in milliseconds) for each frame in the animation. Defaults to `100`.                                                                                                                                                                                                        |
| `Frames`                  | `int`                           | *(Optional)* The amount of frames in the animation. Defaults to `1`.                                                                                                                                                                                                                                   |
| `Loops`                   | `float`                         | *(Optional)* The amount of times to repeat the animation. Defaults to `1`.                                                                                                                                                                                                                             |
| `Color`                   | `string`                        | *(Optional)* The tint color to apply to this TAS, if any. It should contain three different numbers in RGB format (for example, `255 0 0` will correspond to red colour.                                                                                                                               |
| `Flicker`                 | `bool`                          | *(Optional)* Causes the sprite to flicker in and out of view repeatedly. Defaults to `false`.                                                                                                                                                                                                          |
| `Flip`                    | `bool`                          | *(Optional)* Whether to flip the sprite horizontally when it's drawn. Defaults to `false`.                                                                                                                                                                                                             |
| `AlphaFade`               | `false`                         | *(Optional)* The rate of how much should TAS alpha value be changed on every tick. Defaults to `0`.                                                                                                                                                                                                    |
| `Scale`                   | `false`                         | *(Optional)* The initial multiplier to apply to `Texture` sprite size. Defaults to `1`.                                                                                                                                                                                                                |
| `ScaleChange`             | `false`                         | *(Optional)* The rate of how much should TAS scale value be changed on every tick. Defaults to `0`.                                                                                                                                                                                                    |
| `Rotation`                | `false`                         | *(Optional)* The initial value for rotation of this TAS. The rotation point is the center of TAS. Defaults to `0`.                                                                                                                                                                                     |
| `RotationChange`          | `false`                         | *(Optional)* The rate of how much should TAS rotation value be changed on every tick. Defaults to `0`.                                                                                                                                                                                                 |

# Triggers, trigger actions, GSQs, tokenizables stuff

## Trigger actions

Required arguments are surrounded with `<>`, while optional with `[]`. If optional argument has `*` after it, it is optional
only under certain conditions. If argument has `+` after it, then it can be added multiple times, and if argument is required,
it should be present at least one time. `int` type arguments are prefixed with `#`, `float` with `%`, `bool` with `?`.

### `WhyBother11.CombatExtended_LightningStrike`

Format: `WhyBother11.CombatExtended_LightningStrike [RangeId]* [Target]*`

Used to draw a lightning bolt. `RangeId` corresponds to [range](https://github.com/WhyBother11/CombatExtended/blob/master/docs/ranges.md)
which contains characters on top of which lightning strike should be drawn. `Target` specifies type of those characters:
if it is `all` (default value), lightning strike is drawn for every character, if `player`, for every player, and if `monster`,
for every monster.

If this action is used in `Monster context`, `RangeId` and `Target` may be omitted, in which case the lightning bolt will 
be drawn on top of context monster.
