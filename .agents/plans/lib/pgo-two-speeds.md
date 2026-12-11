---
description: Some bench processes run slow from start to end because of tiered PGO, and one process per case hides it; a code fix was tried and did not hold. On one core the image starts at a third of its speed and catches up once tiering is done
state: idea
waits-on: "nobody - it is an idea"
horizon: undecided
paths:
  - "lib/src/Binacle.Lib/Algorithms/**"
  - "lib/bench/**"
  - "vipaq/bench/**"
---

# Slow processes under tiered PGO

BenchmarkDotNet runs each case in one process. Now and then a whole process runs slow, with a tight StdDev, and
the report cannot show it. Every kept BFD time may be one. Taken out of the measured-results plan on 2026-09-28:
too much to chase now.

## What is known - measured 2026-09-27 and 2026-09-28

- **The cause is tiered PGO.** With `DOTNET_TieredPGO=0` every process runs at one speed. PGO off is no fix:
  every time is about twice as slow and allocates more.
- **BFD v2** on the racing bench: about 1 process in 20 slow, about 1.7× slower. The three-algorithm `Loop`
  runs slow on every case, and PGO off removes that too.
- **The sort is not the whole cause.** The test-only BFD v3 has no sort in its loop and still splits: about 2
  processes in 5 run 1.2× to 1.4× slower.
- **ViPaq** once moved with no code change; 20 processes with PGO on did not repeat it.

The numbers and the reports are in the lib findings record, and in the gitignored `BenchmarkDotNet.Artifacts/`
folders `pgo-*`, `v3-proof` and `v3-spread*` of the racing, algorithms and ViPaq benches.

## The image on one core - measured 2026-12-08

The published `3.2.0` image, as a new user runs it, on a Debian 13 VM. Pack requests from 8 clients for 30 s,
a quarter of them 630 items with FFD, the rest 24. Requests a second:

| | As shipped | `DOTNET_TieredCompilation=0` | `DOTNET_TieredPGO=0` |
|---|---|---|---|
| 1 vCPU | 184 | 557 | 256 |
| 2 vCPU | 1,389 | 1,046 | 1,220 |

- **On one core the image runs at a third of its speed for its first 30 s of load.** It spends about 5 ms of CPU a request; with tiering
  off, about 1.6 ms. The garbage collector is not it - `DOTNET_gcServer=1` changed nothing.
- **On two cores the shipped setting is the fastest.** The PGO-tuned code beats both switches, so no single
  setting wins on both.
- **One core catches up.** Over a 300 s load, as shipped: 758 a second, about 1.1 ms of CPU a request - the
  same as on two cores, and faster than with tiering off. It is slow only until the background tier-up,
  which has no free core to run on, is done. No setting is needed for a server that stays up.
- **The one-at-a-time times are of unoptimized code.** With tiering off, a 630-item batch takes half as long
  on one core: FFD 8 ms against 17, WFD 62 against 139. A warm-up of one request does not reach tier 1.

## Two ways, not exclusive

- **Find the code PGO tunes badly.** Compare the JIT output of a fast and a slow process
  (`DOTNET_JitStdOutFile`, `DOTNET_JitDisasmSummary`). Left in a v3 process that a guess could get wrong: the
  item `Array.Sort` with a lambda, `List.Remove` on a class, the LINQ `Where` over the items.
- **Make the benches show it.** Run each case in several processes (`--launchCount`), so a slow process shows
  as disagreement. Every run takes that many times longer.

It matters most where a small difference decides something: a racing or bins drop point, a cost function.

## Done when

- [ ] The code PGO tunes badly is found and fixed, or the bench recipes run each case in several processes.
      **By eye.** A run of one BFD case in many processes splits no more than 1.3×, or the recipes pass
      `--launchCount`.
