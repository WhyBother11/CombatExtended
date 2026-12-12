# Abilities

Abilities are actions that can have cooldowns, duration, different trigger effects. Ability data is located in
`Mods/WhyBother11.CombatExtended/Abilities`. This is a dictionary with key being ability ID and value being data model
described below.

For use with weapons, abilities were designed with the intention of being tied to only one weapon. They can be added to
multiple weapons, but the stability of doing so is not guaranteed.

## AbilityData

The following table describes shared fields for ability with `Default` type and any other types.

| Field                        | Type                    | Description                                                                                                                                                                                               |
|------------------------------|-------------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `Type`                       | `string`                | The type of this ability. Can be `Default`, `Continuous`, `Throw` or `Toggleable`.                                                                                                                        |
| `DisplayName`                | `string`                | The tokenizable text for in-game display name of this ability.                                                                                                                                            |
| `Description`                | `string`                | The tokenizable text for in-game description of this ability. The cooldown and duration times are automatically displayed in-game.                                                                        |
| `Cooldown`                   | `float`                 | The time (in seconds) for next ability trigger to be available.                                                                                                                                           |
| `Texture`                    | `string`                | The asset name containing icon for this ability. The icon should be 16x16.                                                                                                                                |
| `SpriteIndex`                | `float`                 | The index within `Texture` of icon for this ability.                                                                                                                                                      |
| `HighlightRangeId`           | `string`                | *(Optional)* The ID of range from `Mods/WhyBother11.CombatExtended/Range` that should be highlighted when ability is selected and highlight buttons are pressed. If omitted, no range is highlighted.     |
| `UseActionCondition`         | `string`                | *(Optional)* The GSQ to check if `ActionsOnUse` should be triggered.                                                                                                                                      |
| `ActionsOnUse`               | `List<string>`          | *(Optional)* The list of actions that should be triggered when the ability is used.                                                                                                                       |
| `CooldownEndActionCondition` | `string`                | *(Optional)* The GSQ to check if `ActionsOnCooldownEnd` should be triggered.                                                                                                                              |
| `ActionsOnCooldownEnd`       | `List<string>`          | *(Optional)* The list of actions that should be triggered when the ability's cooldown is ended.                                                                                                           |
| `ContinuousAbilityData`      | `AbilityContinuousData` | *(Optional)* Describes additional data related to `Continuous` abilities and is required for them, otherwise ignored. Such abilities have duration and can be triggered during it for additional effects. |
| `ThrowAbilityData`           | `AbilityThrowData`      | *(Optional)* Describes additional data related to `Throw` abilities and is required for them, otherwise ignored. Such abilities allow to launch item-like projectile and take item from inventory.        |
| `ToggleableAbilityData`      | `AbilityToggleableData` | *(Optional)* Describes additional data related to `Toggleable` abilities. Such abilities can be used anytime (`Cooldown` is ignored for them) and may serve as a flag to enable other effects.            |
| `ContextTags`                | `List<string>`          | *(Optional)* The list of ability's context tags, similar to item's context tags.                                                                                                                          |
| `Keywords`                   | `List<string>`          | *(Optional)* The list of IDs of ability's keywords.                                                                                                                                                       |

### AbilityContinuousData

| Field                    | Type           | Description                                                                                                                         |
|--------------------------|----------------|-------------------------------------------------------------------------------------------------------------------------------------|
| `Duration`               | `float`        | The time (in seconds) for ability to be considered active and be triggered.                                                         |
| `AttachedToWeapon`       | `bool`         | *(Optional)* Whether ability should stop being active if associated weapon is unequipped. Defaults to `false`.                      |
| `DoTriggerEverySec`      | `float`        | *(Optional)* The period of time (in seconds) for ability to be triggered. If set to `0`, ability is not triggered. Defaults to `0`. |
| `EndActionCondition`     | `string`       | *(Optional)* The GSQ to check if `ActionsOnEnd` should be triggered.                                                                |
| `ActionsOnEnd`           | `List<string>` | *(Optional)* The list of actions that should be triggered when the ability's `Duration` is ended.                                   |
| `TriggerActionCondition` | `string`       | *(Optional)* The GSQ to check if `ActionsOnTrigger` should be triggered.                                                            |
| `ActionsOnTrigger`       | `List<string>` | *(Optional)* The list of actions that should be triggered when the ability is triggered (as per `DoTriggerEverySec`).               |

