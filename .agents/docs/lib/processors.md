---
id: lib/processors
description: IAlgorithmProcessor, IBinProcessor, and IMultiAlgorithmBinProcessor — their factories and which algorithms each execution path uses
verified: 2026-11-19
check: Interface names and full Process() signatures, cancellation token included, match lib/src/Binacle.Lib/Abstractions/; the algorithm sets match AlgorithmProcessorFactory.Create and BinProcessorFactory.CreateMultiAlgorithm; the result-selection table matches which selector methods BinacleService actually calls; a grep for the three Parallel* types shows no factory returning one; each takes maxDegreeOfParallelism and no other knob, defaulting to ParallelLimits.Degree
also_update:
  - api/service
paths:
  - "lib/src/Binacle.Lib/AlgorithmProcessing/**"
  - "lib/src/Binacle.Lib/BinProcessing/**"

---

# Processors

## Two axes

Pick the right processor by bins × algorithms:

| | One algorithm | Many algorithms |
|---|---|---|
| **One bin** | `IAlgorithmProcessor` (explicit) | `IAlgorithmProcessor` (auto — via `AlgorithmProcessorFactory`) |
| **Many bins, one algorithm** | `IBinProcessor` → `LoopBinProcessor` | — |
| **Many bins, many algorithms** | — | `IMultiAlgorithmBinProcessor` → `LoopMultiAlgorithmBinProcessor` |

`IBinProcessor` and `IMultiAlgorithmBinProcessor` are separate interfaces.
`IBinProcessor.Process` takes an explicit `Algorithm` argument; `IMultiAlgorithmBinProcessor.Process` does not.

## What it does

`IAlgorithmProcessor` runs multiple algorithms against a single bin and returns all results.

```csharp
IAlgorithmProcessor.Process<TBin, TItem>(
    bin, items, parameters, CancellationToken cancellationToken = default)
    → IDictionary<string, OperationResult>
```

All three `Process` methods take the same trailing optional token, and all three constrain
`TBin : class, IWithID, IWithReadOnlyDimensions` and
`TItem : class, IWithID, IWithReadOnlyDimensions, IWithQuantity`.

**What the key is depends on which processor produced the dictionary**, and both shapes are
`IDictionary<string, OperationResult>`, so the compiler will not tell you which one you are holding:

| Processor | Key |
|---|---|
| `IAlgorithmProcessor` | algorithm identifier name — `"FFD_v2"`, from `GetAlgorithmIdentifierName()` |
| `IBinProcessor`, `IMultiAlgorithmBinProcessor` | the bin's `ID` |

`GetAlgorithmIdentifierName()` has two halves: the `IPackingAlgorithm` extension in
`lib/src/Binacle.Lib/ExtensionMethods/PackingAlgorithmExtensions.cs` delegates to the `AlgorithmInfo` one in
`Binacle.Packing`, so an instance and a result can never format the same algorithm differently.

## Cancellation is between units, not inside one

**The three `Loop` processors** call `ThrowIfCancellationRequested()` at the top of their loop and nowhere
else — `LoopAlgorithmProcessor`, `LoopBinProcessor` and `LoopMultiAlgorithmBinProcessor`, which are the only
ones a factory returns. A cancelled token stops the next algorithm or the next bin; it never interrupts a
packing run in progress. **The `Parallel` variants do not call it**; they pass the token to `Parallel.For`
through `ParallelOptions`, which stops starting new units once it is cancelled. Nothing the API runs reaches
them (see *Parallel variants* below). One bin's run is short - microseconds on the benchmark problems
(`$lib/findings`) - so stopping it mid-run would save almost nothing.

## LoopAlgorithmProcessor

The only active implementation. Takes an array of `Algorithm` values and runs each in order using `IAlgorithmFactory`.

## Factories

> The `services.AddSingleton<...>` registrations shown below live in the **API** project
> (`api/src/Binacle.Net/ExtensionMethods/ServiceCollectionExtensions.cs`), not in `lib/`. The factory classes
> themselves are in `lib/src/Binacle.Lib/`.

### AlgorithmProcessorFactory

`Create(int itemCount)` returns a `LoopAlgorithmProcessor` with **FFD + WFD + BFD**. Used by
`BinacleService.SingleBinAsync(bin, items, params)`.

```csharp
services.AddSingleton<IAlgorithmProcessorFactory, AlgorithmProcessorFactory>();
```

### BinProcessorFactory

Creates bin-level processors. Two factory methods:

| Method | Returns | Algorithms used |
|---|---|---|
| `Create(binCount, itemCount)` | `LoopBinProcessor` | One explicit algorithm (caller provides it) |
| `CreateMultiAlgorithm(binCount, itemCount)` | `LoopMultiAlgorithmBinProcessor` | **FFD + BFD only** (no WFD) |

`LoopMultiAlgorithmBinProcessor` runs its inner `LoopAlgorithmProcessor` on each bin and applies
`IResultSelector.BestAlgorithm` to pick one result per bin.

