---
id: shared
description: Shared slice — Binacle.Data (the scenario models, compact-string formats, the one embedded-resource reader), Binacle.Data.Providers (the embedded scenario sets and their set classes) and shared/data (the fixture corpus more than one slice reads)
verified: 2026-12-18
check: The Metrics parser matches shared/data/Binacle.Data; the set class names and methods match shared/data/Binacle.Data.Providers; the embedded-resource folders in Binacle.Data.Providers.csproj match the folders under shared/data, and each DataProvider takes its Keys from the embedded files; OR-Library files match shared/data
also_update:
  - lib/tests
  - api/tests
paths:
  - "shared/**"
---

# Shared

`shared/` holds the code and data more than one slice uses: the C# libraries in `src/`, the scenario data in
`data/`, the TypeScript packages in `packages/`, the shared test projects in `test/` and the OR-Library converter
in `tools/`. `shared/README.md` has a row for each. The project graph is `$shared/dependencies`; the apps package
is `$shared/apps`.

This page covers the scenario data:

- `shared/data/Binacle.Data` — the scenario models, the reader and the parsers. No data
- `shared/data/Binacle.Data.Providers` — the three sets, embedded, and the set classes that serve them
- `shared/data` — the scenario JSON that more than one slice reads (`bischoff-suite/`, `custom-problems/`,
  `demo-samples/`), plus the raw OR-Library benchmark data

## Who uses them

Only support, test, bench and measure projects; nothing in `src` references either, in any slice. The list of
consumers is in `$shared/dependencies`.

**`Binacle.Data.Providers` is for the source problems as they are**: the lib and ViPaq data generators, nothing
else. The maintainer, 2026-12-18: *"ok two projects"*. Every other project takes
only `Binacle.Data`, so the build stops a lib test from reading the source sets.

`Binacle.Net.ServiceModule.IntegrationTests` does **not** use it - its fixtures are its own.
`vipaq/test/Binacle.ViPaq.UnitTests` has no direct reference either: it reads the real packs through
`Binacle.ViPaq.Data`, which uses the reader here, and writes its other inputs by hand.

## One area

These projects hold the source scenarios only. **What only the lib reads lives in `lib/data/Binacle.Lib.Data`**:
the generated scenario sets with each algorithm's result, result selection and known answers - see
`$lib/dependencies`. The lib unit tests read their scenarios there, not here.

`Binacle.Data` holds what every data project shares: `ScenarioBin`, `ScenarioItem`, `ScenarioMetrics`, `PercentageComparer`, the `Metrics` parser in `Helpers/` and the `Files/` reader. Nothing here names a packing result type or a test: the checks, the factories and
the benchmark picks are lib's, in `Binacle.Lib.Testing` (`$lib/tests`).

## Scenario sets

In `Binacle.Data.Providers`. One namespace per set, one static `DataProvider` class in each, and the set's keys
are on that class:

| Class | `Keys` |
|---|---|
| `Binacle.Data.Providers.BischoffSuite.DataProvider` | `BischoffSuite/orlib_thpack1` … `orlib_thpack7` |
| `Binacle.Data.Providers.CustomProblems.DataProvider` | `CustomProblems/baseline`, `/simple`, `/complex` |
| `Binacle.Data.Providers.DemoSamples.DataProvider` | `DemoSamples/00-two-winners` … `20-wfd-wins`, one per file |

Data is embedded JSON, loaded by resource prefix. The manifest name is `Binacle.Data.Providers.<Set>.<name>.json`, and
`ScenarioCollectionsReader` splits it into the collection key `<Set>/<name>`, the file name's case kept. It is
`internal`: a caller asks the set's own class (`BischoffSuite.DataProvider.ByCollection`).

`Binacle.Lib.Data` has its own `ScenarioCollectionsReader` and `MultipleScenarioCollectionsReader` for the
result-selection files. The reader there and the one here differ in two lines, the namespace and the prefix. A merge into one was built and undone. They stay two,
for now - the maintainer, 2026-09-23, asked whether to keep two or merge: "for now 2 ... 2 thats why we
undoed it".

The lib's generated sets in `Binacle.Lib.Data` have no key list and use neither copy: `ScenarioFileReader` there
reads every file under the set's prefix, the way the known-answers set always has.

**No set here carries a result.** The lib tests read the generated `lib/data/<suite>`; the api tests send one
demo sample and check only that it comes back whole. A new file under `shared/data/demo-samples/` is embedded on its own but is not read until its key is
added to `DemoSamples.DataProvider.Keys`. `just regen demo-samples` also writes the set into the demo's samples
in `shared/packages/apps` (`$shared/apps`). ViPaq reads the *packed* form, from `vipaq/data/packed/demo-samples/`
through `Binacle.ViPaq.Data`.

**The set folders in the IDE are not on disk.** Every scenario JSON lives under `shared/data/` and is pulled in
as an `EmbeddedResource` with a `<Link>`, so it only *looks* like `BischoffSuite/…` in the IDE. To edit a
scenario, open `shared/data/bischoff-suite/` or `shared/data/custom-problems/`. The csproj sets `LogicalName` so
the manifest name stays what the reader expects, one flat entry per folder — a `**` wildcard corrupts that name.

**Why these three sets are here and result-selection is not.** A fixture set lives in `shared/data` when more
than one slice reads it. All three are read by the lib data generator and the ViPaq packed-data generator;
demo-samples by the apps package's sample generator too. Result-selection had one
consumer, so it lives in `lib/data`.

