# Binacle.Lib.Data

The data under `lib/data` as C#: the generated scenario sets (`bischoff-suite`, `custom-problems`,
`demo-samples`), the result-selection scenarios of `result-selection`, and the known-answers scenarios of
`known-answers` (a generated copy of `shared/data/known-answers`). It embeds them and reads them into models the
lib unit tests and benchmarks run against. Not a test project: nothing in it asserts, and no test SDK is
referenced. Nothing outside the lib slice reads it.

## 📂 What is in it

| Path | What it is |
|---|---|
| `Algorithms/BischoffSuite/`, `CustomProblems/`, `DemoSamples/` | One `DataProvider` per generated set - `Names`, `TheoryNames`, `All`, `GetByName` |
| `Algorithms/All.cs` | Every scenario of the three generated sets, by name |
| `Algorithms/Scenario.cs` | A generated scenario: name, bin, metrics, items plus `Results`, one `AlgorithmResult` per algorithm. `ResultFor(algorithm, operation)` gives the `ExpectedResult` |
| `Algorithms/AlgorithmResult.cs`, `ExpectedResult.cs` | One algorithm's packing and fitting results; one operation's status, early-exit reason and fill |
| `Algorithms/ScenarioReader.cs`, `ScenarioSet.cs`, `ScenarioFileReader.cs` | Read the generated sets: every embedded file under the set's prefix, no key list |
| `Algorithms/Helpers/` | The parsers for the `Results` map, which must name every algorithm once, and one `Status[-EarlyExitReason]` |
| `Algorithms/KnownAnswers/` | The known-answers set: `DataProvider` (`Names`, `All`, `GetByName`), `KnownAnswerScenario` (name, bin, metrics, items plus its `ExpectedResult`) and the reader |
| `ResultSelection/BestAlgorithm/`, `BestBin/`, `SmallestBin/`, `CheapestBin/` | One `DataProvider` class per set - its `Keys`, its `Names`, and every scenario by name |
| `ResultSelection/ScenarioReader.cs`, `ScenarioCollectionsReader.cs`, `MultipleScenarioCollectionsReader.cs` | Read the embedded JSON of a result-selection set into scenarios, keyed by file |
| `ResultSelection/Scenario.cs` | A named case: the candidate results and which one should win, plus each bin's cost in the `CheapestBin` set |
| `ResultSelection/Helpers/` | The parsers for the compact `OperationResult` and `AlgorithmInfo` strings |

A generated set's `Results` value is `"<packing status> <fill> <fitting status> <fill>"`, and a status may carry an
early-exit reason as `EarlyExit-<Reason>`. Each algorithm has one result, from the one version the data generator
runs; every version of that algorithm is tested against it.

The set folders you see in the IDE are not on disk. The JSON lives in the sibling folders of `lib/data` and is
linked in by the csproj; edit the source, not the copy. A new result-selection file is embedded on its own, but is
not read until its key is in that set's `DataProvider.Keys`. A new generated or known-answers file is read as soon
as it is embedded.

Two areas, one folder each: `Algorithms/` for what the algorithm tests read, `ResultSelection/` for the
result-selection tests. From `Binacle.Data` it takes the models (`ScenarioBin`, `ScenarioItem`,
`ScenarioMetrics`), the `Metrics` parser and the embedded-resource reader, passing its own assembly.

## 🛠️ How you use it

```csharp
using BischoffSuite = Binacle.Lib.Data.Algorithms.BischoffSuite.DataProvider;

var scenario = BischoffSuite.GetByName("OrLibrary_thpack1_1");
var expected = scenario.ResultFor(Algorithm.BFD, AlgorithmOperation.Packing);
```

A file that reads one set gives it an alias, as above. `Binacle.Data` has a `Scenario` too: a
file that imports both namespaces names the one it means with an alias,
`using Scenario = Binacle.Lib.Data.Algorithms.Scenario;`.

## ⚠️ What will bite you

The manifest name of each embedded file is `<Area>.<Set>.<name>.json`, set by `LogicalName` in the csproj. The generated
and known-answers sets throw when no file matches their prefix. A result-selection set with a wrong name comes back
empty, silently. After touching the csproj, check with `strings bin/Debug/net10.0/Binacle.Lib.Data.dll | grep json`.
