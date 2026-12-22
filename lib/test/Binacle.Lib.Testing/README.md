# Binacle.Lib.Testing

What the lib suites, the measure project and the bench projects share and nothing else needs. Not a test
project: nothing in it asserts on its own, and no test SDK is referenced. Every other project under
`lib/test/`, `lib/measure/` and `lib/bench/` references it and imports it globally, except
`Binacle.Lib.Benchmarks.ResultSelection`, which needs none of it.

## 📂 What is in it

| Path | What it is |
|---|---|
| `AlgorithmFactories.cs` | One `TestAlgorithmFactory` static per algorithm version, each constructing the algorithm directly |
| `TestAlgorithmFactory.cs`, `TestOperationParameters.cs` | The delegate the factories are, and the parameters a test hands to `Execute` |
| `TestCostedBin.cs` | A bin with an ID and a cost, for the cheapest-bin selectors |
| `ScenarioChecks.cs` | `EvaluateResult` on a scenario's metrics and on its expected result - throws on mismatch |
| `GeometryChecks.cs` | `EvaluateGeometry` on a result - every packed item inside the bin, no two overlapping, and each item above the floor resting on others by at least the share given. `MinimumSupportPercent` gives that share per algorithm. Throws on the first fault |
| `OperationResultExtensions.cs` | Volume and count totals over an `OperationResult` |
| `SmokeSet.cs`, `SampleSet.cs` | The benchmark picks - the smoke scenarios and the Bischoff sample. Each answers `Names` and `GetByName(name)` |
| `CubeGenerator.cs`, `LadderGenerator.cs` | Scenarios built in code rather than picked - one cube baseline, and the item ladder the scaling project climbs |
| `IdenticalCase.cs` | The bin and item of the Identical benchmarks in `ParallelAlgorithms` and `ParallelBins`, so the two cannot drift |

## 🛠️ How you use it

```csharp
var result = AlgorithmFactories.FFD_v2(scenario.Bin, scenario.Items)
    .Execute(new TestOperationParameters { Operation = AlgorithmOperation.Packing });

scenario.Metrics.EvaluateResult(result);
scenario.Result.For(Algorithm.FFD).EvaluateResult(result);
result.EvaluateGeometry(GeometryChecks.MinimumSupportPercent(Algorithm.FFD));
```

## ⚠️ What will bite you

The algorithm classes are internal to `Binacle.Lib`, so this project is a friend of it. A new project that
wants the factories references this one; it does not need a grant of its own.
