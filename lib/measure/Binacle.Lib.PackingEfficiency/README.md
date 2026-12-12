# Binacle.Lib.PackingEfficiency

Packs every Bischoff suite scenario with every algorithm version, once, and writes what came out - fill per
algorithm, which won, where any version packs differently, including the test-only v3 of WFD and BFD - as markdown into [`lib/results/measurements/`](../../results/measurements). Not a test:
nothing here passes or fails, and the numbers are deterministic, so the files are tracked and a change in the
packer shows up as a diff.

## 📂 What is in it

| Path | What it is |
|---|---|
| `Program.cs` | Wires the bag, the runner, the reporters and the writer, pointed at `lib/results/measurements/` |
| `Algorithms.cs` | The lists, written out by hand: every version and setting the runner packs, the columns of the fill table and of the support table, the versions each parity section compares |
| `PackingRunner.cs` | Packs every Bischoff scenario with every algorithm version and fills the bag |
| `PackingBag.cs` | What the runner measured; every reporter reads from here |
| `ResultFiles.cs` | The three files and the header sentence they open with |
| `Reporters/` | One class per file: the per-scenario rows, AP's fill at each support share, the scenarios where versions differ |

## 🛠️ How you use it

```
just measure lib
git diff lib/results/measurements
```

Run it after touching an algorithm. A diff is the finding; commit it with the change that caused it.

## ⚠️ What will bite you

It overwrites the tracked files every run. Timings are not measured here on purpose - they vary by machine
and belong in `lib/bench/`.