```csharp
services.AddSingleton<IBinProcessorFactory, BinProcessorFactory>();
```

**Both factories ignore their count arguments today.** `itemCount` and `binCount` are on the interfaces so a
factory can pick a parallel processor above some threshold, and nothing picks one yet — see Parallel variants
below. Pass the real counts anyway; the day a threshold lands, every call site is already correct.

## Algorithm sets — important distinction

| Used by | Algorithms |
|---|---|
| `AlgorithmProcessorFactory` (single bin, auto) | FFD + WFD + BFD |
| `BinProcessorFactory.CreateMultiAlgorithm` (multi bin, auto) | FFD + BFD |

WFD is left out of the multi-bin path. Why is in `$lib/decisions#D1`.

## Diagnostics

Every processor starts a span on `Diagnostics.ActivitySource` (`Binacle.Lib`, `lib/src/Binacle.Lib/Diagnostics.cs`)
through `StartProcessorActivity`, which sets `binacle.lib.processor` (`loop` or `parallel`) and
`binacle.packing.operation` (`fit` or `pack`). A new processor does the same:

```csharp
using var activity = Diagnostics.ActivitySource
	.StartProcessorActivity("process bins", DiagnosticsTags.Loop, parameters.Operation);
```

| Span | Started by |
|---|---|
| `process algorithms` | `LoopAlgorithmProcessor`, `ParallelAlgorithmProcessor` |
| `process bins` | `LoopBinProcessor`, `ParallelBinProcessor` |
| `process multi_algorithm_bins` | `LoopMultiAlgorithmBinProcessor`, `ParallelMultiAlgorithmBinProcessor` |
| `build result` | `OperationResultBuilder`, once per result. Tags `binacle.packing.result.algorithm` and `.status` |

Tags are set only when a listener sampled the span, so with no listener the hot path builds nothing.
`DiagnosticsTags` holds the lib's own copy of the API's values; `api/test/Binacle.Net.UnitTests/Tests/LibTracingTagTests.cs`
fails if they drift. The spans are tested in `lib/test/Binacle.Lib.UnitTests/Tests/TracingTests.cs`.
The API does not collect this source unless told to (`$api/modules/diagnostics`, OpenTelemetry).

## Result Selection

After processors produce results, `IResultSelector` picks one. Quick reference:

| Strategy | Used by |
|---|---|
| `BestAlgorithm` | `SingleBinAsync` auto-select; `LoopMultiAlgorithmBinProcessor` per bin |
| `SmallestBin` | `SmallestBinAsync` — picks smallest successful bin |
| `BestBin` | `BestBinAsync` — the v4 `pack/best-bin` routes |
| `CheapestBin` | `CheapestBinAsync` — the v4 `pack/cheapest-bin` route |

See `$lib/result-selection` for scoring rules and how tests verify each strategy.

## Parallel variants

`ParallelAlgorithmProcessor` (`lib/src/Binacle.Lib/AlgorithmProcessing/`) and `ParallelBinProcessor` /
`ParallelMultiAlgorithmBinProcessor` (`lib/src/Binacle.Lib/BinProcessing/`) exist, and **no factory returns
one** — so nothing the API runs ever reaches them. `ParallelAlgorithmProcessor` is constructed directly by
`lib/bench/Binacle.Lib.Benchmarks.ParallelAlgorithms`, which measures it against the `Loop` version.
`ParallelBinProcessor` is constructed by one cancellation test in `lib/test/Binacle.Lib.UnitTests`, and both it
and `ParallelAlgorithmProcessor` by `lib/bench/Binacle.Lib.Benchmarks.ParallelOverhead`.

**`ParallelMultiAlgorithmBinProcessor` is constructed by nothing at all** — the only file that names it is its
own. It is unreachable code with a public type, not a measured alternative. Whether any of them should be
wired in is an open question with measured evidence behind it (`$lib/decisions#O1`); do not settle it as a
local change.

### The one knob all three take

Each takes an optional `maxDegreeOfParallelism`, and nothing else. It reaches `Parallel.For` and, through
`ParallelLimits.ConcurrencyLevel`, sizes the result dictionary's lock array.

**Left out, it defaults to `ParallelLimits.Degree` — `min(work items, Environment.ProcessorCount)`, never below
1.** The algorithm processor resolves that in its constructor, where the algorithms are known; the two bin
processors resolve it per call, where the bin count is.

The default is a **cap, not a decision**: whether to parallelise at all belongs to the factory, and no
processor branches to a loop on its own. What the cap prevents is `Parallel.For` handing work to a thread that
cannot run — one work item, or one CPU — which measures many times dearer than not parallelising. Pass
`ParallelLimits.NoLimit` (`-1`) to lift it; `ParallelOverhead` does, because an uncapped dispatch is the thing
it measures.

There is no `concurrencyLevel` argument. There was, it reached only the dictionary, nothing ever passed it, and
its default restated `ConcurrentDictionary`'s own while also switching off lock-array growth.