## The embedded-resource reader

`Files/EmbeddedResourceFileProvider.ByPrefix(assembly, prefix)` lists the resources of the assembly it is
given whose manifest name starts with the prefix. Each comes back as an `EmbeddedResourceFile` with the name
after the prefix unsplit, and `OpenRead()` reads from that same assembly. **The caller names the assembly**
(`typeof(SomeTypeInThatProject).Assembly`) and splits the name its own way, so one reader serves every data
project however its manifest names are shaped.

## Compact-string formats

Scenario JSON keeps values terse. Each field has its own parser. Verify against the parser, not by guessing.

| Field | Parser | Rule | Real example |
|---|---|---|---|
| Dimensions | `ScenarioBin.FromCompactString` / `ScenarioItem.FromCompactString` via the shared `Binacle.CompactNotation` parser | `"LxWxH"` or `"LxWxH [Q]"` — `ScenarioBin` calls `CompactNotationParser.ParseDimensions<int>` (3 ints L,W,H); `ScenarioItem` calls `CompactNotationParser.ParseDimensionsAndQuantity<int>`, which splits off the optional `[Q]` (quantity, default 1) | `"108x76x30 [40]"`, `"60x40x10"` |
| Metrics (4) | `Helpers/ScenarioMetricsHelper.cs` | exactly 4 space-separated: `ItemsVolume BinVolume ItemsCount Percentage` (first 3 int, last decimal, trailing `%` trimmed) | `"29736390 30089620 112 98.83"` |

The result-selection formats (the 5-part `OperationResult` and the `"Name_vN"` `AlgorithmInfo`) live with their
parsers in `lib/data/Binacle.Lib.Data/ResultSelection/Helpers/`.

The `Results` map and the `Status[-EarlyExitReason]` strings are `lib/data`'s. Their parsers are in
`lib/data/Binacle.Lib.Data/Algorithms/Helpers/`.

Both halves of each **result** string parse as the `Binacle.Packing` enum `OperationResultStatus`
(`Unknown=-1, FullyPacked, PartiallyPacked, NotPacked, EarlyExit`) — not the API fit/pack enums, so there is no
`AllItemsFit`/`NotAllItemsFit` here. A half may carry an early-exit reason as `Status-EarlyExitReason`
(`EarlyExitReason`: `None`, `ContainerVolumeExceeded`, `ContainerDimensionExceeded`); in real data only the
fitting half early-exits (pack never does), e.g. `"NotPacked EarlyExit-ContainerDimensionExceeded"`.

Metrics check: `ItemsVolume`, `BinVolume`, `ItemsCount` must match exactly; `Percentage` is an **upper bound** —
the actual `PackedBinVolumePercentage` must be ≤ expected, within a 0.1% tolerance (`PercentageComparer`).

## The set classes

Static. One class per set, called `DataProvider`, aliased at the top of each caller so every line says the set:
`using BischoffSuite = Binacle.Data.Providers.BischoffSuite.DataProvider;` then `BischoffSuite.ByCollection(key)`.
The alias is required: a using directive imports a namespace's types, not its nested namespaces.

Each has two members, the two the generators call: `Keys`, one per file, and `ByCollection(key)`, one file's
scenarios in file order. Nothing reads a scenario by name, so there is no by-name lookup. The maintainer,
2026-12-18, asked whether to delete the unused members: *"y"*.

## Models and helpers

Models: `ScenarioBin` (`IWithID, IWithDimensions`), `ScenarioItem` (`IWithID, IWithDimensions, IWithQuantity`).
`ScenarioBin`/`ScenarioItem` each expose a `FromCompactString` factory (and a
`Binacle.Geometry.IWithDimensions<int>` ctor) that parse via the shared notation. `Scenario` carries `Name`,
bin, items and `ScenarioMetrics`, nothing else. No base class: `Binacle.Lib.Data`'s `Scenario` and
`KnownAnswerScenario` list the same four fields plus their result, and each reader parses its own row.

The project defines **no xUnit fixtures and no checks** — those live in the test projects and in
`Binacle.Lib.Testing` (see lib tests (`$lib/tests`)). What it does provide is `PercentageComparer`
(0.1% tolerance), which the api suite and the lib checks both use.

## shared/data — OR-Library

`shared/data/or-library/` holds the raw OR-Library container-loading text files
(`thpack1.txt` … `thpack9.txt`, plus `thpack9-fixed.txt` and a `README.md`). Source: OR-Library (J.E. Beasley);
`thpack1–7` are Bischoff & Ratcliff (1995). These raw files are the upstream origin that was converted into the
embedded `BischoffSuite/orlib_thpack1..7.json`. Only `thpack1–7` map to `BischoffSuite`; `thpack8/9` are not in
the embedded suite. `thpack9-fixed.txt` patches a missing indicator in thpack9 problems 18–20.

**The converter writes no result, so it never runs the packer.** That is why `Binacle.OrLibrary.Converter`
needs no dependency on `lib` - it reads and writes `shared/` and nothing else.

## Dependencies

How the shared projects reference each other and who sees internals — `Geometry` the leaf, `Binacle.Packing` the
result vocabulary, `Binacle.Data` the scenario models, `Binacle.Data.Providers` the source sets — is in `$shared/dependencies`. Nothing in this slice
references `lib`, `api` or `vipaq`.
