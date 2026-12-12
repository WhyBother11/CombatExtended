# Damage types

Damage type data is located in `Mods/WhyBother11.CombatExtended/DamageTypes`. This is a dictionary with key being damage 
type ID and value being data model described below. By default, has `Physical` (applies to any weapon attack damage), 
`Ice`, `Fire`, `Lightning`, `Radiant` and `Poison` entries (as defined in `assets/damage_types.json`).

If you want to have a new damage type you can make a pull request with edits to `assets/damage_types.json` that include
new damage type so it can be used by other mods.

## DamageTypeData

| Field         | Type     | Description                                                                                                                                                                                                                                                                           |
|---------------|----------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `DisplayName` | `string` | The tokenizable text for in-game display name of this damage type.                                                                                                                                                                                                                    |
| `Description` | `string` | The tokenizable text for in-game description of this damage type.                                                                                                                                                                                                                     |
| `Color`       | `string` | The color that should be used to display damage numbers when dealing damage with this damage type. If it starts with `-1`, the vanilla damage color is used. Otherwise it should contain three different numbers in RGB format (for example, `255 0 0` will correspond to red colour. |
| `Texture`     | `string` | The asset name containing icon for this damage type. The icon should be 10x10 (yes).                                                                                                                                                                                                  |
| `SpriteIndex` | `int`    | The index within `Texture` of icon for this damage type.                                                                                                                                                                                                                              |

Example:

```json
{
    "Changes": [
        {
            "Action": "EditData",
            "Target": "Mods/WhyBother11.CombatExtended/DamageTypes",
            "Entries": {
                "{{ModID}}_YourDamageType": {
                    "DisplayName": "YourDamageType",
                    "Description": "Example",
                    "Color": "100 200 255",
                    "Texture": "Mods/{{ModID}}/DamageTypes",
                    "SpriteIndex": 0
                }
            }
        }
    ]
}
```

# Damage modifiers

Damage modifiers data allow to modify the game's damage formula. The data is located in `Mods/WhyBother11.CombatExtended/DamageModifiers`.
This is a dictionary with key being modifier ID and value being data model described below.

## DamageModifiersData

| Field       | Type                       | Description                                                                                                                                               |
|-------------|----------------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------|
| `Condition` | `string`                   | The GSQ to check if this modifier should be applied. This GSQ receives `Monster context`, so you can use any related queries, as well as `IS_CRIT` query. |
| `Modifiers` | `List<DamageModifierData>` | The list of data models describing when and how should damage be modified. The data model is desctibed below.                                             |

## DamageModifierData

| Field        | Type     | Description                                                                                                                                                                                                                                                                                                                                                                                                   |
|--------------|----------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `Id`         | `string` | The unique ID of this entry within the list.                                                                                                                                                                                                                                                                                                                                                                  |
| `Stage`      | `string` | The damage calculation stage at which damage modifier should be applied. Supported values and changes to damage calculation are described below in the `Damage calculation` section                                                                                                                                                                                                                           |
| `MinValue`   | `float`  | The minimum value that should be added to the damage or by which damage should be multiplied. This field supports tokenizable string and context tokens (in this case `MonsterContext` is available), the result value must be of numerical type.                                                                                                                                                             |
| `MaxValue`   | `float`  | *(Optional)* The maximum value that should be added to the damage or by which damage should be multiplied. If not present, defaults to value equal to `MinValue`. This field supports tokenizable string and context tokens (in this case `MonsterContext` is available), the result value must be of numerical type.                                                                                         |
| `DamageType` | `string` | *(Optional)* The damage type from `Mods/WhyBother11.CombatExtended/DamageTypes` for damage type that should be targeted by this modifier. For *multiplicative* stages can be set to `_all` which would multiply all damage types that were *previously* added.                                                                                                                                                |
| `Group`      | `string` | *(Optional)* The group ID that allows for *multiplicative* modifiers within the same group to add together (i.e if 1.1 and 1.5 modifiers are in the same group, the result multiplier is 1.1 + 1.5 = 1.6 instead of 1.1 * 1.5 = 1.65). As such, ignored on `damageRoll` and `additiveModifier` stages. The default group is `_default`, which is a default value if `Group` is not present in the data model. |

Example:

```json
{
    "Changes": [
        {
            "Action": "EditData",
            "Target": "Mods/WhyBother11.CombatExtended/DamageTypes",
            "Entries": {
                "{{ModID}}_Modifier1": {
                    "Condition": "WhyBother11.CombatExtended_MONSTER_HAS_TAG Serpent, WhyBother11.CombatExtended_CURRENT_WEAPON 62",
                    "Modifiers": [
                        {
                            "Id": "Modifier1_1",
                            "Stage": "damageRoll",
                            "MinValue": 10,
                            "MaxValue": 15,
                            "DamageType": "Lightning"
                        },
                        {
                            "Id": "Modifier1_2",
                            "Stage": "multiplicativeModifier",
                            "MinValue": 1.25,
                            "DamageType": "_all",
                            "Group": "{{ModID}}_group1"
                        }
                    ]
                },
                "{{ModID}}_Modifier2": {
                    "Condition": "WhyBother11.CombatExtended_MONSTER_HAS_TAG Serpent",
                    "Modifiers": [
                        {
                            "Id": "Modifier2_1",
                            "Stage": "multiplicativeModifier",
                            "MinValue": "<Query 1 Add <Query [WhyBother11.CombatExtended_BuffStacks {{ModID}}_SerpentSlayerBuff] Mul 0.05>>",
                            "DamageType": "_all",
                            "Group": "{{ModID}}_group1"
                        },
                        {
                            "Id": "Modifier2_2",
                            "Stage": "multiplicativeModifier",
                            "MinValue": 1.1,
                            "DamageType": "Physical"
                        }
                    ]
                }
            }
        }
    ]
}
```

## Damage calculation

The vanilla formula for damage when attacking monsters with weapon is: `damage = (random(minDamage, maxDamage) * <damageRollModifiers> * critMult (if critical strike) + Attack (buff stat) * 3) * <resultModifiers> - MonsterDefense`,
where `minDamage` and maxDamage are taken from the weapon's, `damageRollModifiers` are modifiers from ruby forging, as well as ruby and iridium rings (as two separate modifiers),
critMult is taken from weapon's native critical power multiplier and `CriticalPowerMultiplier` stat, `resiltModifiers` are taken from various sources,
for example enchantment effects and `Fighter` profession, and `MonsterDefense` is corresponding monster stat (also known as `resilience`).

The wiki has more thorough explanation [here](https://stardewvalleywiki.com/Combat/Mechanics#Formula_overview)

The mod allows to modify this formula:
`damage = (((random[minDamage, maxDamage] * <attackModifiers>) + <stage_DamageRoll>) * <stageGrouped_DamageRollMultiplier> * critMult (if critical strike) + Attack (buff stat) * 3 + <stage_AdditiveModifier>) * <stageGrouped_MultiplicativeModifier> * <resultModifiers> - MonsterDefense`

The new added expression components all start with stage, and value after `_` delimiter is the stage name (`Stage`) used in `DamageModifierData`,
so supported values are `DamageRoll`, `DamageRollMultiplier`, `AdditiveModifier` and `MultiplicativeModifier`. The grouped in new components
refers to grouped multiplicative modifiers, meaning that multiplicative modifiers that have the same group will add up to the group modifier by which
the value will be multiplied. For example, given groups `(1.1, 1.4)`, `(1.2)`, `(1.05, 1.2, 1.5)`, the result multiplier equals
`(1 + 0.1 + 0.4) * (1 + 0.2) * (1 + 0.05 + 0.2 + 0.5)`.

Taking example JSON listed above, it will add `10` to `15` extra `Lightning` damage to monsters having `Serpent` tag (i.e. if taking
data from bundled `tags.json`, regular serpents and royal serpents) and which were attacked with `Infinity Blade`. This added
damage will be increased with crits and any other damage multipliers. In case of using `Infinity Blade` it will also add into
multiplier group named `{{ModID}}_group1` multiplier `1.25` for any damage dealt that will be applied on top of any rolled
damage.

If just attacking monsters with `Serpent` tag (which is a more broad case), in addition to the aforementioned modifiers
(as modifiers stack if both of their conditions are fulfilled), there's extra multiplier for group `{{ModID}}_group1`, which 
utilizes context tokens and tokenizable string, resulting in multiplier of `1 + (given buff stacks) * 0.05`. If amount of 
buff stacks is 2, this results in total group multiplier, when using `Infinity Blade`, being `1.25 + 1.1 = 1.35`. There's 
also `1.1` multiplier for `Physical` damage that has different group, so in total multiplier for `Physical` damage is `1.35 * 1.1 = 1.485`,
while for any other damage type it is `1.35`.

# Triggers, trigger actions, GSQs, tokenizables stuff

## Damage triggers

### `WhyBother11.CombatExtended_AttackHitMonster`

Raised when player attacks with the weapon and the attack hits monster. This is raised for every hit monster independently.
Provides `Monster context` and `Damage context`.

### `WhyBother11.CombatExtended_AttackMissedMonster`

Raised when player attacks with the weapon and the attack misses monster. Provides `Monster context`.  This is raised for 
every hit missed monster independently. Provides `Monster context` and `Damage context`.

### `WhyBother11.CombatExtended_AttackHitAnyMonster`

Raised when player attacks with the weapon and the attacks hit some monsters. This is raised once per every weapon attack
that hit monster.

### `WhyBother11.CombatExtended_PlayerAttacked`

Raised when player attacks with the weapon.

## Damage trigger actions

Required arguments are surrounded with `<>`, while optional with `[]`. If optional argument has `*` after it, it is optional
only under certain conditions. If argument has `+` after it, then it can be added multiple times, and if argument is required, 
it should be present at least one time. `int` type arguments are prefixed with `#`, `float` with `%`, `bool` with `?`.

### `WhyBother11.CombatExtended_DamageMonster`

Format: `WhyBother11.CombatExtended_DamageMonster <DamageTypeId> <#Min> [#Max] [RangeId]*`

Used to deal damage to monster. `DamageTypeId` corresponds to the type of damage to be dealt. `Min` and `Max` (defaults to `Min`)
specify minimum and maximum amount of damage, respectively. `RangeId` specifies [range](https://github.com/WhyBother11/CombatExtended/blob/master/docs/ranges.md)
in which monsters should be damaged.

If this action is used in `Monster context`, `RangeId` may be omitted, in which case damage is dealt only to context monster.

### `WhyBother11.CombatExtended_AddPlayerHealth`

Format: `WhyBother11.CombatExtended_AddPlayerHealth <#Min> [#Max] [?Show]`

Used to add to or subtract from player's health. `Min` and `Max` (defaults to `Min`) specify minimum and maximum amount 
of health to add/subtract. `Show` (defaults to `false`) specifies if damage numbers (as when fairy trinket heals) should be shown.

## Damage game state queries

Required arguments are surrounded with `<>`, while optional with `[]`. If optional argument has `*` after it, it is optional
only under certain conditions. If argument has `+` after it, then it can be added multiple times, and if argument is required,
it should be present at least one time. `int` type arguments are prefixed with `#`, `float` with `%`, `bool` with `?`.
Every game state query can be alternatively prefixed with `WB11.CE_` instead of `WhyBother11.CombatExtended_`.

### `WhyBother11.CombatExtended_DAMAGE_RESULT`

Format: `WhyBother11.CombatExtended_DAMAGE_RESULT <#Min> [#Max]`

Can be used only in `Damage context`. Used to check resulting damage dealt to monster. `Min` and `Max` (defaults to `int`
max value) specify minimum and maximum amount of possible damage. Query returns `true` if resulting damage is between `Min`
and `Max` inclusively, `false` otherwise.

### `WhyBother11.CombatExtended_DAMAGE_BY_TYPE`

Format: `WhyBother11.CombatExtended_DAMAGE_BY_TYPE <DamageTypeId> <#Min> [#Max]`

Can be used only in `Damage context`. Used to check damage dealt to monster with type specified by `DamageTypeId`. `Min` and
`Max` (defaults to `int` max value) specify minimum and maximum amount of possible damage. Query returns `true` if damage
value of specified damage type is between `Min` and `Max` inclusively, `false` otherwise.

### `WhyBother11.CombatExtended_DAMAGE_IS_CRIT`

Format: `WhyBother11.CombatExtended_DAMAGE_IS_CRIT`

Can be used only in `Damage context`. Used to check if weapon attack resulted in critical hit. Query returns `true` if 
attack resulted in critical hit, `false` otherwise.

## Tokenizable strings

Required arguments are surrounded with `<>`, while optional with `[]`. If optional argument has `*` after it, it is optional
only under certain conditions. If argument has `+` after it, then it can be added multiple times, and if argument is required,
it should be present at least one time. `int` type arguments are prefixed with `#`, `float` with `%`, `bool` with `?`.
Every tokenizable string can be alternatively prefixed with `WB11.CE_` instead of `WhyBother11.CombatExtended_`.

### `WhyBother11.CombatExtended_DamageResult`

Format: `WhyBother11.CombatExtended_DamageResult`

Can be used only in `Damage context`. This tokenizable string will substitute in the value of total damage dealt by weapon
attack to the monster.

### `WhyBother11.CombatExtended_DamageByType`

Format: `WhyBother11.CombatExtended_DamageByType <DamageTypeId>`

Can be used only in `Damage context`. This tokenizable string will substitute in the value of damage amount of given type,
as specified by `DamageTypeId`, that was dealt to the monster. If damage with given type was not dealt, tokenizable string
will substitute in `0`.

### `WhyBother11.CombatExtended_LocalizedDamageType`

Format: `WhyBother11.CombatExtended_LocalizedDamageType <DamageTypeKey>`

This tokenizable string will substitute in localized damage type by given `DamageTypeKey`. This is mostly intended for use with
default damage types, in which case the values for key are following: `physical` (`Physical` damage type), `ice` (`Ice` damage
type), `fire` (`Fire` damage type), `lightning` (`Lightning` damage type), `radiant` (`Radiant` damage type), `poison`
(`Poison` damage type). For other damage types added by other mods, this tokenizable string will substitute in `DisplayName`,
taken from damage type data entry with ID being `DamageTypeKey` (so if working with CP don't use this tokenizable string 
inside of it, just use i18n localization tokens).