### AbilityThrowData

| Field          | Type     | Description                                                                                                                                                                                                                                                                                                                                                                                                               |
|----------------|----------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `ProjectileId` | `string` | ID of [projectile](https://github.com/WhyBother11/CombatExtended/blob/master/docs/projectiles.md) that corresponds to thrown item projectile. This projectile data *has* to include `ItemId` field, that is also used to take item from inventory.                                                                                                                                                                        |
| `Returnable`   | `float`  | *(Optional)* Whether the thrown item should return to player's inventory when associated projectile is destroyed. If set to `false`, the thrown item is dropped as debris once projectiel is gone. Defaults to `false`.                                                                                                                                                                                                   |
| `ReturnOnWarp` | `bool`   | *(Optional)* Whether the thrown item should return to player's inventory when the associated projectile is flying or it is destroyed and the item debris were spawned, but the player warped away from the location where projectile or debris were spawned. This is primarily intended for the items launched in the Mines to prevent losing them. Takes no effect if `Returnable` is set to `true`. Defaults to `true`. |
| `Angle`        | `float`  | *(Optional)* Specifies angle (in degrees), relative to the vector pointed up (e.g. `0` will launch projectile up, while `90` in the right direction). If omitted, projectile will be fired towards cursor.                                                                                                                                                                                                                |

### AbilityToggleableData

| Field       | Type   | Description                                                                                                                         |
|-------------|--------|-------------------------------------------------------------------------------------------------------------------------------------|
| `IsEnabled` | `bool` | The initial value of whether the ability is enabled, assigned when the ability was first added during the day. Defaults to `false`. |

Example for ability with `Continuous` type:

```json
{
    "Changes": [
        {
            "Action": "EditData",
            "Target": "Mods/WhyBother11.CombatExtended/Abilities",
            "Entries": {
                "{{ModID}}_YourAbility": {
                    "Type": "Continuous",
                    "DisplayName": "Example",
                    "Description": "ExampleAbility",
                    "Cooldown": 30,
                    "Texture": "Mods/{{ModID}}/Abilities",
                    "SpriteIndex": 1,
                    "HighlightRangeId": "{{ModID}}_YourRange",
                    "ContextTags": [
                        "cool_ability"
                    ],
                    "ContinuousAbilityData": {
                        "Duration": 30,
                        "DoTriggerEverySec": 5,
                        "ActionsOnTrigger": [
                            "WhyBother11.CombatExtended_DamageMonster Physical"
                        ]
                    }
                }
            }
        }
    ]
}
```

# Triggers, trigger actions, GSQs, tokenizables stuff

## Ability triggers

For the most use cases, it is recommended to use ability's fields for actions to be executed that work just like with triggers. 
Use them if you need to use any conditions.

### `WhyBother11.CombatExtended_AbilityUsed`

Raised when ability is used. Provides `Ability context`.

### `WhyBother11.CombatExtended_AbilityCooldownEnded`

Raised when ability's cooldown ends and it is available for trigger. Provides `Ability context`.

### `WhyBother11.CombatExtended_AbilityEnded`

Raised when `Continuous` ability's duration ends. Provides `Ability context`.

### `WhyBother11.CombatExtended_AbilityTriggered`

Raised when `Continuous` ability is triggered (as per `DoTriggerEverySec` in its data). Provides `Ability context`.

## Ability trigger actions

Required arguments are surrounded with `<>`, while optional with `[]`. If optional argument has `*` after it, it is optional
only under certain conditions. If argument has `+` after it, then it can be added multiple times, and if argument is required,
it should be present at least one time. `int` type arguments are prefixed with `#`, `float` with `%`, `bool` with `?`.

### `WhyBother11.CombatExtended_AddWeaponAbility`

Format: `WhyBother11.CombatExtended_AddWeaponAbility <AbilityId> <WeaponId>`

Used to manually add ability tied to a weapon. `AbilityId` corresponds to ability that should be added. `WeaponId` corresponds
to weapon to which this ability should be tied. Added ability will behave as if it was added in 
[weapon extension data](https://github.com/WhyBother11/CombatExtended/blob/master/docs/weapon-extensions.md#weaponextensiondata).

### `WhyBother11.CombatExtended_RemoveWeaponAbility`

Format: `WhyBother11.CombatExtended_RemoveWeaponAbility <AbilityId> <WeaponId>`

Used to manually remove ability tied to a weapon. Stability of removing ability defined in
[weapon extension data](https://github.com/WhyBother11/CombatExtended/blob/master/docs/weapon-extensions.md#weaponextensiondata)
is not guaranteed. `AbilityId` corresponds to ability that should be removed. `WeaponId` corresponds to weapon from 
which this ability will be removed.

### `WhyBother11.CombatExtended_SetAbilityCooldown`

Format: `WhyBother11.CombatExtended_SetAbilityCooldown <AbilityId> <%Cooldown>`

Used to override cooldown of ability. `AbilityId` corresponds to ability whose cooldown should be overriden. `Cooldown` is
overriding amount of seconds for cooldown. Cooldown cannot be negative.

### `WhyBother11.CombatExtended_RestoreAbilityCooldown`

Format: `WhyBother11.CombatExtended_RestoreAbilityCooldown <AbilityId>`

Used to restore cooldown of ability back to the defined `Cooldown` in ability data. `AbilityId` corresponds to ability 
whose cooldown should be restored.

### `WhyBother11.CombatExtended_SetAbilityDuration`

Format: `WhyBother11.CombatExtended_SetAbilityDuration <AbilityId> <%Duration>`

Used to override duration of `Continuous` ability. `AbilityId` corresponds to ability whose duration should be overriden. 
`Duration` is overriding amount of seconds for duration. Duration cannot be negative.

### `WhyBother11.CombatExtended_RestoreAbilityDuration`

Format: `WhyBother11.CombatExtended_RestoreAbilityDuration <AbilityId>`

Used to restore duration of `Continuous` ability back to the defined `Duration` in ability data. `AbilityId` corresponds 
to ability whose duration should be restored.

## Ability game state queries

Required arguments are surrounded with `<>`, while optional with `[]`. If optional argument has `*` after it, it is optional
only under certain conditions. If argument has `+` after it, then it can be added multiple times, and if argument is required,
it should be present at least one time. `int` type arguments are prefixed with `#`, `float` with `%`, `bool` with `?`.
Every game state query can be alternatively prefixed with `WB11.CE_` instead of `WhyBother11.CombatExtended_`.

### `WhyBother11.CombatExtended_ABILITY_ID`

Format: `WhyBother11.CombatExtended_ABILITY_ID <AbilityId>+`

Can be used only in `Ability context`. Used to check ID of the context ability. `AbilityId` corresponds to multiple possible 
ability IDs to check against. Query returns `true` if any `AbilityId` is equal to ID of context ability, `false` otherwise.

### `WhyBother11.CombatExtended_ABILITY_CONTEXT_TAG`

Format: `WhyBother11.CombatExtended_ABILITY_CONTEXT_TAG <ContextTag>+`

Can be used only in `Ability context`. Used to check context tags of the context ability. `ContextTag` corresponds to 
multiple possible context tags to check against. Query returns `true` if any `ContextTag` is equal to one of context tag 
of context ability, `false` otherwise.

### `WhyBother11.CombatExtended_ABILITY_ACTIVE`

Format: `WhyBother11.CombatExtended_ABILITY_ACTIVE <AbilityId>+`

Used to check currently active `Continuous` abilities. `AbilityId` corresponds to multiple possible ability IDs to check 
against. Ability is checked across all abilities, which includes current weapon ability, previous weapons' abilities if 
they are not tied to them, and player abilities. Query returns `true` if any continuous ability with ID equal to `AbilityId`
is currently active, `false` otherwise.

### `WhyBother11.CombatExtended_ABILITY_ENABLED`

Format: `WhyBother11.CombatExtended_ABILITY_ENABLED <AbilityId>+`

Used to check enabled status of `Toggleable` abilities. `AbilityId` corresponds to multiple possible ability IDs to check
against. Ability is checked across all abilities, which includes current weapon ability, previous weapons' abilities if
they are not tied to them, and player abilities. Query returns `true` if any toggleable ability with ID equal to `AbilityId`
is currently enabled, `false` otherwise.
