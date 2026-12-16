# Changelog

## 0.10.0 (1.0.0 ???)

### Added

- `WhyBother11.CombatExtended_ParseTokenizables` trigger action and `WhyBother11.CombatExtended_PARSE_TOKENIZABLES`
game state query to parse tokenizable strings.
- `WhyBother11.CombatExtended_Eval`, `WhyBother11.CombatExtended_EvalInt`, `WhyBother11.CombatExtended_Int`, `WhyBother11.CombatExtended_Max`,
`WhyBother11.CombatExtended_Min`, `WhyBother11.CombatExtended_DamageResult`, `WhyBother11.CombatExtended_DamageByType`,
`WhyBother11.CombatExtended_MonsterStat`, `WhyBother11.CombatExtended_MonsterBuffStacks`, `WhyBother11.CombatExtended_BuffStacks`
and `WhyBother11.CombatExtended_ActionPoints` tokenizable strings.
- `WhyBother11.CombatExtended_DAMAGE_BY_TYPE` game state query to check dealt damage by damage type.
- `WhyBother11.CombatExtended_HAS_EFFECT_OF_RING` game state query to check if player rings have effect of certain rings.
- `WhyBother11.CombatExtended_MONSTER_RESISTANCE` game state query to check monster's damage resistances.
- `Description` field to `DamageTypeData`.
- `Mods/WhyBother11.CombatExtended/Keywords` data asset for keywords and their descriptions, as well as their display with tooltips.
- `Toggleable` type of `AbilityData`, as well as `WhyBother11.CombatExtended_ABILITY_ENABLED` to check their enabled status.
- `DoAnimationEverySec`, `TemporaryAnimatedSprites`, `AnimationTemporaryAnimatedSprites` fields to `BuffExtensionData` to
display TASes like for monster buffs.

### Changed

- `MinValue` and `MaxValue` fields in `DamageModifierData` now support context tokens and tokenizable strings.
- Made `DisplayName` and `Description` in `AbilityData`, `ActionPointData`, `MonsterBuffData`, `MonsterStatusData`,
`DamageTypeData` tokenizable.
- Renamed `DoEffectEverySec` and `Effects` fields in `MonsterBuffData` to `DoTriggerEverySec` and `TriggerAttributes`
respectively, `EffectsPerStack` to `TriggerAttributesPerStack` in `MonsterBuffStackableData`, `DoEffectEverySec` and `Effects` 
fields in `MonsterStatusData` to `DoTriggerEverySec` and `TriggerAttributes` respectively. As well as renamed trigger
`WhyBother11.CombatExtended_MonsterBuffEffectTriggered` to `WhyBother11.CombatExtended_MonsterBuffTriggered`.
- Renamed following fields in `AbilityData`: `TriggerActionCondition` to `UseActionCondition`, `ActionsOnTrigger` to `ActionsOnUse`.
Renamed following fields in `AbilityContinousData`: `EffectActionCondition` to `TriggerActionCondition`, `ActionsOnEffect`
to `ActionsOnTrigger`, `DoEffectEverySec` to `DoTriggerEverySec`. As well as renamed triggers `WhyBother11.CombatExtended_AbilityTriggered`
and `WhyBother11.CombatExtended_AbilityEffectTriggered` to `WhyBother11.CombatExtended_AbilityUsed` and 
`WhyBother11.CombatExtended_AbilityTriggered` respectively.
- Renamed `WhyBother11.CombatExtended_AddWeaponAbility` and `WhyBother11.CombatExtended_RemoveWeaponAbility` to `WhyBother11.CombatExtended_AddAbility`
and `WhyBother11.CombatExtended_RemoveAbility` respectively, made `WeaponId` optional.

### Fixed

- Incorrect placement of dodge debris and made them not spawn multiple time per one dodge.

## 0.9.0

### Added

