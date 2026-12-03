# CombatExtended

CombatExtended is a framework mod for all things related to the combat, be it directly or indirectly (or very indirectly).
This mod features and allows other mod authors to define them with Content Patcher or C#, they are described below. If you
are mod author and have ideas you'd like to be implemented, don't hesitate to contact me on Nexus or SDV Discord (@Pivaseek)
and I'd see what I can do. If you do use the framework, be sure to report any bugs and errors as well, or ask questions
regarding how things work if you are unsure.

## Features

- [Abilities](https://github.com/WhyBother11/CombatExtended/blob/master/docs/abilities.md) with different actions tied to
weapons or player, that have cooldowns and can be triggered by player. As well as hotbar to trigger and display their icons
and replated information.
- [Action points](https://github.com/WhyBother11/CombatExtended/blob/master/docs/action-points.md), used for arbitrary
spending on different actions and that can be replenished overtime or manually. As well as widget to display icons and
display their icons and related information.
- [Weapon extensions](https://github.com/WhyBother11/CombatExtended/blob/master/docs/weapon-extensions.md), which allow
weapons to have different abilities, action points, effects, extra stats added by the mod, as well as weapon states that
allow to override weapon stats.
- [Damage types](https://github.com/WhyBother11/CombatExtended/blob/master/docs/damage.md#damage-types) besides vanilla one
(which is considered physical by the framework), that can have different damage colours and will be modified by monster's
resistances (more on that later).
- [Damage modifiers](https://github.com/WhyBother11/CombatExtended/blob/master/docs/damage.md#damage-modifiers) that allow
to modify vanilla's damage formula based on the GSQ conditions.
- [Buff extensions](https://github.com/WhyBother11/CombatExtended/blob/master/docs/buff-extensions.md) that extend vanilla
buffs, allowing them to be stackable, have attributes be affected by stacks or with time, as well as multiple extra buff
attributes.
- [Wearable extensions](https://github.com/WhyBother11/CombatExtended/blob/master/docs/wearable-extensions.md) that allow
rings, hats, boots, shirts and pants to have different effects and buff attributes, including extra ones added by framework.
- [Ranges](https://github.com/WhyBother11/CombatExtended/blob/master/docs/ranges.md) that are used by multiple of added
mechanics and allow to define area of effects for those mechanics.
- [Projectiles](https://github.com/WhyBother11/CombatExtended/blob/master/docs/projectiles.md) that allow to launch projectiles
that can have different effects.
- [Monster extensions](https://github.com/WhyBother11/CombatExtended/blob/master/docs/monster-extensions.md) that add tags
to monster for better categorisation and allow to define extra stats for monsters. As well as menu to view all monster's
stats, including added by the framework, and resistances with tags.
- [Damage resistances](https://github.com/WhyBother11/CombatExtended/blob/master/docs/monster-extensions.md#resistancedata)
that allow to modify damage with specific type that was received by the monster. 
- [Monster buffs](https://github.com/WhyBother11/CombatExtended/blob/master/docs/monster-extensions.md) that allow to alter
monster's stats and have different effects, triggered on different actions, such as application, with time, and more. Monster
buffs are applied manually by player or other mechanics.
- [Monster statuses](https://github.com/WhyBother11/CombatExtended/blob/master/docs/monster-statuses.md) which are similar
to monster buffs, but are applied passively based on GSQ conditions or some other added by framework mechanics.
- [Different effects](https://github.com/WhyBother11/CombatExtended/blob/master/docs/effects.md) that can, too, have gameplay
effects or just used in conjunction with other mechanics for better visualisation.
- Various triggers, trigger actions and game state queries to be used with aforementioned mechanics and explained on linked
documentation pages, as well as [miscellaneous ones](https://github.com/WhyBother11/CombatExtended/blob/master/docs/miscellaneous.md).

## Configuration

- `NoImmunities` (`Disable Damage Immunitie` in GMCM): if enabled, monsters will never be immune to any type of damage.
- `HotbarKey` (`Ability Hotbar Keys` in GMCM): the button(s) to interact with ability hotbar. While pressed will also highlight
range of any selected ability if it is defined.
- `HotbarNextKey` (`Next Hotbar Keys` in GMCM): the button(s) to select next ability in the ability hotbar. Will be handled only 
if one of `Ability Hotbar Keys` is also pressed.
- `UseAbilityKey` (`Use Ability Keys` in GMCM): the button(s) to trigger currently selected ability, if any.
- `ShowMonsterInfoMenuKey` (`Show Monster Info Menu` in GMCM): the button(s) to show menu with detailed information on 
monster stats, resistances and tags.

## For mod authors

There are a couple of things that need to be brought up if you want to use the framework.

### Contexts

Some game state queries and trigger actions added by the mod can be used only in certain scenarios or may be used differently
depending on whether they were used in certain scenarios. For ease of use and understanding such scenarios are referenced
as `contexts` in the documentation. If added by the framework trigger provides any context or any fields receives any context,
it will be mentioned in their documentation.

For example, game state query `WhyBother11.CombatExtended_MONSTER_HAS_TAG` can be referenced only in a `Monster context`,
which provides necessary information to handle this query.

The existing contexts are:

- `Monster context`;
- `Monster buff context`;
- `Projectile context`;
- `Ability context`;
- `Damage context`.