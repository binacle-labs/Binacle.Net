# Demo Samples

The demo site's sample set, converted to the compact scenario format. One entry per bin per
sample. Read through `Binacle.Data.Providers` by the lib data generator, which writes
`lib/data/demo-samples`, and by ViPaq, which packs them into placed
results under `vipaq/data/packed/demo-samples/`.

**This folder is the source. The demo reads from it, not the other way round.** Each file is one sample: its
entries are that sample's bins, and every entry repeats the same items. The file name carries the order, and
`00-two-winners.json` is the one the demo page opens on - numbered `00` so it sorts first without renaming the
rest.

`just regen demo-samples` reassembles these files into `shared/packages/apps/src/custom-sizes/sample-data.ts`,
which the demo imports. A file whose entries disagree on their items fails that run rather than being taken
from the first entry.

**Hand-authored.**

## 🧾 Format

Same compact format as the [Bischoff suite](../bischoff-suite/README.md) and
[custom problems](../custom-problems/README.md):

```json
{
  "Name": "DemoSample_03_ThreeAnswers_60x40x20",
  "Bin": "60x40x20",
  "Metrics": "23400 48000 13 48.75",
  "Items": ["12x10x15 [5]", "18x10x12 [4]", "8x15x12 [4]"]
}
```

`Metrics` is arithmetic over `Bin` + `Items`, so it needs no packer. What each algorithm returns for a sample is
not here: it is generated into `lib/data/demo-samples` by `lib/tools/Binacle.Lib.DataGenerator`. Those answers
are the packer's own output, recorded - a regression baseline that catches a change in behaviour and proves
nothing about correctness.