- Links effects can now have effect on linked monsters and when they touch the link. Specified by `TriggerEffectData` field
in `LinkEffectData`.
- `HitMissRate` extra stat for monsters for chance of their attack to miss.
- `RangeTileData_Circle` data model to specify building circles for range builder.
- `SpecialExtensionData` data model and `SpecialExtension` field to `WeaponExtensionData` for weapon's special attack.
- `WhyBother11.CombatExtended_SpecialUsed` and `WhyBother11.CombatExtended_Parried` triggers raised when weapon special 
attack is used and sword parry special is successfully performed, respectively.
- `WhyBother11.CombatExtended_UnlinkMonster` trigger action to remove link effect between player and monster.
- `MonsterInfoMenu` for UI element with detailed info on monster stats, including added by the mod, its resistances and tags.
- `Mods/WhyBother11.CombatExtended/RingExtensionData`, `Mods/WhyBother11.CombatExtended/HatExtensionData`, `Mods/WhyBother11.CombatExtended/BootsExtensionData`,
`Mods/WhyBother11.CombatExtended/ShirtExtensionData`, `Mods/WhyBother11.CombatExtended/PantsExtensionData` data assets
to extend wearables, as well as `WhyBother11.CombatExtended_HAS_EQUIPPED` game state query to check player's equipped items.
- `WhyBother11.CombatExtended_RepeatAction` trigger action to execute repeatable actions, and `WhyBother11.CombatExtended_StopRepeatAction`
to stop them.
- `Attack` field to `MonsterBuffData` and `MonsterStatusData` to reduce monster's damage.
- `WhyBother11.CombatExtended_MONSTER_STAT` game state query to check monster stats.

### Changed

- Adjusted range circle calculation to not include stray extremum points and be like in vanilla circle ranges (e.g.,
scarecrow ranges).
- `Radius` field in `RangeTileData` to `Circles`, specifying list of range circles.
- `StunTime` field in `MonsterBuffAttributesData` to be time in seconds.
- Renamed following triggers: `WhyBother11.CombatExtended_MonsterBuffContinuousEffect` to `WhyBother11.CombatExtended_MonsterBuffEffectTriggered`,
`WhyBother11.CombatExtended_ProjectileMonsterHit` to `WhyBother11.CombatExtended_ProjectileHitMonster`.
- `LinkEffectId` argument in `WhyBother11.CombatExtended_LinkMonster` trigger action no longer accepts `_none` value to remove link.
- Moved non-default ability type fields into separate classes.
- Renamed `ArmourClass` to `ArmorClass` in data models where applicable for consistency (still hate armor class but alas).
- Removed `WhyBother11.CombatExtended_MONSTER_HEALTH` and `WhyBother11.CombatExtended_MONSTER_STUN_TIME` game state queries 
in favour of `WhyBother11.CombatExtended_MONSTER_STAT` GSQ.

### Fixed

- Stackable monster buffs behaving very incorrectly.
- Resistances not applied to monsters.

## 0.8.0

### Added

- Sequences of trigger actions that are executed one after another and that take into account the continuous actions (that
is, animations and other type that can not be just executed on one tick). As well as `WhyBother11.CombatExtended_Sequence` 
trigger action to launch such sequences.
- `WhyBother11.CombatExtended_DelayedAction` for delayed trigger actions that allow them to receive the same context.
- `WhyBother11.CombatExtended_SetMoving` to toggle whether player should move.
- `Mods/WhyBother11.CombatExtended/LinkEffects` data asset for creating link effects between players and different targets.
- `LinkEffect` and `DestroyOnWarp` fields into `ProjectileData`.

### Fixed

- Monster's armour class not correctly applied.

### Changed

- `WhyBother11.CombatExtended_LaunchProjectile` arguments to include rotation.

### Removed

- `Rotation` field from `ProjectileData`.

## 0.7.0

### Added

- Mouse wheel support for ability hotbar, as well as next ability keybinds to select next ability.
- `WhyBother11.CombatExtended_AbilityEffectTriggered` trigger for `Continuous` ability effects.
- `ExtraWeight` stat for monsters.
- `WhyBother11.CombatExtended_DragMonster` trigger action to pull monsters in some direction.
- `Mods/WhyBother11.CombatExtended/MonsterStatuses` data asset to define monster statuses applied passively based on conditions
and by other mod systems.
- `DoEffectEverySec` and `ActionsOnEffect` fields for `BuffExtensionData` for player buffs to have timed effects akin to
monster buffs.
- Trigger related fields to `AbilityData` as alternative to ability related triggers for less text-heavy ability effects 
and related trigger actions.

