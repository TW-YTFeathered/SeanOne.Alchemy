# AlchemyFormatBuilder Unified Entry Point (Deprecated)

## Reasons for Deprecation

| Issue | Description | Impact |
|-------|-------------|--------|
| **Formatting-only scope** | `AlchemyFormatBuilder` exposes only `basic` and `fe`. Its name says "Format" and cannot represent `cnv` / `arr`. | Transform operations need a separate entry point, which recreates the scattered-entry-point problem. |
| **Closed extension model** | Adding a new fluent function requires modifying the library source. Users cannot add their own function through an extension method without changing the original repository. | The fluent API cannot grow with user needs; forks or upstream changes are required. |
| **Duplicated function model** | `BasicFunc`, `FeSequenceFunc`, and `FeDictionaryFunc` each implement their own parameter handling and `StringBuilder` logic behind `IAlchemyFunction<TParam>`. | Repeated code and casts; behavior can drift between functions. |
| **String-only execution** | `BuildRun` returns only a `string`, and `AlchemyExecutable.Run` executes only the first DSL instruction. | The fluent API cannot express pipelines or an `AlchemyResult`-based flow. |

## Design Goal: Extensible Unified Builder

`AlchemyBuilder` is the single fluent entry point for every operation family:

| Entry point | Function family |
|-------------|-----------------|
| `AlchemyBuilder.SelectBasic()` | `basic` |
| `AlchemyBuilder.SelectFeSeq()` | `fe` (sequence) |
| `AlchemyBuilder.SelectFeDict()` | `fe` (dictionary) |
| `AlchemyBuilder.SelectCnv()` | `cnv` |
| `AlchemyBuilder.SelectArr()` | `arr` |

A pipeline can be started with `Create()` and continued with `ThenBasic`, `ThenFeSeq`, `ThenFeDict`, `ThenCnv`, or `ThenArr`.

The extensibility point is `AlchemyFunctionBuilder<TSelf, TParam>`. A custom builder can be added through an extension method without modifying the library:

```csharp
public sealed class MyFunctionBuilder : AlchemyFunctionBuilder<MyFunctionBuilder, MyParam>
{
    public MyFunctionBuilder(AlchemyBuilder parent) : base(parent, "my") { }

    protected override string GetParamString(MyParam param) => param.ToString();
}

public static class MyBuilderExtensions
{
    public static MyFunctionBuilder ThenMyFunction(this AlchemyBuilder builder)
        => new(builder);
}
```

## Migration Guide

### For Users

| Deprecated API | Replacement |
|----------------|-------------|
| `AlchemyFormatBuilder.SelectBasic()` | `AlchemyBuilder.SelectBasic()` |
| `AlchemyFormatBuilder.SelectFeSeq()` | `AlchemyBuilder.SelectFeSeq()` |
| `AlchemyFormatBuilder.SelectFeDict()` | `AlchemyBuilder.SelectFeDict()` |
| `IBasicAlchemyFunction<BasicParam>` | `BasicFunctionBuilder` |
| `ISequenceAlchemyFunction<FeSeqParam>` | `FeSequenceFunctionBuilder` |
| `IDictionaryAlchemyFunction<FeDictParam>` | `FeDictionaryFunctionBuilder` |
| `IAlchemyFunction<TParam>.With(...)` | `With(...)` on the concrete builder, or the typed `WithXxx(...)` helpers |
| `BuildRun(obj)` | `Execute(obj)` |
| `AlchemyExecutable.Run(obj)` | `AlchemyExecutable.Execute(obj)` |
| `BuildToString()` | `Build().ToString()` |

```csharp
// Legacy
string result = AlchemyFormatBuilder.SelectBasic()
    .With(BasicParam.Prefix, "[")
    .With(BasicParam.Suffix, "]")
    .BuildRun(obj);

// Current
AlchemyResult result = AlchemyBuilder.SelectBasic()
    .WithPrefix("[")
    .WithSuffix("]")
    .Execute(obj);
```

Pipelines are built and executed by the fluent API itself:

```csharp
AlchemyResult result = AlchemyBuilder.SelectArr()
    .WithSort(SortAlgorithm.InsertionAsc)
    .ThenCnv()
    .WithTemp(TempUnit.F, TempUnit.C)
    .Execute(temps);
```

### Do Not Round-Trip Through a DSL String

Use the fluent API directly. `Build().ToString()` is intended for display and diagnostics, not as input for `Alchemy.Format` or `Alchemy.Transform`:

```csharp
// Diagnostics only
string dsl = AlchemyBuilder.SelectArr()
    .WithSort(SortAlgorithm.InsertionAsc)
    .ThenCnv()
    .WithTemp(TempUnit.F, TempUnit.C)
    .Build()
    .ToString();

// Do NOT do this: the joined string is not a round-trip representation
Alchemy.Transform(temps, dsl);
```

The builder stores separate instructions and joins them with `string.Join` only when producing `ToString()`. Re-parsing that joined string can change semantics or fail because of escaping and pipeline compatibility.

### Deprecated Members That Stay in `Code/Builder`

Some deprecated members remain in `Code/Builder` because other supported functionality depends on the same classes:

| Member | Status | Reason it remains |
|--------|--------|-------------------|
| `AlchemyExecutable.Run()` | `[Obsolete]` | `AlchemyExecutable` is still returned by `AlchemyBuilder.Build()`; only `Run()` is legacy because it executes the first instruction only. Use `Execute()`. |
| `AlchemyFunctionExtensions.BuildRun()` | `[Obsolete]` | The extension targets the legacy `IAlchemyFunction<TParam>`. The class stays as the planned home for future DSL sugar methods. |
| `AlchemyFunctionExtensions.BuildToString()` | `[Obsolete]` | Same as above. |
| `AlchemyBuilder`, `AlchemyExecutable`, `AlchemyFunctionBuilder<TSelf, TParam>`, `*FunctionBuilder` | Supported | Used by the new fluent pipeline. |
| `AlchemyBuilderExpansion`, `BasicParam`, `FeSeqParam`, `FeDictParam`, `CnvParam`, `ArrParam` | Supported (shared) | Both the legacy and new builders use the enum-to-DSL mapping; they are not deprecated. |

The fully deprecated builder types are kept under `Code/Obsolete/Builder/`:

- `AlchemyFormatBuilder`
- `BasicFunc`, `FeSequenceFunc`, `FeDictionaryFunc`
- `IAlchemyFunction<TParam>` and its derived interfaces

These types are frozen for source compatibility and must not receive new features.

## References

- [Design Docs: AlchemyFormatter Unified Entry Point](./AlchemyFormatter-UnifiedEntryPoint.md)
- [Design Docs: Builder Generic Factory Deprecated](./Builder-GenericFactory-Deprecated.md)
- [Fluent API](../../Docs/FluentAPI.md)

---

*Last Updated: 2026/11/22*
