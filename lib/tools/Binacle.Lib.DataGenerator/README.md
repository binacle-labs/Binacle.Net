# Binacle.Lib.DataGenerator

Records what every algorithm returns, so tests can compare against it later.

It reads `bischoff-suite`, `custom-problems` and `demo-samples` from `shared/data` through the providers in
`Binacle.Data.Providers`, never the files themselves. It runs every algorithm for packing and for fitting, and writes one file
per source file into `lib/data/<suite>/`, with the same file name as in `shared/data/<suite>/`. It also copies `shared/data/known-answers/` to
`lib/data/known-answers/` byte for byte.

## 📂 What it writes

`lib/data/bischoff-suite/`, `lib/data/custom-problems/`, `lib/data/demo-samples/` and `lib/data/known-answers/`.
Each entry is the whole problem, with `Bin`, `Metrics` and `Items` copied as the source writes them, and
`Results`, one string per algorithm:

```json
{
  "Name": "OrLibrary_thpack1_1",
  "Bin": "587x233x220",
  "Metrics": "29736390 30089620 112 98.83",
  "Results": {
    "FFD": "PartiallyPacked 80.95 PartiallyPacked 80.95",
    "WFD": "PartiallyPacked 76.04 PartiallyPacked 76.04"
  },
  "Items": [
    "108x76x30 [40]",
    "110x43x25 [33]"
  ]
}
```

Each value is `<packing> <fitting>`, and each half is `<Status>[-<EarlyExitReason>] <fill>`, the fill in percent with two decimals. Known-answers
files are not run; they are copied as they are.

## 🛠️ How it decides

- One version per algorithm: the one `GeneratorAlgorithmFactory` builds. The lib's public factory builds only FFD, WFD and BFD; this internal one builds all seven. It does not compare versions.
- It runs every value of the `Algorithm` enum. If the factory cannot build one, the run stops.
- It prints how many scenarios each suite wrote.

```
just regen lib-data
```

## ⚠️ What will bite you

A new version changes the data only once the factory builds it. Same input, same bytes out.

Each run first deletes every `.json` in the folders it writes; the READMEs stay. A deleted source leaves no
output behind, and a `.json` put there by hand is lost.
