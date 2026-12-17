# Known Answers

Small problems whose correct packing is known by arithmetic: the volumes add up, or the box cannot fit. Every
algorithm must give the same answer. No answer comes from the code under test, so a packer that is wrong cannot
make a wrong answer look right.

This is source, written by hand. `just regen lib-data` copies it, byte for byte, to `lib/data/known-answers`,
which is what the lib unit tests read.

## 📂 What is in it

| File | What it holds |
|---|---|
| `exact-fit.json` | Boxes that fill the bin to exactly 100% (single box, cubes, tiling, column, turn), and one cube too many |
| `no-fit.json` | A box larger than the bin |

## 🧾 Format

A JSON array of problems, in the compact form of [custom-problems](../custom-problems/README.md), with a single
`ExpectedResult` for the problem:

```json
{
  "Name": "Cubes_5x5x5-8_FillBin_10x10x10",
  "Bin": "10x10x10",
  "Metrics": "1000 1000 8 100.00",
  "ExpectedResult": "FullyPacked 100.00",
  "Items": ["5x5x5 [8]"]
}
```

- `Metrics` - `ItemsVolume BinVolume ItemsCount Percentage`, where the percentage is items volume over bin
  volume, so it can pass 100.
- `ExpectedResult` - `<PackingStatus> <fill>`: the status and the share of the bin the packing fills, in percent.

## 🛠️ How you use it

Edit a file here, then run `just regen lib-data` from the repo root. A new file is copied and embedded on its
own.
