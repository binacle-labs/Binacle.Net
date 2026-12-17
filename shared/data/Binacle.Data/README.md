# Binacle.Data

The scenario data of `shared/data` as C#. It embeds the three scenario sets next to it and reads them into
models the tests run against. Not a test project: nothing in it asserts, no test SDK is referenced, and it
names no packing result - the checks live with the lib tests.

## 📂 What is in it

| Path | What it is |
|---|---|
| `BischoffSuite/`, `CustomProblems/`, `DemoSamples/` | One `DataProvider` per set - its keys, one file's scenarios, and every scenario by name; the first two also answer for their distinct bins |
| `Scenario.cs`, `ScenarioBin.cs`, `ScenarioItem.cs`, `ScenarioMetrics.cs` | The models a scenario reads into: name, bin, metrics and items. No result |
| `ScenarioReader.cs` | Reads one scenario file into scenarios |
| `Helpers/` | The parser for the compact `Metrics` string |
| `Files/` | The embedded-resource reader. It takes the assembly to read from, so other data projects use it too |
| `PercentageComparer.cs` | The 0.1% tolerance the lib and api suites compare fill percentages with |

The providers are for whatever needs the source problems as they are: the lib and ViPaq data generators, and
the api integration tests. Everything else reads its own slice's data. `Binacle.Lib.Data` uses the models, the
helpers and the embedded-resource reader.

The set folders you see in the IDE are not on disk. The JSON lives in the sibling folders (`../bischoff-suite`,
`../custom-problems`, `../demo-samples`) and is linked in by the csproj; edit it there. A new file is embedded
and read on its own: each set's `Keys` lists every embedded file of that set.

## 🛠️ How you use it

```csharp
using BischoffSuite = Binacle.Data.BischoffSuite.DataProvider;

foreach (var scenario in BischoffSuite.All) { ... }
BischoffSuite.GetByName("OrLibrary_thpack1_1");
BischoffSuite.ByCollection("BischoffSuite/orlib_thpack1");   // one thpack
```

**Alias the set at the top of the file.** Each set's class is `DataProvider`, one per namespace, so a bare
`using Binacle.Data;` will not reach it - a using directive imports a namespace's types, not its nested
namespaces. The alias puts the set's name on every line that takes a scenario, which is the point: two files
away, the same class name means a different set.

## ⚠️ What will bite you

The manifest name of each embedded file is `Binacle.Data.<Set>.<name>.json`, set by `LogicalName` in the
csproj. The reader splits on it, and a wrong name fails silently - the set comes back empty. After touching the
csproj, check with `strings bin/Debug/net10.0/Binacle.Data.dll | grep Binacle.Data.BischoffSuite`.
