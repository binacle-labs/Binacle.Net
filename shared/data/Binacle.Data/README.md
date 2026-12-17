# Binacle.Data

The scenario types of `shared/data` as C#: the models a scenario reads into, the reader, and the helpers. It holds
no data - the sets and their providers are in [`Binacle.Data.Providers`](../Binacle.Data.Providers/README.md).
Not a test project: nothing in it asserts, no test SDK is referenced, and it names no packing result.

## 📂 What is in it

| Path | What it is |
|---|---|
| `Scenario.cs`, `ScenarioBin.cs`, `ScenarioItem.cs`, `ScenarioMetrics.cs` | The models a scenario reads into: name, bin, metrics and items. No result |
| `ScenarioReader.cs` | Reads one scenario file into scenarios |
| `Helpers/` | The parser for the compact `Metrics` string |
| `Files/` | The embedded-resource reader. It takes the assembly to read from, so every data project uses it |
| `PercentageComparer.cs` | The 0.1% tolerance the lib and api suites compare fill percentages with |

The lib tests, benches and `Binacle.Lib.Data` use it for the models and helpers; `Binacle.ViPaq.Data` for the
embedded-resource reader only. None of them can reach the source problems: that is the point of the split.
