---
id: lib/result-selection
description: IResultSelector, IResultSelectionStrategy, ICostedResultSelectionStrategy, and the four selection strategies — scoring rules, tie-breaking, and how tests verify them
verified: 2026-12-23
check: Strategy class names, scoring rules and the strict > comparison match lib/src/Binacle.Lib/ResultSelection/; the DI registration matches api/src/Binacle.Net/ExtensionMethods/ServiceCollectionExtensions.cs; the fixture signature and Scenario members match lib/test/Binacle.Lib.UnitTests/ResultSelectionTestingFixture.cs and lib/data/Binacle.Lib.Data/ResultSelection/Scenario.cs
also_update:
  - api/service
paths:
  - "lib/src/Binacle.Lib/ResultSelection/**"

---

# Result Selection

## Interfaces

`IResultSelector` is what `BinacleService` calls. It has four methods:

```csharp
OperationResult BestAlgorithm(IDictionary<string, OperationResult> results)
OperationResult SmallestBin(IDictionary<string, OperationResult> results)
OperationResult BestBin(IDictionary<string, OperationResult> results)
OperationResult CheapestBin<TBin>(IDictionary<string, OperationResult> results, IReadOnlyList<TBin> bins)
```

The first three delegate to an `IResultSelectionStrategy`:

```csharp
IResultSelectionStrategy.Select(IDictionary<string, OperationResult> results) → OperationResult
```

`CheapestBin` delegates to an `ICostedResultSelectionStrategy`, which takes the bins as well. A result does not carry
its bin's cost, so the strategy reads it from the bins, matched by ID. `TBin` is `IWithReadOnlyID` and
`IWithReadOnlyCost` (`decimal Cost`, in `lib/src/Binacle.Lib/Abstractions/`), so a bin with no cost does not compile.

**`_v1` is the LINQ version and `_v2` the raw loop**, for every strategy. They exist to be compared
(`$lib/decisions#D10`), so do not move code they would share into a helper.

Every `_v2` strategy: throws `ArgumentException` if the dictionary is empty; returns immediately if it has
one entry. The `_v1` strategies carry no such guard.
Called by `LoopMultiAlgorithmBinProcessor` (per bin) and by `BinacleService` — see `$lib/processors`.

`OperationResultStatus` includes `Unknown = -1` as a sentinel default. **None of the strategies checks
for it** — they only ever test `== FullyPacked`, so an `Unknown` result carrying a high percentage would score
like any other partial one. They are safe only because no result leaves the builder as `Unknown`
(`$lib/result-building`). Keep that in mind before you make one reachable.

## DI Registration

Registered as a singleton with v2 for every strategy. This registration lives in the **API** project
(`api/src/Binacle.Net/ExtensionMethods/ServiceCollectionExtensions.cs`), not in `lib/`:

```csharp
services.AddSingleton<IResultSelector>(sp => new ResultSelector(
    bestBin:       new BestBin_v2(),
    smallestBin:   new SmallestBin_v2(),
    bestAlgorithm: new BestAlgorithm_v2(),
    cheapestBin:   new CheapestBin_v2()
));
```

## Strategies

### BestAlgorithm_v2

Used by: `BinacleService.SingleBinAsync` (auto-select) and `LoopMultiAlgorithmBinProcessor` (per bin).

Scoring: `score = (FullyPacked ? 1000 : 0) + PackedItemsVolumePercentage`

Picks the highest score. The +1000 bonus means any fully-packed result always beats a partial one.

**On an exact tie the first entry wins**, and `BestBin_v2` compares the same way. The test is
`score > bestScore`, strictly, so a later result never displaces an equal earlier one — which means the answer
depends on the dictionary's enumeration order. In practice that is insertion order: the processors only ever
add, and a `Dictionary<,>` with no removals enumerates in insertion order. So a tie between two heuristics
resolves to whichever came first in the factory's algorithm array — FFD, WFD, BFD on the single-bin path,
FFD, BFD on the multi-bin one (`$lib/processors`). **`Dictionary<,>` does not promise that order**, so treat
it as what happens today rather than as a contract; if a tie ever has to resolve a particular way, the
strategy has to say so itself.

### SmallestBin_v2

Used by: `BinacleService.SmallestBinAsync`.

Priority order:
1. FullyPacked beats non-FullyPacked
2. Among same status: higher `PackedItemsVolumePercentage` wins - the bin that took the most of the order
3. Tie on that: smaller bin volume wins

Among fully-packed results step 2 always ties at 100, so the smallest bin wins.

**Do not drop step 1 as redundant.** The percentage is rounded to two decimals, so a bin that left one tiny item
out can read 100 and would beat a larger bin that took everything.

`fit/smallest-bin` runs this strategy too. For a bin that failed a fit the percentage only says how far the run
got (`$api/v4`), so the bin that comes back with a "no" carries no meaning.

### BestBin_v2

Same scoring as `BestAlgorithm_v2` but uses `PackedBinVolumePercentage` instead of `PackedItemsVolumePercentage`.

Used by: `BinacleService.BestBinAsync`, behind `pack/best-bin` and `pack/best-bin/{preset}` (`$api/v4`).

It agrees with `SmallestBin_v2` whenever some bin packs fully: the +1000 bonus puts fully-packed results first
in both, and among those the least roomy bin is also the most filled. They diverge only when nothing packs
fully — this one then takes the highest utilization, `SmallestBin_v2` the bin that took the most of the order.

### CheapestBin_v2

Used by: `BinacleService.CheapestBinAsync`, behind `pack/cheapest-bin` (`$api/v4`).

Priority order:
1. FullyPacked beats non-FullyPacked
2. Among same status: higher `PackedItemsVolumePercentage` wins
3. Tie on that: lower cost wins
4. Tie on that: smaller bin volume wins

`SmallestBin_v2` with the cost put before the volume, and step 1 is there for the same reason. When nothing packs
fully, the bin that took the most wins even if it costs the most.

## How tests verify selection

Each test resolves its scenario through its own set's `DataProvider.GetByName(scenarioName)` (from JSON
test data under `lib/data/result-selection/`, embedded by `lib/data/Binacle.Lib.Data` under the manifest
prefix `ResultSelection.` — see `$lib/tests`). The same files and names are the columns of
`lib/bench/Binacle.Lib.Benchmarks.ResultSelection`.

`ResultSelectionTestingFixture.Select(scenario, strategy, resultSelector)` then takes:
- that scenario
- the strategy to test
- a key extractor: `x => x.AlgorithmInfo.GetAlgorithmIdentifierName()` for BestAlgorithm,
  or `x => x.Bin.ID` for BestBin / SmallestBin / CheapestBin

Each `Scenario` carries a `Name`, a `Results` dictionary parsed from compact strings by
`OperationResultHelper.ParseManyFromCompactStrings`, and the `ExpectedResult` key.
A `CheapestBin` scenario also has `Costs`, one per bin. Its `Select` overload builds a `TestCostedBin`
(`lib/test/Binacle.Lib.Testing`) from each and passes them on.
`Select` calls `Select()` on the strategy and extracts the key; the test itself asserts it equals
`ExpectedResult`, so the comparison stays visible in the test body.
