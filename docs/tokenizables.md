# Tokenizable strings

The mod adds some tokenizable strings to substitute in values that are not dependent on any context, that can also be used
in trigger actions, game state queries. They are not parsed by default by them, so use `WhyBother11.CombatExtended_ResolveTokenizables`
trigger action or `WhyBother11.CombatExtended_RESOLVE_TOKENIZABLES` game state query.

# Context tokens

Context tokens are similar to tokenizable strings, except they may require context to be used. To use them, you should surround
them with `<>` symbols. For example, to you can use context token in a trigger action added with Context Patcher as such:

`WhyBother11.CombatExtended_ResolveTokenizables "WhyBother11.CombatExtended_DamageMonster Ice <DamageResult>"`.

`DamageResult` here is a context token, while trigger action `WhyBother11.CombatExtended_ResolveTokenizables` is used to
resolve context token, as they are not resolved by default in trigger actions and game state queries. However, fields in
some data models can resolve context tokens, if they do their description will state that.

# Triggers, trigger actions, GSQs stuff

## Trigger actions

Required arguments are surrounded with `<>`, while optional with `[]`. If optional argument has `*` after it, it is optional
only under certain conditions. If argument has `+` after it, then it can be added multiple times, and if argument is required,
it should be present at least one time. `int` type arguments are prefixed with `#`, `float` with `%`, `bool` with `?`.

### `WhyBother11.CombatExtended_ResolveTokenizables`

Format: `WhyBother11.CombatExtended_ResolveTokenizables <Action>`

Used to resolve context tokens and tokenizable strings if they are used in `Action`. `Action` is the trigger action, inside
which context tokens and tokenizable strings should be resolved. This action passes its context to `Action` (that is, if 
used in `Monster context` any `Action` will receive `Monster context` as well).

## Game state queries

Required arguments are surrounded with `<>`, while optional with `[]`. If optional argument has `*` after it, it is optional
only under certain conditions. If argument has `+` after it, then it can be added multiple times, and if argument is required,
it should be present at least one time. `int` type arguments are prefixed with `#`, `float` with `%`, `bool` with `?`.

### `WhyBother11.CombatExtended_RESOLVE_TOKENIZABLES`

Format: `WhyBother11.CombatExtended_RESOLVE_TOKENIZABLES <GameStateQuery>`

Used to resolve context tokens and tokenizable strings if they are used in `GameStateQuery`. `GameStateQuery` is the
game state query, inside which context tokens and tokenizable strings should be resolved. This game state query passes its
context to `GameStateQuery` (that is, if used in `Monster context` any `GameStateQuery` will receive `Monster context` as 
well). Query returns `true` if `GameStateQuery` is evaluated to `true`, `false` otherwise.

## Context tokens

Required arguments are surrounded with `<>`, while optional with `[]`. If optional argument has `*` after it, it is optional
only under certain conditions. If argument has `+` after it, then it can be added multiple times, and if argument is required,
it should be present at least one time. `int` type arguments are prefixed with `#`, `float` with `%`, `bool` with `?`.

### `Query`

Format `Query <InitialValue> [<Operation> <%Value>]+`

Used to perform mathematical operations. `InitialValue` is the initial value for query value. The operations are always
applied sequentially. If you need non-sequential order of operations, you can use `Query` inside of another `Query`, so 
the inner query will be evaluated first which will constitute for parenthesis-like behaviour. `Operation` can be one of:

- `Add`, which will add `Value` to the current query value.
- `Sub`, which will subtract `Value` from the current query value.
- `Mult`, which will multiply current query value by `Value`.
- `Div`, which will divide current query value by `Value`.
- `Pow`, which will raise current query value to a power of `Value`.

This context token will substitute in the query result.

### `Int`

Format: `Int <%Value>`

Used to cast `Value` to `Int` type. This context token will substitute in the cast to integer `Value`.

### `Max`

Format: `Max <%Value1> <%Value2>`

Used to choose maximum value between `Value1` and `Value2`. This context token will substitute in the maximum value between
the arguments.

### `Min`

Format: `Min <%Value1> <%Value2>`

Used to choose minimum value between `Value1` and `Value2`. This context token will substitute in the minimum value between
the arguments.
