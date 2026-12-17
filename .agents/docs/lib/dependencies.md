---
id: lib/dependencies
description: Lib slice dependency tree — Binacle.Lib as the single src project, its own result-selection data project, who sees internals (IVT), and the composition-root rule (only Binacle.Net references the packer).
verified: 2026-12-18
check: ProjectReference and InternalsVisibleTo entries in lib/**/*.csproj match the graph below
paths:
  - "lib/**"
---

# Lib — project dependencies

The bin-packing algorithm layer. Which folder may reference which is the repo-wide rule, `$decisions#D9`; this
file is where the lib projects sit on it. **`lib/src` holds one project, `Binacle.Lib`.** There is no separate
abstractions assembly: the packing vocabulary that callers need is in `shared/src/Binacle.Packing`, and the
engine interfaces are in `Binacle.Lib` itself, under its `Abstractions/` folder (`$lib/decisions#D2` says why).

## The graph

Arrows point at what a project references. `[IVT]` marks who can see a project's internals.

```
Binacle.Geometry                         (shared leaf — see $shared/dependencies)
   ▲
Binacle.Packing ─────────────────────────┘   the packing vocabulary (shared/src)
   ▲   [IVT → Binacle.Lib, Binacle.Lib.Data]
   │
   ├── Binacle.Lib ──────────────────────┘   FFD/WFD/BFD algorithms, processors, result selection
   │      ▲   [IVT → UnitTests, Benchmarks.ParallelAlgorithms, Benchmarks.ParallelBins, Testing]
   │      │       only Binacle.Net references the packer (composition root)
   │      │
   │      ├── Binacle.Lib.Testing           library refs: Lib, Binacle.Data, Lib.Data   the factories, checks, benchmark picks
   │      ├── Binacle.Lib.UnitTests         xUnit   refs: Lib, Lib.Testing, Binacle.Data, Lib.Data
   │      ├── Binacle.Lib.Benchmarks.Algorithms       BDN exe refs: Lib, Lib.Testing, Binacle.Data, Benchmarking   (lib/bench)
   │      ├── Binacle.Lib.Benchmarks.ParallelAlgorithms BDN exe refs: Lib, Lib.Testing, Binacle.Data, Benchmarking (lib/bench, friend)
   │      ├── Binacle.Lib.Benchmarks.ParallelBins     BDN exe refs: Lib, Lib.Testing, Binacle.Data, Benchmarking (lib/bench, friend)
   │      ├── Binacle.Lib.Benchmarks.ParallelOverhead BDN exe refs: Lib, Lib.Testing, Binacle.Data, Benchmarking (lib/bench)
   │      ├── Binacle.Lib.Benchmarks.ResultSelection  BDN exe refs: Lib, Lib.Data, Benchmarking   (lib/bench)
   │      ├── Binacle.Lib.Benchmarks.Scaling          BDN exe refs: Lib, Lib.Testing, Binacle.Data, Benchmarking   (lib/bench)
   │      ├── Binacle.Lib.PackingEfficiency exe     refs: Lib, Lib.Testing, Lib.Data, Reporting   (lib/measure)
   │      └── Binacle.Lib.DataGenerator     exe     refs: Lib, Packing, Binacle.Data.Providers, Reporting   (lib/tools)
   │
   └── Binacle.Lib.Data ─────────────────┘   the lib's scenario hub (lib/data)
          refs: Binacle.Data (models, Metrics parser, embedded-resource reader), Binacle.Packing, Binacle.CompactNotation
          embeds lib/data/bischoff-suite, custom-problems and demo-samples under "BischoffSuite.", "CustomProblems.", "DemoSamples."
          embeds lib/data/result-selection under the manifest prefix "ResultSelection."
          embeds lib/data/known-answers (copied from shared/data/known-answers) under the manifest prefix "KnownAnswers."
```

## Projects at a glance

