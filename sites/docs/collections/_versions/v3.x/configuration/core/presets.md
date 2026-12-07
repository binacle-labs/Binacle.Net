---
title: Presets
description: >-
  Define your bins once in Presets.json and call them by name instead of sending dimensions on every request.
  The file format and the defaults.
nav:
  parent: Core
  order: 1
  icon: 📖
---

A preset is a named bin set. Define it once in `Presets.json` and a request names the preset instead of
carrying the bins.
{:.lede}

The shipped file holds example presets; replacing it with your own bins is the first thing to do, because
until then every answer describes someone else's packaging.

> Every bin and every item takes whole numbers in the same unit, usually centimeters.
> [Core Concepts]({% vlink /core-concepts.md %}) has the rest of what a dimension must be.
{: .block-caution}

## 📦 Choosing your bin set

A preset is whatever you pack into, and there are two ways to define it:

- **The destination's sizes** - the locker compartments, the shelf, the pallet. Space is used as well as it
  can be, and the answer says directly whether an order fits where it is going. The cost is one preset per
  carrier or destination, kept in step with what they offer.
- **Your own boxes** - the packaging you stock. One preset, and packing stays the same whoever delivers. The
  cost is the space a box wastes when it does not match the compartment it ends up in.

Both are just bins in the file. Keep one preset per set and name it after what it is.

## 🛠️ Configuration
The presets live in `Presets.json`.

| Where | Path |
|---|---|
| Location | `/app/Config_Files`{:.mono} |
| Full path | `/app/Config_Files/Presets.json`{:.mono} |

### Default configuration

```json
{
  "PresetOptions": {
    "Presets": {
      "rectangular-cuboids": {
        "Bins": [
          { "ID": "Small", "Length": 60, "Width": 40, "Height": 10 },
          { "ID": "Medium", "Length": 60, "Width": 40, "Height": 20 },
          { "ID": "Large", "Length": 60, "Width": 40, "Height": 30 }
        ]
      },
      "perfect-cubes": {
        "Bins": [
          { "ID": "Small", "Length": 10, "Width": 10, "Height": 10 },
          { "ID": "Medium", "Length": 20, "Width": 20, "Height": 20 },
          { "ID": "Large", "Length": 30, "Width": 30, "Height": 30 }
        ]
      },
      "sample": {
        "Bins": [
          { "ID": "Small", "Length": 62, "Width": 45, "Height": 8 },
          { "ID": "Medium", "Length": 62, "Width": 45, "Height": 17 },
          { "ID": "Large", "Length": 62, "Width": 45, "Height": 36 }
        ]
      }
    }
  }
}
```
{: data-name="Presets.json" }

Any way on the [Configuration]({% vlink /configuration/index.md %}#%EF%B8%8F-overriding-configuration) page
can change a preset, but replace the whole file. An override is merged with the shipped file, so the example
presets would stay beside yours. [Direct file edits]({% vlink /configuration/index.md %}#-direct-file-edits)
says how.

---

## 🔄 Overriding presets
Two ways to put your own file in place of the shipped one with Docker.

### 🖥️ Option 1: Command line
1. Download [Presets.json]({% vlink /downloads/Presets.json %}){:download="" target="_blank"} and change it
   to your bins.
2. In a terminal, go to the folder that holds it.
3. Run this, which mounts your file over the shipped one:

```bash
docker run --name binacle-net \
  -p 8080:8080 \
  -e SWAGGER_UI=True \
  -v $(pwd)/Presets.json:/app/Config_Files/Presets.json:ro \
  binacle/binacle-net:{{ page.version_tag }}
```
{: data-tabs="Operating system" data-tab="Linux and macOS" }

```cmd
docker run --name binacle-net ^
  -p 8080:8080 ^
  -e SWAGGER_UI=True ^
  -v %cd%\Presets.json:/app/Config_Files/Presets.json:ro ^
  binacle/binacle-net:{{ page.version_tag }}
```
{: data-tab="Windows" }

> A bind mount of a single file needs its full path. `$(pwd)` and `%cd%` fill it in.
{: .block-note}

### 📝 Option 2: Docker Compose
1. Download [Presets.json]({% vlink /downloads/Presets.json %}){:download="" target="_blank"} and change it
   to your bins.
2. Put it next to your `compose.yaml`. The template is below.
3. From that folder, run:

```bash
docker compose up
```

#### Docker Compose file template

> The long volume syntax stops with an error when `Presets.json` is missing. The short one,
> `./Presets.json:/app/Config_Files/Presets.json`, would make an empty folder in its place.
{: .block-note}

```yml
services:
  binacle-net:
    image: binacle/binacle-net:{{ page.version_tag }}
    ports:
      - "8080:8080"
    volumes:
      - type: bind
        source: ./Presets.json
        target: /app/Config_Files/Presets.json
        read_only: true
    environment:
      - SWAGGER_UI=True
      - SCALAR_UI=True
```
{: data-name="compose.yaml" }

