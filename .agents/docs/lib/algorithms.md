---
id: lib/algorithms
description: Packing heuristics (FFD/WFD/BFD) — versions, operation types, trade-offs, and the fit/pack guarantee
verified: 2026-12-16
check: The version directories and their shared file layout match lib/src/Binacle.Lib/Algorithms/; v2 default confirmed in AlgorithmFactory.cs; both early-exit paths still read AlgorithmOperation.Fitting in every heuristic's AlgorithmOperation.cs
also_update:
  - lib/algorithm-factory
paths:
  - "lib/src/Binacle.Lib/Algorithms/**"

---

# Algorithms

## Heuristics

Three heuristics, each with v1 and v2. BFD and WFD also have a test-only v3. Four more are experimental.
`AlgorithmFactory` builds FFD, WFD and BFD at v2. The data generator's internal `GeneratorAlgorithmFactory` builds all seven, and the API offers only the first three:

| Heuristic | Versions |
|---|---|
| First Fit Decreasing (FFD) | v1, v2 |
| Best Fit Decreasing (BFD) | v1, v2, v3 (test only) |
| Worst Fit Decreasing (WFD) | v1, v2, v3 (test only) |
| Anchor Point (AP) | v1 (test only), v2, v3 (test only), all experimental |
| Extreme Point First Fit Decreasing (EPFFD) | v1 (experimental) |
| Extreme Point Best Fit Decreasing (EPBFD) | v1 (experimental) |
| EB-AFIT (EBAFIT) | v1 (experimental) |

Each lives under `lib/src/Binacle.Lib/Algorithms/<Heuristic> v<N>/`, and every version folder holds the same
files:

| File | Holds |
|---|---|
| `Algorithm.cs` | the `internal partial` class, its `Algorithm`/`Version`, and the constructor with its guard clauses |
| `AlgorithmOperation.cs` | `Execute(IOperationParameters)` — the packing loop itself |
| `Bin.cs`, `Item.cs`, `SpaceVolume.cs` | that version's private working types. AP has no `SpaceVolume.cs`: it works from points. AP v3 adds `Grid.cs`. EB-AFIT has `Step.cs`, `Turn.cs` and `Candidate.cs` in its place |

The class is split across the first two on purpose: construction validates and flattens the input, `Execute`
does the work, and a version's loop can be read without the setup around it.
See Algorithm Factory (`$lib/algorithm-factory`) for the concrete class names (`FirstFitDecreasing_v2`, etc.).

Each algorithm has one recorded result per scenario, from one version. `CommonTestingFixture` puts every
factory in `AlgorithmsUnderTest[]` and holds each version to that result, fill included (`$lib/tests`). A version
that packs differently on purpose is listed in `KnownFailing` with its reason - BFD v1 on `OrLibrary_thpack7_45`,
where a tie in item order splits it from v2 and v3. v2 is faster than v1 and allocates less. v3 allocates the same as v2
and was faster on the smoke run (`$lib/findings#F5`).
The API currently uses **v2 for all three heuristics** — this is set in `lib/src/Binacle.Lib/AlgorithmFactory.cs`.
When writing new code, always use the latest shipped version (currently v2).

**v3 is test-only.** No factory under `lib/src/` creates it, so the API cannot run it; the unit tests and the
measure reach it through `AlgorithmFactories` in `lib/test/Binacle.Lib.Testing`. It differs from v2 in
one method: `FindAvailableSpace` scans the free spaces once for the smallest (BFD) or largest (WFD) that fits,
where v2 sorts the list first. A tie goes to the earliest space in the list, as in v1.
**AP v1 and v3 are test-only too**, reached the same way. The public `AlgorithmFactory` does not build AP, EPFFD, EPBFD or
EB-AFIT; only the data generator's internal `GeneratorAlgorithmFactory` does, so the API cannot run them.
AP places items on corner points of the items already packed, not in split free spaces, so it packs
differently from the other three. Items above the floor must rest on other items' tops; the share of the base
that must rest is an internal constructor value, default `DefaultMinimumSupportPercent` in its `Algorithm.cs`,
so the measure can run stricter shares. The other three need no such rule: every space
they cut sits fully on the floor or on one item's top.
AP v2 packs as v1 does at any share, faster: it tries each distinct turn of an item once, and stops going through the points
once none left can end lower than the best spot found.
AP v3 packs as v2 does, and checks a spot for overlap only against items near it: `Grid.cs` splits the bin into cells
about one item across, at most 16 a side, and lists the packed items that reach into each. The support check still
reads every packed item.
**EPFFD** is Crainic, Perboli and Tadei's EP-FFD (2008). Each packed item adds six points: its three corners, each
pushed along the two other axes to the wall or the nearest item face. Items are sorted into bands by the area of
their base as given, each band 10% of the bin's floor, largest band first, tallest first inside a band. Each item
goes to the first point, lowest then furthest back then furthest left, where a turn fits; at a point the first
turn that fits wins. Support is AP's rule and default.
**EPBFD** is the paper's EP-BFD: EPFFD's points, sort and support, with best fit. Each point keeps its residual
space - the distance along each axis to the wall or the nearest item face ahead of it, an estimate. The spot with
the lowest sum of residual space minus the item's side, over the three axes, wins; the first of equals is kept.
A new point's space is worked out against every packed item; an old point's shrinks as each item lands.
**EB-AFIT** is Baltacioglu's layer-building packer (2001). It tries each turn of the bin, so each of its sides
takes a turn as up, and each side of each box as the first layer's thickness. Each pair is one run from an empty
bin, and only the best run is kept. A layer fills left to right from its shallowest step, picking the box whose
height comes closest to the layer's. A box that fits nowhere leaves its gap empty. Each later layer takes the
thickness that suits the boxes left best. Packing tries every run unless one packs every item. Fitting also ends
a run once its empty space is more than the bin's spare room. It has no support rule: a box stands on its
layer's floor, which may be air.
Old versions are kept, and a new version starts as a copy of the latest. Why: `$lib/decisions#D4`.

## Trade-offs

- **FFD** — fast; places each item in the first available space. Not always optimal.
- **WFD** — places each item in the space leaving the most unused room. Useful for spread/distribution,
  but generally slower and less efficient than FFD or BFD.
- **BFD** — places each item in the space leaving the least unused room. Often slightly better packing
  efficiency than FFD or WFD. Middle ground on speed.
- **AP** — tries every point and turn, and keeps the spot whose top ends lowest, then furthest back, then
  furthest left. Slowest of the four.

## Guarantee

When Binacle confirms a bin fits, all items will fit — no false positives (precision = 1).
Heuristics may miss possible fits in rare cases — a negative result is not a guarantee (recall < 1).
This is a deliberate trade-off in favour of speed.

## Operation Types

Set `AlgorithmOperation` (`Binacle.Packing`) on the parameters before calling the algorithm.

- `Fitting` — stops at the first item that does not fit
- `Packing` — keeps going and packs as many items as it can

**Two different things are called "early", and only one of them shows in the result.** Before the loop runs,
`Fitting` checks whether the items outvolume the bin or whether any item is longer than the bin's longest
dimension; either returns straight away with status `EarlyExit` and an `EarlyExitReason`. Inside the loop,
`Fitting` simply breaks on the first item it cannot place, and the result completes normally with unpacked
items and no early-exit reason. Both checks are guarded by `parameters.Operation == AlgorithmOperation.Fitting`,
which is why a packing run always reaches the end (`$api/v3` traces what that costs the v3 contract).

See Fit vs Pack (`$concepts`).
