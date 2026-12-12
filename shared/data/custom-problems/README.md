# Custom Problems

Hand-authored packing problems, read through `Binacle.Data` by the lib tests, measure and bench projects and the
api integration tests, and by the ViPaq packed-data generator, which packs them into
`vipaq/data/packed/custom-problems/`.

Unlike the Bischoff suite these have no OR-Library origin. They are small, deliberately-shaped cases we
wrote to cover specific behaviours (a box that just fits, a tight multi-item pack, and so on). Grouped into:

- `baseline.json` - simplest sanity cases.
- `simple.json` - small straightforward packs.
- `complex.json` - harder, mixed cases.

## 🧾 Format

Same compact scenario format as the [Bischoff suite](../bischoff-suite/README.md):

```json
{
  "Name": "Baseline_5x5x5-1_FitsIn_60x40x10",
  "Bin": "60x40x10",
  "Metrics": "125 24000 1 0.5",
  "Result": {
    "FFD": "FullyPacked FullyPacked",
    "WFD": "FullyPacked FullyPacked",
    "BFD": "FullyPacked FullyPacked"
  },
  "Items": ["5x5x5 [1]"]
}
```

- `Bin` - `LxWxH`; `Items` - `LxWxH [Quantity]` (types with a count, no coordinates).
- `Metrics` - `ItemsVolume BinVolume ItemsCount Percentage` (totals, not packed amounts); `Result` - keyed by
  algorithm, each key holding a `{PackingStatus} {FittingStatus}` pair.

`Metrics` is pure arithmetic over `Bin` + `Items`. `Result` is the **expected** outcome the tests assert against,
hand-set per case (these problems are authored, not converted from a source). Every problem here is small
enough that every algorithm lands on the same answer, so each names the same pair once per algorithm. This folder
is the single source:
`Binacle.Data` embeds these files directly (via `Link`/`LogicalName` in `Binacle.Data.csproj`) under the
manifest name `Binacle.Data.CustomProblems.<file>`, so there is no separate copy.
