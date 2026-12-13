# Tokenizable strings

The mod adds some tokenizable strings to substitute in values, that can also be used in trigger actions, game state queries.
They are not parsed by default by them, so use `WhyBother11.CombatExtended_ParseTokenizables` trigger action or
`WhyBother11.CombatExtended_PARSE_TOKENIZABLES` game state query.

Some tokenizable strings can be used only in certain contexts. If they are, their documentation will mention that.

# Triggers, trigger actions, GSQs, tokenizables stuff

## Trigger actions

Required arguments are surrounded with `<>`, while optional with `[]`. If optional argument has `*` after it, it is optional
only under certain conditions. If argument has `+` after it, then it can be added multiple times, and if argument is required,
it should be present at least one time. `int` type arguments are prefixed with `#`, `float` with `%`, `bool` with `?`.

### `WhyBother11.CombatExtended_ParseTokenizables`

Format: `WhyBother11.CombatExtended_ParseTokenizables <Action>`

Used to parse tokenizable strings if they are used in `Action`. `Action` is the trigger action, inside which tokenizable 
strings should be parsed. This action passes its context to `Action` (that is, if used in `Monster context` any `Action` 
will receive `Monster context` as well).

## Game state queries

Required arguments are surrounded with `<>`, while optional with `[]`. If optional argument has `*` after it, it is optional
only under certain conditions. If argument has `+` after it, then it can be added multiple times, and if argument is required,
it should be present at least one time. `int` type arguments are prefixed with `#`, `float` with `%`, `bool` with `?`.

### `WhyBother11.CombatExtended_PARSE_TOKENIZABLES`

Format: `WhyBother11.CombatExtended_PARSE_TOKENIZABLES <GameStateQuery>`

Used to parse tokenizable strings if they are used in `GameStateQuery`. `GameStateQuery` is the game state query, inside 
which tokenizable strings should be parsed. This game state query passes its context to `GameStateQuery` (that is, if used 
in `Monster context` any `GameStateQuery` will receive `Monster context` as well). Query returns `true` if `GameStateQuery` 
is evaluated to `true`, `false` otherwise.

## Tokenizable strings

Required arguments are surrounded with `<>`, while optional with `[]`. If optional argument has `*` after it, it is optional
only under certain conditions. If argument has `+` after it, then it can be added multiple times, and if argument is required,
it should be present at least one time. `int` type arguments are prefixed with `#`, `float` with `%`, `bool` with `?`.
Every tokenizable string can be alternatively prefixed with `WB11.CE_` instead of `WhyBother11.CombatExtended_`.

### `WhyBother11.CombatExtended_Eval`

Format: `WhyBother11.CombatExtended_Eval <%InitialValue> [<Operation> <%Value>]+`

Used to perform mathematical operations. `InitialValue` is the initial value. The operations are always applied sequentially.
If non-sequential order of operations is needed, you can use `WhyBother11.CombatExtended_Eval` inside of another
`WhyBother11.CombatExtended_Eval`, so the inner tokenizable string will be evaluated first, which will constitute for
parenthesis-like behaviour. `Operation` can be one of:

- `Add`, which will add `Value` to the current query value.
- `Sub`, which will subtract `Value` from the current query value.
- `Mult`, which will multiply current query value by `Value`.
- `Div`, which will divide current query value by `Value`.
- `Pow`, which will raise current query value to a power of `Value`.

This context token will substitute in the evaluation result.

### `WhyBother11.CombatExtended_EvalInt`

Format: `WhyBother11.CombatExtended_EvalInt <%InitialValue> [<Operation> <%Value>]+`

The same as `WhyBother11.CombatExtended_Eval`, but the result will also be cast to integer type.

### `WhyBother11.CombatExtended_Int`

Format: `WhyBother11.CombatExtended_Int <%Value>`

This tokenizable string will substitute in `Value`, cast to the integer type.

### `WhyBother11.CombatExtended_Max`

Format: `WhyBother11.CombatExtended_Max <%Value1> <%Value2>`

This tokenizable string will substitute in the maximum value between `Value1` and `Value2`.

### `WhyBother11.CombatExtended_Min`

Format: `WhyBother11.CombatExtended_Min <%Value1> <%Value2>`

This context token will substitute in the minimum value between `Value1` and `Value2`.

### `WhyBother11.CombatExtended_Clamp`

Format: `WhyBother11.CombatExtended_Clamp <%Value> <%Min> <%Max>`

This context token will substitute in `Value` if it is between `Min` and `Max`, `Min` if `Value` is lower than `Min`, and
`Max` if `Value` is higher than `Max`.
