# Monster extensions

Monster extension data is located in `Mods/WhyBother11.CombatExtended/MonsterExtensionData`. This is a dictionary with key 
being existing monster name (as defined in `Data/Monsters`). The value is data model described below. They are used to extend 
vanilla monsters. `assets/monster_extensions.json` already includes entries for all vanilla monsters plus entry for 
`Haunted Skull` that is not present in vanilla.

Custom monsters can be added as well. For new monster classes added by C# the key should be monster's `Name`. For monsters 
added by FarmTypeManager or SpaceCore the key should be monster's texture name (`Sprite` for FTM and `MonsterTextureOverride` 
for SpaceCore).

## MonsterExtensionData

| Field              | Type     | Description                                                                                                                                                                                                  |
|--------------------|----------|--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `Tags`             | `string` | *(Optional)* The space delimited string of tag IDs that should be applied to this monster.                                                                                                                   |
| `ExtraArmorClass`  | `int`    | *(Optional)* The extra armor class for this monster (the default for every monster is `3`). Can be negative. Every armor point corresponds to 5% miss chance that stacks with monster's native `missChance`. |
| `ExtraWeight`      | `float`  | *(Optional)* The extra weight for this monster (the default for every monster is `2`). Can be negative (but the result value will never be below `-6`). Used in some of monster displacement calculations.   |
| `ExtraHitMissRate` | `float`  | *(Optional)* The extra hit miss rate for this monster (the default for every monster is `0.0`). Negative values are treated as `0.0`. Corresponds to chance that the the player will dodge monster attack.   |

Example for monster added with framework:

```json
{
    "Changes": [
        {
            "Action": "EditData",
            "Target": "Mods/WhyBother11.CombatExtended/MonsterExtensionData",
            "Entries": {
                "Mods/{{ModID}}/Sprites/YourMonster": {
                    "Tags": "Flying Ghost <YourCustomTag>",
                    "ExtraArmorClass": 5    
                }
            }
        }
    ]
}
```

# Monster tags

Monster tags are similar to item context tags. They can be used to broadly categorise monsters, define resistances to 
different damage types and apply actions based on tags.

Monster tag data is located in `Mods/WhyBother11.CombatExtended/Tags`. This is a dictionary with key being tag id and value 
being data model described below. `assets/tags.json` already includes a lot of built-in tags to use.

## TagData

| Field         | Type                   | Description                                                                                                                                                                                                                              |
|---------------|------------------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `Id`          | `string`               | The ID of this tag.                                                                                                                                                                                                                      |
| `Priority`    | `int`                  | Used to define order in which tags are applied. Entries with lower `Priority` will be applied first, letting entries with higher priority override their changes.                                                                        |
| `DisplayName` | `string`               | *(Optional)* The tokenizable string for in-game display name of this tag. If not set, this tag will not be shown anywhere.                                                                                                               |
| `Condition`   | `string`               | *(Optional)* The GSQ to check if this tag should be applied. This should generally be used for the broadest tags, for example tags depending on location. This is run once per monster when it spawns or player enters location with it. |
| `Resistances` | `List<ResistanceData>` | *(Optional)* The list of data models to define resistances. The data model is described below.                                                                                                                                           |

### ResistanceData

| Field   | Type     | Description                                                                                                                                                                                                                                    |
|---------|----------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `Type`  | `string` | The ID of damage type, as defined in `Mods/WhyBother11.CombatExtended/DamageTypes` to which resistance should apply.                                                                                                                           |
| `Value` | `string` | The resistance value for `Type` damage type. Can be one of: `Immune` (takes no damage), `Resistant` (50% of damage), `Enduring` (75% of damage), `Normal` (no damage changes), `Sensitive` (150% of damage) and `Vulnerable` (200% of damage). |

Example:

```json
{
    "Changes": [
        {
            "Action": "EditData",
            "Target": "Mods/WhyBother11.CombatExtended/Tags",
            "Entries": {
                "CustomTag": {
                    "Id": "CustomTag",
                    "DisplayName": "CoolTag",
                    "Priority": -100,
                    "Condition": "LOCATION_NAME Here Woods",
                    "Resistances": [
                        {
                            "Type": "Physical",
                            "Value": "Resistant"
                        }
                    ]
                }
            }
        }
    ]
}
```

# Triggers, trigger actions, GSQs, tokenizables stuff

## Monster triggers

### `WhyBother11.CombatExtended_MonsterDied`

Raised when monster takes any damage and its health drops below 0. Provies `Monster context`.

## Monster game state queries

Required arguments are surrounded with `<>`, while optional with `[]`. If optional argument has `*` after it, it is optional
only under certain conditions. If argument has `+` after it, then it can be added multiple times, and if argument is required,
it should be present at least one time. `int` type arguments are prefixed with `#`, `float` with `%`, `bool` with `?`.
Every game state query can be alternatively prefixed with `WB11.CE_` instead of `WhyBother11.CombatExtended_`.

### `WhyBother11.CombatExtended_MONSTER_STAT`

Format: `WhyBother11.CombatExtended_MONSTER_STAT <StatType> [%Min]* [%Max]`

