# Custom Problems

Hand-authored packing problems, read through `Binacle.Data.Providers` by the lib data
generator, which writes `lib/data/custom-problems`, and by the ViPaq packed-data generator, which packs them into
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
  "Items": ["5x5x5 [1]"]
}
```

- `Bin` - `LxWxH`; `Items` - `LxWxH [Quantity]` (types with a count, no coordinates).
- `Metrics` - `ItemsVolume BinVolume ItemsCount Percentage` (totals, not packed amounts).

`Metrics` is pure arithmetic over `Bin` + `Items`. These problems are authored, not converted from a source.
This folder is the single source:
`Binacle.Data.Providers` embeds these files directly (via `Link`/`LogicalName` in its csproj) under the
manifest name `Binacle.Data.Providers.CustomProblems.<file>`, so there is no separate copy.
