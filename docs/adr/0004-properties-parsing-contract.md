# ADR 0004: Parse ObjectData.properties through a single contract

- Status: Accepted
- Date: 2026-12-06

## Context

`ObjectData.properties` is a schemaless `string[]` whose elements are expected to look like `<param_name> = <param_value>`. `FillableProperties` and `LadderProperties` each carried a byte-identical parser: split at the first `=`, apply `.Trim().ToLower()` to both the key and the value, then hand the result to Newtonsoft to bind onto a type annotated with `[JsonProperty]`.

That duplication produced three confirmed defects:

- When an element contains no `=`, `arg.Substring(0, -1)` throws `ArgumentOutOfRangeException`. The Level Framework has no `try/catch` on this path, so the exception escapes into Unity's level-load sequence.
- Unconditional `.ToLower()` on the value destroys values that later need to act as identifiers or otherwise stay case-sensitive.
- `.ToLower()` is also culture-sensitive: with `CurrentCulture` set to `tr-TR`, `y_boundary = Inner` folds to `ınner` and throws `JsonSerializationException`.

Meanwhile `ObjectCreator` and `IModifier` come from read-only vendored source, and `IModifier.Apply` takes exactly `(GameObject, ObjectData)`, so no marker can be placed on `ObjectCreator` and no parsing has anywhere to be inserted.

## Decision

**Separate parsing from business decisions, in two stages.** Stage one only splits text and yields ordered key/value pairs plus diagnostics; it knows nothing about types. Stage two binds that set onto a type `T`, yielding a typed value plus diagnostics. Neither stage throws; every problem is returned as diagnostic data.

**Type knowledge comes only from `T`.** The target type already declares each key and its field type through `[JsonProperty("...")]`, and reflection recovers the full schema. No explicit schema parameter such as `Dictionary<string, Type>` is introduced, so the same information is not stored twice and cannot drift.

**Keys keep their original text and match case-insensitively; values are never case-converted.** A key is preserved exactly as the author wrote it and matched ignoring case, so `top` and `TOP` are the same key. A value is only trimmed, never rewritten, so case-sensitive uses are no longer corrupted and the culture-sensitive `ToLower()` disappears entirely.

**A marker plus a registration-time decorator guarantees that parsing happens.** A marker interface is implemented by modifiers that adopt this contract. The registration path recognises the marker while constructing the `ObjectCreator`, wraps the modifier in a decorator, and the decorator runs stage one and hands the result onward. The marker is therefore an executable promise rather than a decorative label, and unmarked creators never take this path at all.

**The decorator and the binder only report; they never destroy objects and never make business decisions.** The parsing layer produces diagnostics and nothing else; whether to log them, and whether to abandon the object, belongs to the consumer.

## Consequences

Behaviour on valid input is unchanged. The only intended change is that the culture-sensitive case conversion is gone. Both `Parse` methods degrade into thin wrappers, leaving a single flat scalar key/value parser in the repository.

Unknown keys move from silently ignored to warned-then-ignored. This is a new observable behaviour, and it costs one known-key set per consuming type - obtainable by reflecting `[JsonProperty]`, so nothing has to be maintained by hand.

`BloodPlatformGraph` uses a different grammar (a declaration list with semicolon-separated fields and bracketed vectors, which already guards `equals < 0`) and is not folded into this contract. "A single parser" therefore means a single **flat scalar key/value** parser, not a single `IndexOf('=')` in the repository.

To honour "never throws", the binding stage must catch `JsonException` rather than `JsonSerializationException`: an unparsable number throws `JsonReaderException`, which is a sibling of `JsonSerializationException` rather than a subclass, so catching the latter alone still lets the exception escape.
