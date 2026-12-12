# Monster statuses

Monster statuses are similar to monster buffs. They, too, allow to alter monster's stats, do actions on apply or have 
continuous effect, and display temporary animated sprites for visualising effects. The main difference is that monster
statuses are applied passively and do not have duration. They are applied based on conditions or by some of the mod systems,
but you cannot apply them directly. Monster status data is located in `Mods/WhyBother11.CombatExtended/MonsterStatuses`. 
This is a dictionary with key being monster status ID and value being data model described below.

## MonsterStatusData

| Field                               | Type                          | Description                                                                                                                                                                                                                                                                                                 |
|-------------------------------------|-------------------------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `DisplayName`                       | `string`                      | The tokenizable text for in-game display name of this monster status.                                                                                                                                                                                                                                       |
| `Description`                       | `string`                      | The tokenizable text for in-game description name of this monster status.                                                                                                                                                                                                                                   |
| `Texture`                           | `string`                      | The asset name containing icon for this monster status. The icon should be 16x16.                                                                                                                                                                                                                           |
| `SpriteIndex`                       | `float`                       | The index within `Texture` of icon for this monster status.                                                                                                                                                                                                                                                 |
| `DoTriggerEverySec`                 | `float`                       | *(Optional)* The time (in seconds) for monster status to be triggered. If set to `0`, no effect is triggered. Defaults to `0`.                                                                                                                                                                              |
| `DoAnimationEverySec`               | `float`                       | *(Optional)* The time (in seconds) for monster status animation sprite to be displayed. If set to `0`, no animation sprites are shown. Defaults to `0`.                                                                                                                                                     |
| `TemporaryAnimatedSprites`          | `List<string>`                | *(Optional)* The list of temporary animated sprites, as defined in `Mods/WhyBother11.CombatExtended/CombatTemporaryAnimatedSprites`, to be displayed when monster status *is applied*.                                                                                                                      |
| `AnimationTemporaryAnimatedSprites` | `List<string>`                | *(Optional)* The list of temporary animated sprites, as defined in `Mods/WhyBother11.CombatExtended/CombatTemporaryAnimatedSprites`, to be displayed *accordingly with* `DoAnimationEverySec`.                                                                                                              |
| `Condition`                         | `string`                      | *(Optional)* The GSQ to check if this monster status should be applied to the monster. This GSQ receives `Monster context`, so you can use any related queries. By default it is checked every 30 ticks (approximately half a second) and is infleunced by the config's `UpdateRate`, but to lesser degree. |
| `Attributes`                        | `MonsterStatusAttributesData` | *(Optional)* Describes what monster stats and how much should be altered when monster buff *is applied*. The data model is described below.                                                                                                                                                                 |
| `TriggerAttributes`                 | `MonsterStatusAttributesData` | *(Optional)* Describes what monster stats and how much should be altered *accordingly with* `DoTriggerEverySec`. The data model is described below.                                                                                                                                                         |
| `Keywords`                          | `List<string>`                | *(Optional)* The list of IDs of monster status's keywords.                                                                                                                                                                                                                                                  |

## MonsterStatusAttributesData

