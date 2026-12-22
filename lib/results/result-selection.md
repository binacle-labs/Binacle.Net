# Result selection

What picking the result costs once packing is done, v2 against v1. Each selector runs on a few hand-made
cases, not on the Bischoff problems.

## 📊 Time and memory

Mean time per pick, in ns. "v2 ÷ v1" is v2's mean time divided by v1's: below 1 means v2 is faster.

### 📈 Best algorithm

| Case | v1 (ns) | v2 (ns) | v2 ÷ v1 | v1 memory | v2 memory |
|---|---|---|---|---|---|
| one full winner | 4.0 | 5.9 | 1.49 | 24 B | 24 B |
| all full, first wins | 3.4 | 5.9 | 1.72 | 24 B | 24 B |
| all partial | 25.2 | 5.9 | 0.23 | 152 B | 24 B |

### 📈 Best bin

| Case | v1 (ns) | v2 (ns) | v2 ÷ v1 | v1 memory | v2 memory |
|---|---|---|---|---|---|
| one full winner | 32.1 | 6.2 | 0.19 | 208 B | 24 B |
| all full, fullest wins | 37.8 | 6.0 | 0.16 | 208 B | 24 B |
| all partial | 52.9 | 6.1 | 0.11 | 336 B | 24 B |
| 20 bins, half full | 88.8 | 24.0 | 0.27 | 208 B | 24 B |

### 📈 Smallest bin

| Case | v1 (ns) | v2 (ns) | v2 ÷ v1 | v1 memory | v2 memory |
|---|---|---|---|---|---|
| one full winner | 32.2 | 6.9 | 0.21 | 208 B | 24 B |
| two full, smallest wins | 32.5 | 7.1 | 0.22 | 208 B | 24 B |
| all partial, most wins | 73.7 | 7.2 | 0.10 | 528 B | 24 B |
| all partial, tie on most | 74.5 | 7.2 | 0.10 | 528 B | 24 B |
| partial reads 100 | 31.4 | 6.8 | 0.22 | 208 B | 24 B |
| none packed, smallest wins | 70.9 | 7.2 | 0.10 | 528 B | 24 B |
| 20 bins, half full | 71.9 | 32.3 | 0.45 | 208 B | 24 B |

v2 is slower than v1 in two best-algorithm cases: "one full winner" by 1.9 ns and "all full, first wins" by
2.5 ns.

## 📂 Where the numbers come from

The reports in [benchmarks/2026-12-23/result-selection/](benchmarks/2026-12-23/result-selection), default job,
BenchmarkDotNet on an AMD Ryzen 9 9900X, .NET 10.0.16.
