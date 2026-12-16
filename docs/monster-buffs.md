# Monster buffs

Monster buffs allow to alter monster's stats, do actions on apply or have trigger effects, and display temporary animated 
sprites for visualising effects. Monster buff data is located in `Mods/WhyBother11.CombatExtended/MonsterBuffs`. This is a 
dictionary with key being monster buff ID and value being data model described below.

## MonsterBuffData

| Field                               | Type                        | Description                                                                                                                                                                                                             |
|-------------------------------------|-----------------------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `Type`                              | `string`                    | The type of this monster buff. Can be `Default` or `Stackable`.                                                                                                                                                         |
| `DisplayName`                       | `string`                    | The tokenizable text for in-game display name of this monster buff.                                                                                                                                                     |
| `Description`                       | `string`                    | The tokenizable text for in-game description name of this monster buff.                                                                                                                                                 |
| `Duration`                          | `float`                     | The time (in seconds) for monster buff to be considered active and available to be triggered.                                                                                                                           |
| `Texture`                           | `string`                    | The asset name containing icon for this monster buff. The icon should be 16x16.                                                                                                                                         |
| `SpriteIndex`                       | `float`                     | The index within `Texture` of icon for this monster buff.                                                                                                                                                               |
| `IsDebuff`                          | `bool`                      | Whether this monster buff should be considered as debuff.                                                                                                                                                               |
| `GlowColor`                         | `Color`                     | *(Optional)* If specified, the color of glow to apply to monster when this monster buff is applied. Available formats are specified [here](https://stardewvalleywiki.com/Modding:Common_data_field_types#Color).        |
| `OverlayColor`                      | `Color`                     | *(Optional)* If specified, the color to overlay monster with when this monster buff is applied. Available formats are specified [here](https://stardewvalleywiki.com/Modding:Common_data_field_types#Color).            |
| `DoTriggerEverySec`                 | `float`                     | *(Optional)* The time (in seconds) for monster buff to be triggered. If set to `0`, monster buff is not triggered. Defaults to `0`.                                                                                     |
| `DoAnimationEverySec`               | `float`                     | *(Optional)* The time (in seconds) for monster buff animation sprite to be displayed. If set to `0`, no animation sprites are shown. Defaults to `0`.                                                                   |
| `TemporaryAnimatedSprites`          | `List<string>`              | *(Optional)* The list of [temporary animated sprites](https://github.com/WhyBother11/CombatExtended/blob/master/docs/effects.md#temporaryanimatedspritedata), to be displayed when monster buff *is applied*.           |
| `AnimationTemporaryAnimatedSprites` | `List<string>`              | *(Optional)* The list of [temporary animated sprites](https://github.com/WhyBother11/CombatExtended/blob/master/docs/effects.md#temporaryanimatedspritedata), to be displayed *accordingly with* `DoAnimationEverySec`. |
| `ApplyCondition`                    | `string`                    | *(Optional)* The GSQ to check if this monster buff should be applied to the monster. This GSQ receives `Monster context`, so you can use any related queries.                                                           |
| `Attributes`                        | `MonsterBuffAttributesData` | *(Optional)* Describes what monster stats and how much should be altered when monster buff *is applied*. The data model is described below.                                                                             |
| `TriggerAttributes`                 | `MonsterBuffAttributesData` | *(Optional)* Describes what monster stats and how much should be altered *accordingly with* `DoTriggerEverySec`. The data model is described below.                                                                     |
| `StackableData`                     | `MonsterBuffStackableData`  | *(Optional)* Describes additional data related to `Stackable` monster buffs and is required for them, otherwise ignored.                                                                                                |
| `ContextTags`                       | `List<string>`              | *(Optional)* The list of monster buff's context tags, similar to item's context tags.                                                                                                                                   |
| `Keywords`                          | `List<string>`              | *(Optional)* The list of IDs of monster buff's keywords.                                                                                                                                                                |

## MonsterBuffStackableData

| Field                       | Type                        | Description                                                                                                                                                                                                                                                              |
|-----------------------------|-----------------------------|--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `MaxStacks`                 | `int`                       | The maximum amount of stacks. If set to `-2` buff has no stack limit.                                                                                                                                                                                                    |
| `IndependentStacks`         | `bool`                      | *(Optional)* Whether stacks should be considered as independent, in which case every added stack will have its own timer (by default any added stack renews buff duration). Defaults to `false`.                                                                         |
| `AttributesPerStack`        | `MonsterBuffAttributesData` | *(Optional)* Used to calculate total added stats with stacks when monster buff is applied. Applies to extra stacks. Any value used here is multiplied by `current stack amount - 1`. That is, for the first stack (the original one), those values *will not be used*.   |
| `TriggerAttributesPerStack` | `MonsterBuffAttributesData` | *(Optional)* Used to calculate total added stats with stacks when monster buff is triggered. Applies to extra stacks. Any value used here is multiplied by `current stack amount - 1`. That is, for the first stack (the original one), those values *will not be used*. |

## MonsterBuffAttributesData

| Field            | Type                             | Description                                                                                                                                                                     |
|------------------|----------------------------------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `Attack`         | `float`                          | *(Optional)* How much should monster's damage to player be increased.                                                                                                           |
| `Resilience`     | `float`                          | *(Optional)* How much should monster's resilience (decreases damage received by monster) be increased.                                                                          |
| `Health`         | `float`                          | *(Optional)* How many health points should be added to the monster. Applied after `MaxHealth`.                                                                                  |
| `MaxHealth`      | `float`                          | *(Optional)* How much should monster's maximum health be increased.                                                                                                             |
| `MissChance`     | `float`                          | *(Optional)* How much should monster's miss chance (how often can weapon attack miss when hitting this monster) be increased.                                                   |
| `StunTime`       | `float`                          | *(Optional)* How long (in seconds) should the monster be stunned. Can be set to `-2` for indefinite time until monster buff is removed.                                         |
| `Speed`          | `float`                          | *(Optional)* How much should monster's movement speed be increased.                                                                                                             |
| `ArmorClass`     | `float`                          | *(Optional)* How much should monster's [armor class](https://github.com/WhyBother11/CombatExtended/blob/master/docs/monster-extensions.md#monsterextensiondata) be increased.   |
| `Weight`         | `float`                          | *(Optional)* How much should monster's [weight](https://github.com/WhyBother11/CombatExtended/blob/master/docs/monster-extensions.md#monsterextensiondata) be increased.        |
| `HitMissRate`    | `float`                          | *(Optional)* How much should monster's [hit miss rate](https://github.com/WhyBother11/CombatExtended/blob/master/docs/monster-extensions.md#monsterextensiondata) be increased. |
| `DamageData`     | `List<DamageAttributesData>`     | *(Optional)* Describes the damage that the monster should receive.                                                                                                              |
| `ResistanceData` | `List<ResistanceAttributesData>` | *(Optional)* Describes what and how much monster's resistances should be altered.                                                                                               |

## DamageAttributesData

| Field        | Type     | Description                                                                                                                                                                                                |
|--------------|----------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `Id`         | `string` | The unique ID of this entry with the list.                                                                                                                                                                 |
| `DamageType` | `string` | The [damage type](https://github.com/WhyBother11/CombatExtended/blob/master/docs/damage.md#damage-types) for damage this monster buff should inflict on the monster.                                       |
| `Damage`     | `float`  | The amount of damage to deal to the monster. This field supports tokenizable strings (with `MonsterContext` available), the result value must be of numerical type.                                        |
| `MaxDamage`  | `float`  | *(Optional)* If set, damage is rolled between `Damage` and `MaxDamage` inclusively. This field supports tokenizable strings (with `MonsterContext` available), the result value must be of numerical type. |

## ResistanceAttributesData

| Field        | Type     | Description                                                                                                                                                                                                                                                                              |
|--------------|----------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `Id`         | `string` | The unique ID of this entry with the list.                                                                                                                                                                                                                                               |
| `DamageType` | `string` | The [damage type](https://github.com/WhyBother11/CombatExtended/blob/master/docs/damage.md#damage-types) for which monster's resistance should be altered.                                                                                                                               |
| `Delta`      | `float`  | How much monster's resistance should be increased. From the lowest to highest, it is: `Vulnerable`, `Sensitive`, `Normal`, `Enduring`, `Resistant`, `Immune`, meaning that delta `-2` will change resistance from `Resistant` to `Normal`. Altering `Immune` resistance takes no effect. |

Example for monster buff with `Stackable` type:

```json
{
    "Changes": [
        {
            "Action": "EditData",
            "Target": "Mods/WhyBother11.CombatExtended/MonsterBuffs",
            "Entries": {
                "{{ModID}}_YourMonsterBuff": {
                    "Type": "Stackable",
                    "DisplayName": "Example",
                    "Description": "ExampleMonsterBuff",
                    "Duration": 100,
                    "IsDebuff": "true",
                    "DoTriggerEverySec": 2,
                    "TemporaryAnimatedSprites": [
                        "{{ModID}}_TAS"
                    ],
                    "Attributes": {
                        "Resilience": -5,
                        "Speed": -1
                    },
                    "TriggerAttributes": {
                        "DamageData": [
                            {
                                "Id": "PoisonDamage",
                                "DamageType": "Poison",
                                "Damage": 5,
                                "MaxDamage": 10
                            }
                        ]
                    },
                    "StackableData": {
                        "MaxStacks": 5,
                        "AttributesPerStack": {
                            "ArmorClass": -0.2
                        }
                    },
                    "ContextTags": [
                        "cool_debuff"
                    ]
                }
            }
        }
    ]
}
```

# Triggers, trigger actions, GSQs, tokenizables stuff

## Monster buff triggers

### `WhyBother11.CombatExtended_MonsterBuffApplied`

Raised when monster buff is applied on monster. Provides `Monster context` and `MonsterBuffContext`.

### `WhyBother11.CombatExtended_MonsterBuffExpired`

Raised when monster buff on monster expires. Provides `Monster context` and `MonsterBuffContext`. In multiplayer, if
monster buff was applied by farmhand player, this trigger is handled by them. For stackable buffs this player would be whoever
applied the first stack.

### `WhyBother11.CombatExtended_MonsterBuffRemoved`

Raised when monster buff is removed from monster by any other means except from natural expiration. Provides `Monster context` 
and `MonsterBuffContext`. When buff is removed `MonsterBuffExpired` is also raised afterwards.

### `WhyBother11.CombatExtended_MonsterBuffTriggered`

Raised when monster buff triggers its effects (as per `DoTriggerEverySec` in its data). Provides `Monster context` and 
`MonsterBuffContext`. In multiplayer, if monster buff was applied by farmhand player, this trigger is handled by them.
For stackable buffs this player would be whoever applied the first stack.

## Monster buff trigger actions

Required arguments are surrounded with `<>`, while optional with `[]`. If optional argument has `*` after it, it is optional
only under certain conditions. If argument has `+` after it, then it can be added multiple times, and if argument is required,
it should be present at least one time. `int` type arguments are prefixed with `#`, `float` with `%`, `bool` with `?`.

### `WhyBother11.CombatExtended_ApplyMonsterBuff <MonsterBuffId> [%Chance] [RangeId]*`

Used to apply monster buff on monster. `MonsterBuffId` corresponds to the monster buff that should be applied. `Chance`
(defaults to `1`) specifies chance of buff application (should be in `[0, 1]` range), rolled for every affected monster.
`RandeId` specifies [range](https://github.com/WhyBother11/CombatExtended/blob/master/docs/ranges.md) which contains the 
affected monsters.

If used in `Monster context`, `RangeId` can be omitted, in which case the monster buff will be applied only to the 
context monster.

### `WhyBother11.CombatExtended_RemoveMonsterBuff <MonsterBuffId> [%Chance] [RangeId]*`

Used to manually remove monster buff from monster. `MonsterBuffId` corresponds to the monster buff that should be removed.
`Chance` (defaults to `1`) specifies chance of buff removal (should be in `[0, 1]` range), rolled for every affected monster.
`RandeId` specifies [range](https://github.com/WhyBother11/CombatExtended/blob/master/docs/ranges.md) which contains the
affected monsters.

If used in `Monster context`, `RangeId` can be omitted, in which case the monster buff will be removed only from the 
context monster.

## Game state queries

Required arguments are surrounded with `<>`, while optional with `[]`. If optional argument has `*` after it, it is optional
only under certain conditions. If argument has `+` after it, then it can be added multiple times, and if argument is required,
it should be present at least one time. `int` type arguments are prefixed with `#`, `float` with `%`, `bool` with `?`.
Every game state query can be alternatively prefixed with `WB11.CE_` instead of `WhyBother11.CombatExtended_`.

### `WhyBother11.CombatExtended_MONSTER_BUFF_ID <MonsterBuffId>+`

Can be used only in `Monster buff context`. Used to check ID of monster buff in context. `MonsterBuffId` corresponds to
multiple possible monster buff IDs to check against. Query returns `true` if any `MonsterBuffId` is equal to ID of monster
buff in context, `false` otherwise.

### `WhyBother11.CombatExtended_MONSTER_BUFF_CONTEXT_TAG <ContextTag>+`

Can be used only in `Monster buff context`. Used to check context tags of monster buff in context. `ContextTag` corresponds
to multiple possible context tags to check against. Query returns `true` if any `ContextTag` is equal to one of context tag
of context monster buff, `false` otherwise. 