Can be used only in `Monster context`. Used to check value of particular monster stat. `StatType` corresponds to which 
monster stat to check. Elligible stat types are the same as defined fields [here](https://github.com/WhyBother11/CombatExtended/blob/master/docs/monster-buffs.md#monsterbuffattributesdata),
minus `DamageData` and `ResistanceData` fields. `Min` and `Max` (defaults to `int` max value) specify minimum and maximum
possible value of monster stat.

If `StatType` *IS* `MissChance`, `StunTime` or `HitMissRate`, if both `Min` and `Max` are omitted, the query will check if
the stat value is *greater than* zero (that is, monster is stunned in case of `StunTime` or there are non-zero chances of 
corresponding checks in case of `MissChance` and `HitMissRate`). If `StatType` *IS NOT* `Resilience` or `Weight`, any 
*less than or equal to* zero value will be treated as `int` min value. `MissChance` and `HitMissRate` values are in range
of `[0, 1]`, `StunTime` is in milliseconds.

Query will return `true` if mentioned special cases are fulfilled or if monster stat value is between `Min` and `Max` in
non-special cases, `false` otherwise.

### `WhyBother11.CombatExtended_MONSTER_RESISTANCE`

Format: `WhyBother11.CombatExtended_MONSTER_RESISTANCE <DamageTypeId> <MinResistance> [MaxResistance]`

Can be used only in `Monster context`. Used to check damage resistance of context monster. `DamageTypeId` corresponds to
the [damage type](https://github.com/WhyBother11/CombatExtended/blob/master/docs/damage.md#damage-types) to which monster's
resistance should be checked. `MinResistance` and `MaxResistance` (defaults to `MinResistance`) specify minimum and maximum
value of resistances to check (the order from highest to lowest is `Immune`, `Resistant`, `Enduring`, `Normal`, `Sensitive` 
and `Vulnerable`). Query returns `true` if monster's resistance to given `DamageTypeId` is between `MinResistance` and
`MaxResistance`, `false` otherwise.

### `WhyBother11.CombatExtended_MONSTER_HAS_TAG`

Format: `WhyBother11.CombatExtended_MONSTER_HAS_TAG <TagId>+`

Can be used only in `Monster context`. Used to check monster's tags. `TagId` corresponds to multiple possible tag IDs to 
check against. Query returns `true` if any `TagId` is equal to ID of one of context monster's tags, `false` otherwise.

### `WhyBother11.CombatExtended_MONSTER_NAME`

Format: `WhyBother11.CombatExtended_MONSTER_NAME <MonsterName>+`

Can be used only in `Monster context`. Used to check monster's name, as defined in `Data/Monsters`. `MonsterName` corresponds 
to multiple possible monster names to check against. Query returns `true` if any `MonsterName` is equal to monster name 
of context monster, `false` otherwise.

### `WhyBother11.CombatExtended_MONSTER_HAS_BUFF`

Format: `WhyBother11.CombatExtended_MONSTER_HAS_BUFF <MonsterBuffId>+`

Can be used only in `Monster context`. Used to check monster's buffs. `MonsterBuffId` corresponds to multiple possible 
monster buff IDs to check against. Query returns `true` if any `MonsterBuffId` is equal to one of context monster's currently 
applied monster buffs, `false` otherwise.

### `WhyBother11.CombatExtended_MONSTER_HAS_STATUS`

Format: `WhyBother11.CombatExtended_MONSTER_HAS_STATUS <MonsterStatusId>+`

Can be used only in `Monster context`. Used to check monster's statuses. `MonsterStatusId` corresponds to multiple possible
monster status IDs to check against. Query returns `true` if any `MonsterStatusId` is equal to one of context monster's currently
applied monster statuses, `false` otherwise.

### `WhyBother11.CombatExtended_MONSTER_BUFF_STACKS`

Format: `WhyBother11.CombatExtended_MONSTER_BUFF_STACKS <MonsterBuffId> <#Min> [#Max]`

Can be used only in `Monster context`. Used to check stack amount of given monster buff inflicted upon context monster. 
`MonsterBuffId` corresponds to monster buff whose stack amount should be checked. `Min` and `Max` (defaults to `int` max value) 
specify minimum and maximum possible amount of stack for given monster buff. Query returns `true` if `MonsterBuffId` is 
stackable and its stack amount on context monster is between `Min` and `Max` inclusively, `false` otherwise.

## Tokenizable strings

Required arguments are surrounded with `<>`, while optional with `[]`. If optional argument has `*` after it, it is optional
only under certain conditions. If argument has `+` after it, then it can be added multiple times, and if argument is required,
it should be present at least one time. `int` type arguments are prefixed with `#`, `float` with `%`, `bool` with `?`.
Every tokenizable string can be alternatively prefixed with `WB11.CE_` instead of `WhyBother11.CombatExtended_`.

### `WhyBother11.CombatExtended_MonsterStat`

Format: `WhyBother11.CombatExtended_MonsterStat <MonsterStat>`

Can be used only in `Monster context`. This tokenizable string will substitute in the value of context monster stat, as specified
by `MonsterStat`. Elligible stat types are the same as defined fields [here](https://github.com/WhyBother11/CombatExtended/blob/master/docs/monster-buffs.md#monsterbuffattributesdata),
minus `DamageData` and `ResistanceData` fields. `MissChance` and `HitMissRate` values will be in range of `[0, 1]`,
`StunTime` will be in milliseconds.

### `WhyBother11.CombatExtended_MonsterBuffStacks`

Format: `WhyBother11.CombatExtended_MonsterBuffStacks <MonsterBuffId>`

Can be used only in `Monster context`. This tokenizable string will substitute in the stack amount of monster buff specified
by `MonsterBuffId`, currently applied on context monster. If monster buff is not applied, token will substitute in `0`, if
monster buff is not stackable but applied, tokenizable string will substitute in `1`.
