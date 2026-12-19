# Sorting with Alchemy.Transform

Use the `arr` (or `arrange`) function to sort collections.

The `/sort` parameter sorts collections **in‑place** on a deep‑cloned copy. Input must implement `IList` (e.g., arrays, `List<T>`, `ArrayList`).

> **Note:** All algorithm keys are **case‑insensitive** – `isd`, `ISD`, `IsD` all work.  

## DSL Syntax

```
arr /sort:algorithm
```

Where `algorithm` is one of the supported algorithm keys listed below (ascending or descending).

## Supported Algorithms

| Algorithm | Ascending Keys | Descending Keys |
|-----------|----------------|------------------|
| Insertion Sort | `is`, `insertion`, `insertionsort` | `isd`, `insertiondesc`, `insertionsortdescending` |
| Array.Sort (built‑in) | `as`, `array`, `arraysort` | `asd`, `arraydesc`, `arraysortdescending` |
| LINQ Sort | `ls`, `linq`, `linqsort` | `lsd`, `linqdesc`, `linqsortdescending` |

## Alias Naming Conventions

The built-in algorithms provide multiple pre-registered aliases following consistent naming patterns:

| Derivation Method | Description | Example (`InsertionSort`) |
|-------------------|-------------|---------------------------|
| **Acronym** | Takes the uppercase letters from the full name. | `InsertionSort` → `IS` |
| **First Word** | Uses the first word of the algorithm name. | `InsertionSort` → `insertion` |
| **Full Name** | The entire algorithm name, case-insensitive. | `insertionsort` |

Each algorithm has its own pre-registered descending aliases (see the table above) — there is no automatic suffixing, so strings such as `insertiond` or `isdesc` are **not** recognised. For example: `isd`, `insertiondesc`, or `insertionsortdescending`.

> 💡 **Tip:** When in doubt, the full name (e.g., `insertionsort`) is always a safe choice and works identically to the abbreviations.

## Examples

### Ascending insertion sort

```csharp
using SeanOne.Alchemy;

var numbers = new List<int> { 5, 2, 8, 1 };
Alchemy.Transform(numbers, "arr /sort:is");
// Result list: [1, 2, 5, 8]
```

### Descending array sort

```csharp
using SeanOne.Alchemy;

int[] array = { 9, 3, 7, 2 };
Alchemy.Transform(array, "arr /sort:asd");
// Result: [9, 7, 3, 2]
```

### LINQ sort ascending

```csharp
using SeanOne.Alchemy;

var list = new ArrayList { 3, 1, 4, 1, 5 };
Alchemy.Transform(list, "arr /sort:ls");
// Result: [1, 1, 3, 4, 5]
```

## Important Notes

- Sorting is performed on a **deep clone** of the input collection; the original object is unchanged.
- The collection must be modifiable (non‑readonly) and implement `IList`.
- Elements must be mutually comparable (implement `IComparable`), otherwise an exception is thrown.
- For performance, `Array.Sort` (O(n log n)) is generally fastest; Insertion sort (O(n²)) is suitable for small collections.

If you need a different order, use multi‑instruction array (see [DSLSyntax.md](../DSLSyntax.md#multi‑instruction-execution)).

## Error Cases

- Using `/sort` on a non‑`IList` → `ArgumentException`.
- Unknown algorithm key → `ArgumentException`.
- Elements not comparable → `ArgumentException` (`At least one object must implement IComparable.`) for insertion sort, or `InvalidOperationException` (`Failed to compare two elements in the array.`) for Array.Sort / LINQ sort.
- See [ErrorHandling.md](../ErrorHandling.md) for details.