### Changed

- `MonsterBuffData` and `CombatTemporaryAnimatedSpriteData` fields.
- `Max` argument in trigger actions `WhyBother11.CombatExtended_AddPlayerHealth` and `WhyBother11.CombatExtended_DamageMonster`
is now optional.

## 0.6.1

### Added

- `Angle` field into `AbilityData` for `Throw` type.

### Changed

- `WhyBother11.CombatExtended_DamageMonster` trigger action's arguments.
- Extracted launching projectile towards closest monster from trigger action `WhyBother11.CombatExtended_LaunchProjectile`
into new trigger action `WhyBother11.CombatExtended_LaunchProjectileMonsterClosest`.
- `WhyBother11.CombatExtended_DAMAGE_IS_CRIT` and `WhyBother11.CombatExtended_DAMAGE_RESULT` GSQ's arguments.

### Removed

- `WhyBother.CombatExtended_AlterResistance` trigger action.

## 0.6.0

### Added

- `Mods/WhyBother11.CombatExtended/DamageModifiers` data asset to define damage modifiers used on various stages of damage calculation.
- `Id` field to `DamageTypeWeaponExtensionData`, `RangeTileData`, `RangeTileData_Rectangle`, `RangeTileData_Line` and 
`RangeTileData_CursorLine` so they may be targetable by CP.

### Changed
- Default colours for damage types.

### Removed

- `Id` field from `ProjectileData`.

## 0.5.0

### Added

- `Mods/WhyBother11.CombatExtended/Abilities` data asset for ability data, defining its type (`Default`, `Continuous` for abilities 
with duration and `Throw` for abilities to throw items), cooldown and more, as well as various related triggers, trigger
actions and game state queries.
- `AbilityHotbar` UI element to display abilities and interact with them.
- `Mods/WhyBother11.CombatExtended/ActionPoints` data asset for action point data, as well as various related trigger actions
and game state queries.
- `ActionPointIcons` UI element to display action points.
- `Mods/WhyBother11.CombatExtended/BuffExtensionDataAsset` data asset to extend buffs with added buff stats (`ArmourClass` for 
player dodge chance, `FlatCriticalChance` for critical chance added on top of used in calculations, `FlatCriticalMultiplier`
for critical multiplier added on top of used in calculations) and being stackable. As well as various related triggers, 
trigger actions and game state queries.
- `Mods/WhyBother11.CombatExtended/TemporaryAnimatedSprites` data asset for defining temporary animated sprites.
- `Mods/WhyBother11.CombatExtended/DamageTypes` data asset for different damage types, also containing default ones.
- `Mods/WhyBother11.CombatExtended/MonsterBuffs` data asset for monster buff data, defining its type (`Default`, `Stackable` 
for buffs with stacks), stats added to the monster while buff is active, including added stats. As well as various related
triggers, trigger actions and game state queries.
- `Mods/WhyBother11.CombatExtended/MonsterExtensionData` data asset to extend monsters with tags and added monster stats (`ArmourClass`
for monster miss chance), as well as various related triggers and game state queries.
- `Mods/WhyBother11.CombatExtended/Projectiles` data asset for custom monster hitting projectiles, as well as various related
triggers, trigger actions and game state queries.
- `Mods/WhyBother11.CombatExtended/Ranges` data asset for defining ranges used primarily with added actions that specify its
effect range.
- `Mods/WhyBother11.CombatExtended/Tags` data asset for assigning monsters different tags, also containing default ones.
- `Mods/WhyBother11.CombatExtended/WeaponExtensionData` data asset to extend weapons with added systems (tied to weapon abilities
and action points) and different states, as well as various related trigger actions and game state queries.
- Various triggers, trigger actions and game state queries related to dealing damage to monsters.
- Various events for use with C#, related to weapon changing and damage dealing.
- Possible other thing I forgot to mention.