| Project | Kind | References | Sees internals | Role |
|---|---|---|---|---|
| `Binacle.Lib` | library | Packing | grants IVT to `Testing`, `UnitTests`, `Benchmarks.ParallelAlgorithms`, `Benchmarks.ParallelBins` | the algorithms, processors, result selection |
| `Binacle.Lib.Data` | library | Binacle.Data, Packing, CompactNotation | sees Packing's | the three scenario sets with each algorithm's result, result-selection scenarios, known-answers scenarios, and their set classes |
| `Binacle.Lib.Testing` | library | Lib, Binacle.Data, Lib.Data | yes | the one `AlgorithmFactories`, the scenario checks, the benchmark providers |
| `Binacle.Lib.UnitTests` | xUnit exe | Lib, Lib.Testing, Binacle.Data, Lib.Data | yes | algorithm/result unit tests |
| `Binacle.Lib.Benchmarks.Algorithms` | exe (`lib/bench`) | Lib, Lib.Testing, Binacle.Data, Benchmarking | no | the three algorithms, v1 against v2, in three tiers |
| `Binacle.Lib.Benchmarks.ParallelAlgorithms` | exe (`lib/bench`) | Lib, Lib.Testing, Binacle.Data, Benchmarking | yes | Loop against Parallel for `Best`'s race, on the identical bin and items, per core count |
| `Binacle.Lib.Benchmarks.ParallelBins` | exe (`lib/bench`) | Lib, Lib.Testing, Binacle.Data, Benchmarking | yes | Loop against Parallel over many identical bins, one class per algorithm, per core count |
| `Binacle.Lib.Benchmarks.ParallelOverhead` | exe (`lib/bench`) | Lib, Lib.Testing, Binacle.Data, Benchmarking | no | what starting a race costs, with algorithms that do no packing, per core count |
| `Binacle.Lib.Benchmarks.ResultSelection` | exe (`lib/bench`) | Lib, Lib.Data, Benchmarking | no | the three result selectors, v1 against v2 |
| `Binacle.Lib.Benchmarks.Scaling` | exe (`lib/bench`) | Lib, Lib.Testing, Binacle.Data, Benchmarking | no | the three algorithms, v1 against v2, over the item ladder |
| `Binacle.Lib.PackingEfficiency` | exe (`lib/measure`) | Lib, Lib.Testing, Lib.Data, Reporting | no | packs every scenario, writes `lib/results/measurements/` |
| `Binacle.Lib.DataGenerator` | exe (`lib/tools`) | Lib, Packing, Binacle.Data.Providers, Reporting | no | reads the source scenarios through `Binacle.Data.Providers`, runs every algorithm its own factory builds, writes the lib's data into `lib/data/<suite>/` |

`Binacle.Data` above is the shared scenario models project in `shared/data`, `Binacle.Data.Providers` its source sets, and `Benchmarking` is `shared/test/Binacle.Benchmarking`;
`Lib.Data` and `Lib.Testing` are this slice's own.
`Lib.Testing` needs the friend grant because `AlgorithmFactories` constructs the internal algorithm classes.

## Notes

1. **Composition-root rule.** `Binacle.Net` is the only *application* project that references `Binacle.Lib`,
   and only to wire the packer up. The api `Kernel`, the modules and the integration suite reference no lib project
   directly — what they need is the result vocabulary, and that is `Binacle.Packing` in `shared/src`. Keep it
   that way: a new consumer should take `Binacle.Packing`, not `Binacle.Lib`.

   The other projects that reference it are not consumers in the sense this rule is about: the `lib/test/*`
   projects, the `lib/bench/*` projects,
   `lib/measure/Binacle.Lib.PackingEfficiency`, `lib/tools/Binacle.Lib.DataGenerator`, and `vipaq/tools/Binacle.ViPaq.PackedDataGenerator`,
   which is a generator run by hand rather than anything that ships - the one accepted cross-slice reference,
   `$decisions#D9`.

2. **Two data hubs, split by audience.** The shared `Binacle.Data.Providers` holds the source scenarios. Only the
   lib and ViPaq generators reference it; no other `lib` project can reach it. `Binacle.Lib.Data` holds what only this slice reads:
   the generated scenario sets with each algorithm's result and the known answers (folder `Algorithms/`), and
   result selection (`ResultSelection/`), all embedded from `lib/data`. The lib tests, benches and measure read their scenarios from it. It references
   `Binacle.Data` for the models, the `Metrics` parser and the embedded-resource reader, and reads none
   of its scenarios.

3. **The friend grant is what lets `Binacle.Lib.Data` fabricate results.** `Binacle.Packing`'s result models
   have internal constructors; `Binacle.Lib.Data` builds them from compact strings, and uses Packing's internal
   `Dimensions` struct to satisfy `PackedBin`. That grant annotates its existing reference to Packing —
   it does not add an edge, and nothing in `shared` depends on `lib` because of it.

4. **Nothing enforces the abstractions boundary.** Only convention stops an interface under
   `Binacle.Lib/Abstractions/` naming a concrete algorithm (`$lib/decisions#D2`).
