---
id: lib
description: Binacle.Lib — the algorithm layer, the only project in lib/src
verified: 2026-12-16
check: The src project and the lib/data paths match lib/
also_update:
  - lib/tests
  - shared
paths:
  - "lib/**"
---

# Lib

If you don't know where to start, read `$lib/processors` first.

One src project:

- `lib/src/Binacle.Lib` — the algorithm code, processors and result selection. Its `Abstractions/` folder holds
  the engine interfaces; the vocabulary a caller needs is `Binacle.Packing`, in `shared/src`.

Plus, in this slice: `lib/data/Binacle.Lib.Data` (the data project the lib tests read: the generated sets, result selection, known answers), `lib/data/result-selection` and
`lib/data/known-answers` (a generated copy of `shared/data/known-answers`; the fixtures it embeds). The data generator, `lib/tools/Binacle.Lib.DataGenerator`, writes `lib/data/bischoff-suite`, `lib/data/custom-problems` and `lib/data/demo-samples`: one JSON per source file, each entry the whole scenario plus `Results` (one string per algorithm: packing result, then fitting result), at the version its own internal `GeneratorAlgorithmFactory` builds. `just regen lib-data` runs it, and also copies `shared/data/known-answers` to `lib/data/known-answers`.

## Docs

- Models (`$lib/models`) — Bin, Item, IWith* interfaces, packed/unpacked result types
- Algorithms (`$lib/algorithms`) — heuristics, versions, operation types
- Algorithm Factory (`$lib/algorithm-factory`) — IAlgorithmFactory, DI registration, how tests construct algorithms
- Processors (`$lib/processors`) — IAlgorithmProcessor, bin processors, factories, algorithm sets per path
- Result Building (`$lib/result-building`) — OperationResultBuilder, status rules, volume percentages
- Result Selection (`$lib/result-selection`) — BestAlgorithm, SmallestBin, BestBin, CheapestBin strategies and scoring
- Lib Tests (`$lib/tests`) — unit, measure and benchmark projects, AlgorithmFactories, fixtures

## Related Tests

The test, measure and bench projects, and the recipe that runs each, are in Lib Tests (`$lib/tests`). Shared
(`$shared`) holds the scenario data format and providers.

## Notes

- One custom exception: `DimensionException` in `lib/src/Binacle.Lib/Exceptions/` — use it rather than inventing new types.
- Guard clauses live in `lib/src/Binacle.Lib/GuardClauses/` (Null, NullOrEmpty, Dimensions, Volume, Quantity).

## Dependencies

The composition-root rule (only `Binacle.Net` references the packer) and the two data hubs are in
`$lib/dependencies`.

## Concepts

This slice implements Fit vs Pack (`$concepts`).
