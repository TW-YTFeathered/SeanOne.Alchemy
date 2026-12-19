# Basic Formatting

Use the `basic` function for formatting any object without iterating over its elements. For collections, this applies formatting to the collection object as a whole, not to individual items.

## DSL Syntax

```text
basic /param:value /param2:value ...
```

You can omit the function name – `basic` is assumed when the instruction starts with a parameter (e.g., `/tostring:F2`).

## Supported Parameters

| Parameter | Example | Description |
|-----------|---------|-------------|
| `/tostring` | `/tostring:F2` | Format string for `IFormattable` types (e.g., `double.ToString("F2")`). |
| `/begin` | `/begin:[` | String inserted **immediately before the formatted value** (after `prefix`). |
| `/end` | `/end:]` | String inserted **immediately after the formatted value** (before `suffix`). |
| `/prefix` | `/prefix:"Result: "` | String added at the very beginning of the final output. |
| `/suffix` | `/suffix:"."` | String added at the very end of the final output. |

**Order of application:**

```
prefix + begin + (formatted value) + end + suffix
```

> The same order applies to `fe` (collections/dictionaries), where `begin` and `end` are applied to each element/entry.

> ℹ️ `/tostring` uses the current culture: `de-DE` → `1.5` with `F2` gives `1,50`. See [FAQ](../FAQ.md#culture-and-globalization).

## Examples

```csharp
using SeanOne.Alchemy;

// Format a number with two decimal places
Alchemy.Format(5, "/tostring:F2");
// Returns: "5.00"

// Add prefix and suffix
Alchemy.Format(5, "/tostring:F2 /prefix:\"Value: \" /suffix:\" units\"");
// Returns: "Value: 5.00 units"

// Using begin and end
Alchemy.Format(5, "/tostring:F2 /begin:[ /end:]");
// Returns: "[5.00]"

// Combine all
Alchemy.Format(5, "/tostring:F2 /prefix:\"Result: \" /begin:( /end:) /suffix:!");
// Returns: "Result: (5.00)!"
```

## Fluent API Equivalent

```csharp
using SeanOne.Alchemy;
using SeanOne.Alchemy.Builder;

string output = AlchemyBuilder.SelectBasic()
    .WithToString("F2")
    .WithPrefix("Value: ")
    .WithSuffix(" units")
    .Execute(5)
    .GetString();
// output == "Value: 5.00 units"
```

## Error Cases

- Using `/tostring` on a type that does **not** implement `IFormattable` (e.g., `string`) → `ArgumentException`.
- Unknown parameter name → `ArgumentException`.
- See [ErrorHandling.md](../ErrorHandling.md) for details.
