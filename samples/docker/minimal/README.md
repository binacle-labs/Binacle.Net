# Minimal

**The smallest thing that answers.** The API on port 8080 with your own bin set, and nothing else switched on:
no Swagger UI or Scalar UI, no web UI, no health checks, no accounts.

Take it when you want the API with nothing in front of it. [quickstart](../quickstart) is the same thing with
Swagger UI, Scalar UI and the web UI on; [prod](../prod) is the one to run for real, with health checks and
packing logs.

## 📂 Make the data folder

The logs are written to a `data` folder beside the files. Docker does not make it for you, and the container
does not run as root, so on Linux give the folder to the user it runs as, `1654`:

```bash
mkdir -p data
sudo chown -R 1654:1654 data
```

## 🚀 Run it

```bash
docker compose up -d
```

There is nothing to browse to. Ask it which of the two example bins holds a 30x20x15 item:

```bash
curl -X POST http://localhost:8080/api/v3/fit/by-preset/custom-preset-1 \
  -H 'Content-Type: application/json' \
  -d '{"parameters":{"algorithm":"FFD"},"items":[{"id":"item-1","quantity":1,"length":30,"width":20,"height":15}]}'
```

One result per bin in the preset. `bin-1` is 10 deep, so the item does not go in; `bin-2` is 20 deep and takes
it:

```json
{"result":"Success","data":[
  {"result":"NotAllItemsFit","bin":{"id":"bin-1","length":60,"width":40,"height":10},
   "fittedItems":[],"unfittedItems":[{"id":"item-1","quantity":1}],
   "fittedBinVolumePercentage":0,"fittedItemsVolumePercentage":0},
  {"result":"AllItemsFit","bin":{"id":"bin-2","length":60,"width":40,"height":20},
   "fittedItems":[{"id":"item-1","length":30,"width":20,"height":15}],"unfittedItems":[],
   "fittedBinVolumePercentage":18.75,"fittedItemsVolumePercentage":100}]}
```

## ✏️ Change this first

**`Presets.json` is your bin set.** `custom-preset-1` and `custom-preset-2` are examples, and until you
replace them the answers describe someone else's packaging. Edit the file, then restart to pick it up:

```bash
docker compose down
docker compose up -d
```

## ✅ Tested on every release

This configuration is smoke-tested against the image on every release, so it is a shape that is checked rather
than one nobody runs.