| Field            | Type                             | Description                                                                                                                                                                     |
|------------------|----------------------------------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `Attack`         | `float`                          | *(Optional)* How much should monster's damage to player be increased.                                                                                                           |
| `Resilience`     | `float`                          | *(Optional)* How much should monster's resilience (decreases damage received by monster) be increased.                                                                          |
| `Health`         | `float`                          | *(Optional)* How many health points should be added to the monster. Applied after `MaxHealth`.                                                                                  |
| `MaxHealth`      | `float`                          | *(Optional)* How much should monster's maximum health be increased.                                                                                                             |
| `MissChance`     | `float`                          | *(Optional)* How much should monster's miss chance (how often can weapon attack miss when hitting this monster) be increased.                                                   |
| `ArmorClass`     | `float`                          | *(Optional)* How much should monster's armor class be increased.                                                                                                                |
| `StunTime`       | `float`                          | *(Optional)* How long (in seconds) should the monster be stunned. Can be set to `-2` for indefinite time until monster status is removed.                                       |
| `Speed`          | `float`                          | *(Optional)* How much should monster's movement speed be increased.                                                                                                             |
| `ArmorClass`     | `float`                          | *(Optional)* How much should monster's [armor class](https://github.com/WhyBother11/CombatExtended/blob/master/docs/monster-extensions.md#monsterextensiondata) be increased.   |
| `Weight`         | `float`                          | *(Optional)* How much should monster's [weight](https://github.com/WhyBother11/CombatExtended/blob/master/docs/monster-extensions.md#monsterextensiondata) be increased.        |
| `HitMissRate`    | `float`                          | *(Optional)* How much should monster's [hit miss rate](https://github.com/WhyBother11/CombatExtended/blob/master/docs/monster-extensions.md#monsterextensiondata) be increased. |
| `DamageData`     | `List<DamageAttributesData>`     | *(Optional)* Describes the damage that the monster should receive.                                                                                                              |
| `ResistanceData` | `List<ResistanceAttributesData>` | *(Optional)* Describes what and how much monster's resistances should be altered.                                                                                               |

## DamageAttributesData

| Field        | Type     | Description                                                                                                                                                                                                                             |
|--------------|----------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `Id`         | `string` | The unique ID of this entry with the list.                                                                                                                                                                                              |
| `DamageType` | `string` | The [damage type](https://github.com/WhyBother11/CombatExtended/blob/master/docs/damage.md#damage-types) for damage this monster status should inflict on the monster.                                                                  |
| `Damage`     | `float`  | The amount of damage to deal to the monster. This field supports tokenizable string and context tokens (in this case `MonsterContext` is available), the result value must be of numerical type.                                        |
| `MaxDamage`  | `float`  | *(Optional)* If set, damage is rolled between `Damage` and `MaxDamage` inclusively. This field supports tokenizable string and context tokens (in this case `MonsterContext` is available), the result value must be of numerical type. |

## ResistanceAttributesData

| Field        | Type     | Description                                                                                                                                                                                                                                                                              |
|--------------|----------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `Id`         | `string` | The unique ID of this entry with the list.                                                                                                                                                                                                                                               |
| `DamageType` | `string` | The damage type from `Mods/WhyBother11.CombatExtended/DamageTypes` for which monster's resistance should be altered.                                                                                                                                                                     |
| `Delta`      | `float`  | How much monster's resistance should be increased. From the lowest to highest, it is: `Vulnerable`, `Sensitive`, `Normal`, `Enduring`, `Resistant`, `Immune`, meaning that delta `-2` will change resistance from `Resistant` to `Normal`. Altering `Immune` resistance takes no effect. |

Example:

```json
{
    "Changes": [
        {
            "Action": "EditData",
            "Target": "Mods/WhyBother11.CombatExtended/MonsterBuffs",
            "Entries": {
                "{{ModID}}_YourMonsterBuff": {
                    "DisplayName": "Example",
                    "Description": "ExampleMonsterStatus",
                    "DoEffectEverySec": 2,
                    "TemporaryAnimatedSprites": [
                        "{{ModID}}_TAS"
                    ],
                    "Condition": "!WhyBother11.CombatExtended_MONSTER_HAS_TAG PosionResistant",
                    "Attributes": {
                        "Resilience": -2,
                        "Speed": -1
                    },
                    "Effects": {
                        "DamageData": [
                            {
                                "Id": "PoisonDamage",
                                "DamageType": "Poison",
                                "Damage": 5,
                                "MaxDamage": 10
                            }
                        ]
                    },
                    "ContextTags": [
                        "cool_status"
                    ]
                }
            }
        }
    ]
}
```
