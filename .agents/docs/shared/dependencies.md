---
id: shared/dependencies
description: Shared slice dependency tree — Geometry (the BCL-only leaf everything geometric bottoms out on), CompactNotation, Packing, FluxResults, Reporting, Binacle.Data, the scenario models, and Binacle.Data.Providers, the source scenario sets; who references them and who sees internals.
verified: 2026-12-18
check: ProjectReference and InternalsVisibleTo entries in shared/**/*.csproj match the graph and notes below; Binacle.FluxResults carries its own MIT LICENSE and Binacle.Geometry and Binacle.CompactNotation each carry an Apache-2.0 one, and NOTICE names all three; nothing Apache-2.0 here may take a ProjectReference on anything under the repository's code licence
paths:
  - "shared/**"
---

# Shared — project dependencies

The foundation slice. **Nothing here references `api`, `lib` or `vipaq`.** There is no exception: the slice is
the bottom of the stack in both directions, production and test. Which folder may reference which is the
repo-wide rule, `$decisions#D9`; this file is where the shared projects sit on it.

## The graph

Arrows point at what a project references. `[IVT]` marks who can see a project's internals.

```
Binacle.Geometry                 leaf — BCL only, no Binacle deps
   ▲                             geometry types + IWith[ReadOnly]Dimensions/Coordinates<T>
   │                             (consumed by CompactNotation, Packing, ViPaq)
   │
   ├── Binacle.CompactNotation ──┘   "LxWxH (X,Y,Z) [Q]" parser/formatter
   │      ▲   [IVT → CompactNotation.UnitTests]
   │      └── Binacle.CompactNotation.UnitTests   xUnit
   │
   └── Binacle.Packing ──────────┘   the packing vocabulary: results, identity, status enums
          [IVT → Binacle.Lib, Binacle.Lib.Data]
          consumers: Binacle.Lib, api DiagnosticsModule + IntegrationTests, Binacle.Data,
                     Binacle.Lib.Data, OrLibrary.Converter, Lib.DataGenerator, ViPaq.PackedDataGenerator
                     (Binacle.Net reaches it transitively and imports it globally - $api/dependencies)

Binacle.FluxResults              leaf — BCL only, no Binacle deps
   ▲                             result/union types: FluxUnion<T0, T1>, the TypedResult structs
   │                             consumers: api ServiceModule.Domain — Infrastructure, ServiceModule and
   │                             SM.IntegrationTests reach it transitively and import it globally
   └── Binacle.FluxResults.UnitTests   xUnit

shared/data/Binacle.Data         the scenario models, the reader, the Metrics parser and the one
   ▲                             embedded-resource reader. No data
   │  refs: Binacle.Packing, Binacle.CompactNotation
   │  consumers: Lib.Testing, Lib.UnitTests, Lib.Benchmarks.Algorithms, .ParallelAlgorithms, .ParallelBins,
   │             .ParallelOverhead and .Scaling, Binacle.Lib.Data (models, the Metrics parser, the
   │             embedded-resource reader) and Binacle.ViPaq.Data (the embedded-resource reader only)
   │
   └── shared/data/Binacle.Data.Providers   the three scenario sets — Bischoff, custom-problems, demo-samples
          refs: Binacle.Data                 — embedded, and their set classes
          consumers: Lib.DataGenerator, ViPaq.PackedDataGenerator. Nothing else

Binacle.Reporting            leaf — the measure loop, markdown writer and RepositoryRoot; no Binacle deps
   consumers: Lib.PackingEfficiency, ViPaq.EncodedSize, both ViPaq generators, OrLibrary.Converter

Binacle.Benchmarking         leaf — the BDN config, the order attribute, the --job and --launches options and the core pinning;
   refs BenchmarkDotNet, no Binacle deps                JobsByCoreCount builds one pinned job per core count, and
   consumers: every bench project (Lib.Benchmarks.Algorithms, .ParallelAlgorithms,   takes the counts to use
              .ParallelBins, .ParallelOverhead, .ResultSelection, .Scaling, ViPaq.Benchmarks)

shared/tools/Binacle.OrLibrary.Converter   exe tool
   refs: Binacle.CompactNotation, Binacle.Packing, Binacle.Reporting
```

## Projects at a glance

