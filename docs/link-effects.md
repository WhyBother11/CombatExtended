# Link effects

Links are effects to connect the player and some other entity (projectile or monster). Link effect data is located in
`Mods/WhyBother11.CombatExtended/LinkEffects`. This is a dictionary with key being link effect ID and value being data
model described below.

## LinkEffectData

| Field         | Type                    | Description                                                                                                                                                                                                                                                                      |
|---------------|-------------------------|----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `Texture`     | `string`                | The texture used for link drawn between target and the player. It is then repeated enough times to create a link, and the construction method is specified by `Type`.                                                                                                            |
| `Type`        | `string`                | Used to specify how link should be constructed. Can be one of: `Static` (only the first frame in `Frames` will be drawn), `Sequence` (frames will be drawn as specified by `FrameOrder`, looping back if necessary) and `Random` (frames will be chosen randomly on every draw). |
| `Frames`      | `List<int>`             | The list of indexes that specify positions for link frames within `Texture`.                                                                                                                                                                                                     |
| `Size`        | `Rectangle`             | *(Optional)* Used to specify the size in pixels of single link segment with `Width` and `Height` (both defalut to `16`).                                                                                                                                                         |
| `Scale`       | `float`                 | *(Optional)* The multiplier to apply to `Texture` sprite size. Defaults to `4`.                                                                                                                                                                                                  |
| `Duration`    | `float`                 | *(Optional)* The time (in seconds) for how much time should the link effect be drawn and have effect. If set to `-2` will be drawn until manually removed or attached entity is removed. Defaults to `-2`.                                                                       |
| `TriggerData` | `LinkEffectTriggerData` | *(Optional)* Used to specify additional data for trigger effects of this link. The data model is described below.                                                                                                                                                                |

### LinkEffectTriggerData

| Field                           | Type    | Description                                                                                                                                                                                                        |
|---------------------------------|---------|--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `DoMonsterTriggerEverySec`      | `float` | *(Optional)* The time (in seconds) for effect on linked monster to be triggered. As such, only applicable in conjuction with `LinkMonster` trigger action. If set to `0`, no effect is triggered. Defaults to `0`. |
| `DoMonsterTouchTriggerEverySec` | `float` | *(Optional)* The time (in seconds) for cooldown on single monster to be affected with link's touch effect. Applicable to any link effect. If set to `0`, no touch effect is triggered. Defaults to `0`.            |

# Triggers, trigger actions, GSQs, tokenizables stuff

## Triggers

### `WhyBother.CombatExtended_LinkEffectTriggered`

Raised when link effect is triggered on linked monster (as per `DoMonsterEffectEverySec` in its data). Provides `Monster 
context`. The target item's ID is the ID of associated link effect.

### `WhyBother.CombatExtended_MonsterTouchedLink`

Raised when monster touches some existing link (no less than per `DoMonsterTouchEffectEverySec` seconds). Provides
`Monster context`. The target item's ID is the ID of associated link effect.

## Trigger actions

### `WhyBother11.CombatExtended_LinkMonster`

Format: `WhyBother11.CombatExtended_LinkMonster <LinkEffectId> [RangeId]*`

Used to create a link effect between player and monster. `LinkEffectId` corresponds to link effect to apply between player
and monster. `RangeId` corresponds to [range](https://github.com/WhyBother11/CombatExtended/blob/master/docs/ranges.md)
which contains monsters with whom the link effect should be created.

If used in `Monster context`, `RangeId` can be omitted, in which case only context monster will be linked.

### `WhyBother11.CombatExtended_UnlinkMonster`

Format: `WhyBother11.CombatExtended_UnlinkMonster <LinkEffectId> [RangeId]*`

Used to create a link effect between player and monster. `LinkEffectId` corresponds to link effect to remove between player
and monster. `RangeId` corresponds to [range](https://github.com/WhyBother11/CombatExtended/blob/master/docs/ranges.md)
which contains monsters with whom the link effect should be removed.

If used in `Monster context`, `RangeId` can be omitted, in which case only context monster will be unlinked.
