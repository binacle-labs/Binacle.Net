# Data

Problem datasets used by the benchmarks and performance/regression tests. A set lives here when **more than one
slice reads it**; a set with a single consumer lives in that slice (result-selection is in `lib/data`, ViPaq's
packed data in `vipaq/data`). The data folders and the project that reads them:

| Folder | What | Consumer |
| --- | --- | --- |
| [`or-library/`](or-library/README.md) | Raw OR-Library container-loading text, exactly as published. Untouched source. | The converter (produces `bischoff-suite`). |
| [`bischoff-suite/`](bischoff-suite/README.md) | Converted Bischoff & Ratcliff (BR) instances, `thpack1-7` only, in the scenario format. | `Binacle.Data` (the api integration tests, and the lib and ViPaq data generators, which write `lib/data/bischoff-suite` and `vipaq/data/packed`). |
| [`custom-problems/`](custom-problems/README.md) | Hand-authored problems (baseline / complex / simple), same format. | `Binacle.Data` (the api integration tests, and the lib and ViPaq data generators). |
| [`demo-samples/`](demo-samples/README.md) | The demo site's sample set, same format. | `Binacle.Data` (the api integration tests, and the lib and ViPaq data generators), and the demo site. |
| [`known-answers/`](known-answers/README.md) | Small hand-written problems with a known answer, same format plus one `ExpectedResult` string, worked out by hand. A tool copies them to `lib/data/known-answers`. | The lib unit tests, through `lib/data`. |
| [`Binacle.Data/`](Binacle.Data/README.md) | The C# project that embeds the three scenario sets and reads them into models. | The api integration tests and the two data generators read its sets. `Binacle.Lib.Data` uses its models, its `Metrics` parser and its embedded-resource reader; `Binacle.ViPaq.Data` the reader only. |

The three scenario sets share one **scenario compact format**: a JSON array where each entry is `Name`, `Bin`
(`"LxWxH"`), `Metrics` and `Items` (`["LxWxH [Q]"]`). `Binacle.Data` embeds these very files by
`Link`, so there is no second copy to keep in step.

`Items` are item **types** with a quantity (`"108x76x30 [40]"`), never *placed* items. There are no x/y/z
coordinates here. `Metrics` (`ItemsVolume BinVolume ItemsCount Percentage`) is pure arithmetic over `Bin` +
`Items`.

**No answers here.** These are source problems. What an algorithm returns for them is generated next to the
slice that tests it - the lib's in `lib/data`, by `lib/tools/Binacle.Lib.DataGenerator`.

**ViPaq data is not here.** ViPaq needs *placed* items (with x/y/z coordinates), which this format does not
carry. That data lives in the ViPaq slice and is addressed separately.