| Project | Kind | References | Sees internals | Role |
|---|---|---|---|---|
| `Binacle.Geometry` | library | — (BCL only) | — | the geometry leaf: `IWith[ReadOnly]*` + `Dimensions<T>`/`Coordinates<T>`/`Item<T>` (Apache-2.0, see note 8) |
| `Binacle.CompactNotation` | library | Geometry | grants IVT to its UnitTests | parses/formats the `LxWxH (X,Y,Z)` compact string |
| `Binacle.CompactNotation.UnitTests` | xUnit exe | CompactNotation | yes | notation tests |
| `Binacle.Packing` | library | Geometry | grants IVT to `Binacle.Lib`, `Binacle.Lib.Data` | packing result models, identity, status enums |
| `Binacle.FluxResults` | library | — (BCL only) | — | result/union types: `FluxUnion<T0, T1>` + the `TypedResult` structs (see note 7) |
| `Binacle.FluxResults.UnitTests` | xUnit exe | FluxResults | — (public surface only) | union, extension and typed-result units |
| `Binacle.Reporting` | library | — | — | the measure loop and markdown writer for the measure projects; `RepositoryRoot` for them and the tools |
| `Binacle.Benchmarking` | library | — (BenchmarkDotNet only) | — | `BenchmarkConfig.Create()`, `[BenchmarkOrder]` and `BenchmarkProgram.Run` for every bench project; the only project that references BenchmarkDotNet |
| `Binacle.Data` | library | Packing, CompactNotation | — | the scenario models, the reader and the embedded-resource reader; no data, no harness code (see note 4) |
| `Binacle.Data.Providers` | library | Binacle.Data | — | the three scenario sets, embedded, and their set classes (see note 3) |
| `Binacle.OrLibrary.Converter` | exe tool | CompactNotation, Packing, Reporting | — | converts OR-Library benchmark data |

## Notes

1. **`Binacle.Geometry` is the true leaf.** It has no Binacle dependency and only the BCL. Every geometric type in
   the repo (lib, api, vipaq) bottoms out here, which is why it can be shared without dragging anything along.

2. **`Binacle.Packing` is the vocabulary, not the engine.** It holds what a packing *result* is written in —
   `OperationResult`, `PackedBin`, `PackedItem`, the status enums, `IWithID`. The engine interfaces and the
   algorithms live in `Binacle.Lib`, one slice up. The split is what lets the api integration suite and the
   data projects name a result without referencing the packer.

3. **`Binacle.Data.Providers` holds the algorithm scenarios only.** Bischoff suite, custom-problems and
   demo-samples, embedded by link from the sibling folders under `shared/data`. It is here rather than in a slice
   because more than one slice reads it: the lib and ViPaq data generators. It is
   apart from `Binacle.Data` so nothing else can reach the source sets: the lib tests, benches and measure read
   the generated copies in `lib/data`, through `Binacle.Lib.Data`. The result-selection fixtures went the other way —
   one consumer, so they live in `lib/data` and are embedded by `Binacle.Lib.Data` (see
   `$lib/dependencies`). ViPaq's placed packs went the same way: `vipaq/data`, embedded by `Binacle.ViPaq.Data` -
   see `$vipaq/dependencies`.

4. **`Binacle.Data` owns the one embedded-resource reader, and the caller names the assembly.**
   `EmbeddedResourceFileProvider.ByPrefix(assembly, prefix)` reads from the assembly it is given, so any data
   project can use it by passing its own. It hands the manifest name back unsplit; how the name is shaped is
   each project's to know. `Binacle.Lib.Data` and `Binacle.ViPaq.Data` both read through it. That is the only
   reason `Binacle.ViPaq.Data` references this project; `Binacle.Lib.Data` also takes the scenario models
   and the `Metrics` parser.

5. **An `InternalsVisibleTo` grant is not a dependency edge.** It annotates one the grantee's `ProjectReference`
   already declares — `Binacle.Packing` granting to `Binacle.Lib.Data` records that the data project leans on
   Packing's internals, not that Packing leans on the data project.

6. **`Binacle.Reporting` has no Binacle deps** — safe for any measure project or tool to reference. It owns
   `RepositoryRoot`/`RepositoryRootLocator`, the repo-root locator the measure projects and the tools use.

7. **`Binacle.FluxResults` came in from the retired FluxResults NuGet package**, v1.0.0. Same copyright
   holder, and **it keeps that package's MIT licence rather than the repository's** — it carries its own
   `LICENSE` and `NOTICE` names it. Only what the API uses came over: the `FluxResult<T>` wrapper and the
   three- and four-arm unions were dropped. The namespace was renamed to `Binacle.FluxResults`; the type names
   were not. `shared/src/Binacle.FluxResults/README.md` records the provenance.

8. **`Binacle.Geometry` is Apache-2.0, and that is a dependency fact rather than a preference.**
   `Binacle.CompactNotation` and `Binacle.ViPaq` are Apache-2.0 so a third party can read the two data formats
   without taking on the code licence, and both `ProjectReference` this project. An Apache grant over a library
   that cannot be built without a copyleft dependency is not usable, so the leaf moved with them.
   **`Binacle.Packing` referencing it is unaffected** - Apache-2.0 into AGPL-3.0 is the permitted direction, and
   the combined binary is still conveyed under the code licence.

9. **The obvious name for it, `Binacle.Results`, does not compile.** Inside `Binacle.Net.ServiceModule` the
   identifier `Results` would then bind to that namespace and shadow ASP.NET's
   `Microsoft.AspNetCore.Http.Results`, breaking every `Results.Ok(...)` in the endpoints. `Binacle.TypedResults`
   collides the same way with `Microsoft.AspNetCore.Http.TypedResults`. Keep `Flux` in the name.
