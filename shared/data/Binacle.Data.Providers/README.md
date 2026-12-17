# Binacle.Data.Providers

The three scenario sets of `shared/data` - Bischoff suite, custom problems, demo samples - embedded and served
by name. The types they read into are in [`Binacle.Data`](../Binacle.Data/README.md).

**Only for what needs the source problems as they are:** the lib and ViPaq data generators. Everything else reads its own slice's data, and does not reference this project.

## 📂 What is in it

| Path | What it is |
|---|---|
| `BischoffSuite/`, `CustomProblems/`, `DemoSamples/` | One `DataProvider` per set - its keys, one per file, and one file's scenarios |
| `ScenarioCollectionsReader.cs` | Reads the embedded files, one collection per file |

The set folders you see in the IDE are not on disk. The JSON lives in `shared/data/bischoff-suite`,
`custom-problems` and `demo-samples`, and is linked in by the csproj; edit it there. A new file is embedded and
read on its own: each set's `Keys` lists every embedded file of that set.

## 🛠️ How you use it

```csharp
using BischoffSuite = Binacle.Data.Providers.BischoffSuite.DataProvider;

foreach (var key in BischoffSuite.Keys)               // "BischoffSuite/orlib_thpack1", ...
{
    var scenarios = BischoffSuite.ByCollection(key);   // that file's scenarios, in file order
}
```

**Alias the set at the top of the file.** Each set's class is `DataProvider`, one per namespace, so a bare
`using` will not reach it - a using directive imports a namespace's types, not its nested namespaces. The alias
puts the set's name on every line that takes a scenario: two files away, the same class name means a different
set.

## ⚠️ What will bite you

The manifest name of each embedded file is `Binacle.Data.Providers.<Set>.<name>.json`, set by `LogicalName` in
the csproj. The reader splits on it, and a wrong name fails silently - the set comes back empty. After touching
the csproj, check with `strings bin/Debug/net10.0/Binacle.Data.Providers.dll | grep -c '\.json$'`.
