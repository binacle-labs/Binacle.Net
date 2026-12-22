# lib benchmark runs

Timing runs worth keeping, copied by hand from `lib/bench`. A run itself is not a measurement - it is one
machine's number on one day - so only runs that say something are kept, and each is kept whole.

Every file is a BenchmarkDotNet report, copied unchanged and renamed to the class that produced it.

## 📂 What is in it

| Folder | What it is |
|---|---|
| [baseline/](baseline) | Every bench class at the shape the code has now. [Its README](baseline/README.md) says which recipe writes each report, at which job, and on which machine. |
| [2026-12-14/](2026-12-14) | The `Smoke_` and `Sample_` reports for AP, EPFFD, EPBFD and EBAFIT, at the same jobs as the baseline's. Same machine, .NET 10.0.16 (SDK 10.0.116), so their times do not compare with the baseline's. |
| [2026-12-15/](2026-12-15) | The `Full_` packing reports for AP, EPFFD, EPBFD and EBAFIT, short job. Same machine and .NET as 2026-12-14. |
| [2026-12-23/](2026-12-23) | The result selection reports, default job, after the smallest-bin rule changed and with cheapest-bin added. Same machine and .NET as 2026-12-14. |

A report sits under its family:

| Family | What it compares |
|---|---|
| `algorithms/` | v2 of each packing algorithm against v1, packing and fitting |
| `parallel-algorithms/` | Racing several algorithms on one bin: one after the other against in parallel, on each pinned core count |
| `parallel-bins/` | Trying one algorithm on several bins: one after the other against in parallel |
| `parallel-overhead/` | What parallelising costs on its own, with algorithms that do no packing |
| `result-selection/` | v2 of each result selector against v1 |
| `scaling/` | Packing time against item count, every algorithm in both versions |

## 📊 How to read a report

- **`Mean` compares nothing outside its own file.** Another file, another machine or another .NET version
  makes it a different number. The report header names the machine and the runtime.
- **`Ratio` and `Allocated` compare anywhere.** `Ratio` is each row against the baseline row of its group,
  which is the bold one. `Allocated` is bytes and does not care which machine ran it.
- **`RatioSD` is how much that ratio wobbled.** A ratio that moved by less than its own `RatioSD` did not move.
- **Loop against Parallel only holds on the same core count.** A 12-core result says nothing about 4 cores.

## 🛠️ How a run gets kept

By hand. A run writes into the project's own `BenchmarkDotNet.Artifacts/results/`, which git ignores, and the
next run of the same class overwrites it there - so copy it before running again.

```
just bench lib-algorithms-smoke    # run it; the report lands in the project's artifacts folder
```

Copy the report into `<folder>/<family>/`, named for its class. `baseline/` holds the runs up to 2026-10-05;
a later run sits in a folder named for its date.

## ⚠️ What will bite you

**Keep a run only when it changed something.** A ratio counts as moved when it moves by more than its own
`RatioSD` and by at least 5 percent, or when `Allocated` changes. Anything smaller is the machine breathing.
The 5 percent is a working number.
A report that gained a column a results file reads counts as changed too.

**A new machine invalidates the times, not the ratios.** The times in `baseline/` stop being a fair target,
while every `Ratio` and `Allocated` still holds.
