# AlchemyFormatter Unified Entry Point (Deprecated)

## Reasons for Deprecation

| Issue                  | Description                                                        | Impact                                              |
|------------------------|--------------------------------------------------------------------|-----------------------------------------------------|
| **Scattered Entry Points** | Multiple classes (`AlchemyConverter`, `AlchemyFormatter`, etc.) served as separate entry points | Users had to remember which class contained which method |
| **Poor Discoverability**   | IntelliSense required knowing the correct class name before accessing methods | Typing `Alchemy.` did not reveal all available operations |
| **Namespace Pollution**    | Each operation type lived in its own class, increasing cognitive load | More classes to understand for new users              |

## Design Goal: Single Entry Point

All operations are consolidated into the `Alchemy` class. Formatting and transformation share the same DSL, so users only need to remember one entry point:

| API | Purpose |
|-----|---------|
| `Alchemy.Format` / `FormatAsync` | Object → formatted `string` |
| `Alchemy.Transform` / `TransformAsync` | Object → `AlchemyResult`; also accepts formatting directives (`basic`, `fe`, `foreach`) |

```csharp
// Before
string text = AlchemyFormatter.Format(obj, "basic /prefix:'['");
AlchemyResult converted = AlchemyConverter.Convert(obj, "cnv /temp:C->F");

// After
string text = Alchemy.Format(obj, "basic /prefix:'['");
AlchemyResult converted = Alchemy.Transform(obj, "cnv /temp:C->F");
```

## Release History

| Version | Entry point | Note |
|---------|-------------|------|
| V1.0.1 – V2.0.0 | `AlchemyFormatter` | Formatting entry point; published on NuGet |
| V3.0.0-beta.1 | `AlchemyFormatter` | Collection parameters added to `Format` |
| V3.0.0-beta.2 – beta.3 | `AlchemyFormatter`, `AlchemyConverter` | `AlchemyConverter.Convert` added on the beta line |
| V3.0.0-preview.2 | `Alchemy` | Unified entry point; `AlchemyFormatter` deprecated and `AlchemyConverter` renamed/removed |
| V3.0.0 | `Alchemy` | Stable release; `AlchemyFormatter` remains as `[Obsolete]` |

`AlchemyFormatter` is still public and marked `[Obsolete]` so that V1/V2 code keeps compiling. `AlchemyConverter` existed only on the V3.0.0 beta line and has no compatibility type.

## Migration Guide

### For Users

| Deprecated API | Replacement | Compatibility |
|----------------|-------------|---------------|
| `AlchemyFormatter.Format(obj, dsl)` | `Alchemy.Format(obj, dsl)` | Obsolete wrapper still compiles (warning) |
| `AlchemyFormatter.FormatAsync(obj, dsl)` | `Alchemy.FormatAsync(obj, dsl)` | Obsolete wrapper still compiles (warning) |
| `AlchemyConverter.Convert(obj, dsl)` | `Alchemy.Transform(obj, dsl)` | Removed; source change required |
| `AlchemyConverter.ConvertAsync(obj, dsl)` | `Alchemy.TransformAsync(obj, dsl)` | Removed; source change required |
| `AlchemyResult.Convert(dsl)` | `AlchemyResult.Transform(dsl)` | Renamed with the static API |
| `AlchemyResult.ConvertAsync(dsl)` | `AlchemyResult.TransformAsync(dsl)` | Renamed with the static API |

`Alchemy.Format` returns a `string`, while `Alchemy.Transform` returns an `AlchemyResult`. `Transform` deep-clones the input; `Format` does not modify it. Async methods are `Task.Run` wrappers around the synchronous implementation; see [Async Independent Implementation](./Async-Independent-Implementation.md).

### For Contributors

- Add operations to the `Alchemy` partial class under `Code/Alchemy/`.
- Register transform actions in `s_TransformActionsSync` and format actions in `s_FormatActionsSync` (`Code/Alchemy/Alchemy.ActionRegistry.cs`).
- Do **not** create new top-level execution classes (e.g. no `AlchemySorter`, `AlchemyValidator`).
- `Code/Obsolete/` is a frozen compatibility layer. The obsolete `AlchemyFormatter` keeps its own legacy formatter implementation and does not delegate to `Alchemy.Format`; do not add features or fixes there.

## References

- [UpdateLog.md](../../UpdateLog.md) — V3.0.0-preview.2 and V3.0.0 entries
- [Design Docs: Builder Generic Factory Deprecated](./Builder-GenericFactory-Deprecated.md)
- [Design Docs: Async Independent Implementation](./Async-Independent-Implementation.md)

---

*Last Updated: 2026/11/22*
