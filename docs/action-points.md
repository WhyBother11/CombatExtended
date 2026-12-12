# Action points

Action points represent any arbitrary points that can be spent to do actions, replenished manually or overtime. Action
point data is located in `Mods/WhyBother11.CombatExtended/ActionPoints`. This is a dictionary with key being action point ID
and value being data model described below.

## ActionPointData

| Field           | Type           | Description                                                                                                                                                  |
|-----------------|----------------|--------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `DisplayName`   | `string`       | The tokenizable text for in-game display name of this action point.                                                                                          |
| `Description`   | `string`       | The tokenizable text for in-game description name of this action point. The max amount and replenish time (if not `-1`) are automatically displayed in-game. |
| `Texture`       | `string`       | The asset name containing icon for this action point. The icon should be 16x16.                                                                              |
| `SpriteIndex`   | `int`          | The index within `Texture` of icon for this action point.                                                                                                    |
| `MaxAmount`     | `int`          | The maximum amount of this action point.                                                                                                                     |
| `ReplenishTime` | `float`        | *(Optional)* The time (in seconds) for one action point to be replenished. If set to `-1`, action points are not replenished with time. Defaults to `-1`.    |
| `Keywords`      | `List<string>` | *(Optional)* The list of IDs of action point's keywords.                                                                                                     |

Example:

```json
{
    "Changes": [
        {
            "Action": "EditData",
            "Target": "Mods/WhyBother11.CombatExtended/ActionPoints",
            "Entries": {
                "{{ModID}}_MjolnirActionPoint": {
                    "DisplayName": "Example",
                    "Description": "ExampleActionPoint",
                    "MaxAmount": 100,
                    "ReplenishTime": 30,
                    "Texture": "Mods/{{ModID}}/ActionPoints",
                    "SpriteIndex": 0
                }
            }
        }
    ]
}
```

# Triggers, trigger actions, GSQs, tokenizables stuff

## Action points trigger actions

Required arguments are surrounded with `<>`, while optional with `[]`. If optional argument has `*` after it, it is optional
only under certain conditions. If argument has `+` after it, then it can be added multiple times, and if argument is required,
it should be present at least one time. `int` type arguments are prefixed with `#`, `float` with `%`, `bool` with `?`.

### `WhyBother11.CombatExtended_AddActionPoints`

Format: `WhyBother11.CombatExtended_AddActionPoints <ActionPointId> <#Amount>`

Used to manually add action points. `ActionPointId` corresponds to action point to add to. `Amount` is amount of action points
that should be added, capping at `MaxAmount`. If negative number, action point amount will be subtracted, otherwise added.

### `WhyBother11.CombatExtended_EnableActionPoint`

Format: `WhyBother11.CombatExtended_EnableActionPoint <ActionPointId>`

Used to manually enable action point. `ActionPointId` corresponds to action point to enable. Enabled action points start 
being shown on UI and being interacted with.

### `WhyBother11.CombatExtended_DisableActionPoint`

Format: `WhyBother11.CombatExtended_DisableActionPoint <ActionPointId>`

Used to manually disable action point. `ActionPointId` corresponds to action point to disable. Disabled action points stop
being shown on UI and being interacted with.

### `WhyBother11.CombatExtended_SetReplenishTime`

Format: `WhyBother11.CombatExtended_SetReplenishTime <ActionPointId> <%ReplenishTime>`

Used to override replenish time of action point. `ActionPointId` corresponds to action point whose replenish time should 
be overriden. `ReplenishTime` is overriding amount of seconds for replenish time.

### `WhyBother11.CombatExtended_RestoreReplenishTime`

Format: WhyBother11.CombatExtended_RestoreReplenishTime <ActionPointId>

Used to restore replenish time of action point back to the defined `ReplenishTime` in action point data. `ActionPointId` 
corresponds to action point whose replenish time should be restored.

### `WhyBother11.CombatExtended_SetMaxAmount`

Format: `WhyBother11.CombatExtended_SetMaxAmount <ActionPointId> <#MaxAmount>`

Used to override maximum amount of action point. `ActionPointId` corresponds to action point whose maximum amount should 
be overriden. `MaxAmount` is overriding max amount for replenish time.

### `WhyBother11.CombatExtended_RestoreMaxAmount`

Format: `WhyBother11.CombatExtended_RestoreMaxAmount <ActionPointId>`

Used to restore maximum amount of action point back to the defined `MaxAmount` in action point data. `ActionPointId`
corresponds to action point whose maximum amount should be restored.

## Action points game state queries

Required arguments are surrounded with `<>`, while optional with `[]`. If optional argument has `*` after it, it is optional
only under certain conditions. If argument has `+` after it, then it can be added multiple times, and if argument is required,
it should be present at least one time. `int` type arguments are prefixed with `#`, `float` with `%`, `bool` with `?`.
Every game state query can be alternatively prefixed with `WB11.CE_` instead of `WhyBother11.CombatExtended_`.

### `WhyBother11.CombatExtended_ACTION_POINTS`

Format: `WhyBother11.CombatExtended_ACTION_POINTS <ActionPointId> <#Min> [#Max]`

Used to check current amount of action points. `ActionPointId` corresponds to action point whose amount should be checked.
`Min` and `Max` (defaults to `int` max value) are used to define minimum and maximum possible amount of action points, respectively.
Query returns `true` if action point amount is between `Min` and `Max` inclusively, `false` otherwise.

### `WhyBother11.CombatExtended_MAX_ACTION_POINTS`

Format: `WhyBother11.CombatExtended_MAX_ACTION_POINTS <ActionPointId> <#Min> [#Max]`

Used to check current maximum amount of action points. `ActionPointId` corresponds to action point whose maximum amount 
should be checked. `Min` and `Max` (defaults to `int` max value) are used to define minimum and maximum possible amount of 
maximum amount of action points, respectively. Query returns `true` if maximum action point amount is between `Min` and `Max` 
inclusively, `false` otherwise.

## Tokenizable strings

Required arguments are surrounded with `<>`, while optional with `[]`. If optional argument has `*` after it, it is optional
only under certain conditions. If argument has `+` after it, then it can be added multiple times, and if argument is required,
it should be present at least one time. `int` type arguments are prefixed with `#`, `float` with `%`, `bool` with `?`.
Every tokenizable string can be alternatively prefixed with `WB11.CE_` instead of `WhyBother11.CombatExtended_`.

### `WhyBother11.CombatExtended_ActionPoints`

Format: `WhyBother11.CombatExtended_ActionPoints <ActionPointId>`

This tokenizable string will substitute in the amount of action points specified by `ActionPointId`. If this action point
was not enabled, tokenizable string will substitute in `0`.
