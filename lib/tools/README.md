# lib/tools

Generators that write committed data for the lib slice. Run through `just regen`, never by a test.

## 📂 What is in it

| Project | What it does |
|---|---|
| `Binacle.Lib.DataGenerator` | Runs every algorithm, at the version the lib's factory builds, on every scenario and writes the whole problem with its answers; also copies known-answers - see [its README](Binacle.Lib.DataGenerator/README.md) |

## 🛠️ How you use it

```
just regen lib-data
git diff lib/data
```

A diff is the finding: the packer now answers differently.
