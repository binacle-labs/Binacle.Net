# Bischoff Suite

Converted **Bischoff & Ratcliff (BR)** container-loading instances, read through `Binacle.Data.Providers` by the
lib data generator, which writes `lib/data/bischoff-suite`, and by the ViPaq
packed-data generator, which
packs them into `vipaq/data/packed/bischoff-suite/`.

- **Source:** [`../or-library/`](../or-library/README.md) raw `thpack1..7.txt`.
- **Origin:** E.E. Bischoff and M.S.W. Ratcliff, "Issues in the development of Approaches to Container
  Loading", OMEGA vol. 23 no. 4 (1995), pp. 377-390, the "BR instances" (BR1-BR7).
- **Scope:** `thpack1`-`thpack7` **only**. `thpack8` (Loh & Nee, 1992) and `thpack9` (Ivancic et al., 1989,
  multi-container) are different sources/problems and are excluded. See the raw data README.

## 🧾 Format

One file per `thpack`, a JSON array of scenarios in the compact scenario format:

```json
{
  "Name": "OrLibrary_thpack1_1",
  "Bin": "587x233x220",
  "Metrics": "29736390 30089620 112 98.83",
  "Items": ["108x76x30 [40]", "110x43x25 [33]", "92x81x55 [39]"]
}
```

- `Bin` - `LxWxH`.
- `Items` - `LxWxH [Quantity]`, item **types** with a count (not placed items; no coordinates).
- `Metrics` - `ItemsVolume BinVolume ItemsCount Percentage` (totals over all item types, and their volume
  ratio, **not** packed amounts).
`Metrics` is pure arithmetic over `Bin` + `Items`, so the converter needs no packer and has no dependency on
the packing algorithms.

This folder is the single source. The converter writes **here**, and `Binacle.Data.Providers` embeds these files
directly (via `Link`/`LogicalName` in its csproj) under the manifest name
`Binacle.Data.Providers.BischoffSuite.<file>`. There is no separate copy. The tests therefore
run on the converter's 2-decimal `Metrics` % normalization for thpack5-7.
