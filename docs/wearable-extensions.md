# Wearables (rings, hats, boots and so on)

This doc contains general info on the wearables that may now have effects.

## WearableExtensionData

This is not a separate data model per se, but a generic set of fields. Whatever data model it is applicable for, it will
be mentioned in that data model's fields.

| Field                 | Type                      | Description                                                                                                                                                                                                                                    |
|-----------------------|---------------------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `BuffAttributes`      | `BuffAttributesData`      | *(Optional)* Used to apply buff attrbiutes when wearing this wearable. This data model is vanilla and is described [here](https://stardewvalleywiki.com/Modding:Buffs) as field `Effects`.                                                     |
| `ExtraBuffAttributes` | `ExtraBuffAttributesData` | *(Optional)* Used to apply buff attrbiutes added by the mod when wearing this wearable. This data model and is described [here](https://github.com/WhyBother11/CombatExtended/blob/master/docs/buff-extensions.md#extrabuffattributesdata)     |
| `ActionsOnEquip`      | `List<string>`            | *(Optional)* The list of actions that should be triggered when this wearable is equipped.                                                                                                                                                      |
| `ActionsOnUnequip`    | `List<string>`            | *(Optional)* The list of actions that should be triggered when this wearable is unequipped.                                                                                                                                                    |
| `ActionsOnDayStart`   | `List<string>`            | *(Optional)* The list of actions that should be triggered on day started while this wearable is equipped. This is primarily intended for use cases when some effects may be cleared upon day ending (e.g. buffs) and may need to be reapplied. |
| `ActionsOnDayEnd`     | `List<string>`            | *(Optional)* The list of actions that should be triggered on day ending while this wearable is equipped. This is primarily intended for use cases when you need to clear some effects upon day ending.                                         |

# Rings

## RingExtensionData

Ring extension data is located in `Mods/WhyBother11.CombatExtended/RingExtensionData`. This is a dictionary with key being 
existing *unqualified* ring ID and value being data model described below. They are used to extend rings. This data model
extends `WearableExtensionData` and thus contains all of its values.

| Field           | Type      | Description                                                                                                                                                                                                                        |
|-----------------|-----------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `CopyFrom`      | `string`  | *(Optional)* The space delimited string of *unqualified* IDs of rings (as defined in `Data/Objects`). This ring will receive all special effects of rings in this field (that is, not buff stats, use `BuffAttributes` for those). |
| *common fields* | *various* | *(Optional)* See `WearableExtensionData` data model for generic fields supported by this data model.                                                                                                                               |

Example:

```json
{
    "Changes": [
        {
            "Action": "EditData",
            "Target": "Mods/WhyBother11.CombatExtended/RingExtensionData",
            "Entries": {
                "{{ModID}}_YourRing": {
                    "CopyFrom": "520 523 524",
                    "ActionsOnEquip": [
                        "AddBuff 23"
                    ],
                    "ActionsOnUnequip": [
                        "RemoveBuff 23"
                    ],
                    "BuffAttributes": {
                        "Speed": 5
                    }
                }
            }
        }
    ]
}
```

# Hats, boots, shirts, pants

## HatExtensionData

Hat extension data is located in `Mods/WhyBother11.CombatExtended/HatExtensionData`. This is a dictionary with key being
existing *unqualified* hat ID and value being data model described below. They are used to extend hats. This data model
extends `WearableExtensionData` and thus contains all of its values.

| Field           | Type      | Description                                                                                          |
|-----------------|-----------|------------------------------------------------------------------------------------------------------|
| *common fields* | *various* | *(Optional)* See `WearableExtensionData` data model for generic fields supported by this data model. |

## BootsExtensionData

Boots extension data is located in `Mods/WhyBother11.CombatExtended/BootsExtensionData`. This is a dictionary with key being
existing *unqualified* boots ID and value being data model described below. They are used to extend boots. This data model
extends `WearableExtensionData` and thus contains all of its values.

| Field           | Type      | Description                                                                                          |
|-----------------|-----------|------------------------------------------------------------------------------------------------------|
| *common fields* | *various* | *(Optional)* See `WearableExtensionData` data model for generic fields supported by this data model. |

## ShirtExtensionData

Shirt extension data is located in `Mods/WhyBother11.CombatExtended/ShirtExtensionData`. This is a dictionary with key being
existing *unqualified* shirt ID and value being data model described below. They are used to extend shirts. This data model
extends `WearableExtensionData` and thus contains all of its values.

| Field           | Type      | Description                                                                                          |
|-----------------|-----------|------------------------------------------------------------------------------------------------------|
| *common fields* | *various* | *(Optional)* See `WearableExtensionData` data model for generic fields supported by this data model. |

## PantsExtensionData

Pants extension data is located in `Mods/WhyBother11.CombatExtended/PantsExtensionData`. This is a dictionary with key being
existing *unqualified* pants ID and value being data model described below. They are used to extend pants. This data model
extends `WearableExtensionData` and thus contains all of its values.

| Field           | Type      | Description                                                                                          |
|-----------------|-----------|------------------------------------------------------------------------------------------------------|
| *common fields* | *various* | *(Optional)* See `WearableExtensionData` data model for generic fields supported by this data model. |


# Triggers, trigger actions, GSQs, tokenizables stuff

## Game state queries

Required arguments are surrounded with `<>`, while optional with `[]`. If optional argument has `*` after it, it is optional
only under certain conditions. If argument has `+` after it, then it can be added multiple times, and if argument is required,
it should be present at least one time. `int` type arguments are prefixed with `#`, `float` with `%`, `bool` with `?`.
Every game state query can be alternatively prefixed with `WB11.CE_` instead of `WhyBother11.CombatExtended_`.

### `WhyBother11.CombatExtended_HAS_EQUIPPED`

Format: `WhyBother11.CombatExtended_HAS_EQUIPPED <ItemId>+`

Used to check if player has currently equipped items. Those items include equipped tools, hats, shirts, boots and rings.
`ItemId` corresponds to multiple possible *qualified* item IDs to check against. Query returns `true` if player has any
equipped item with qualified ID equal to one of `ItemId`, `false` otherwise.

### `WhyBother11.CombatExtended_HAS_EFFECT_OF_RING`

Format: `WhyBother11.CombatExtended_HAS_EFFECT_OF_RING <RingId>+`

Used to check if one of player's equipped rings has effect of given ring. `RindId` corresponds to multiple possible
*unqualified* ring IDs to check against. Query returns `true` if any of equipped rings has effect of one of `RingId`, `false`
otherwise.
