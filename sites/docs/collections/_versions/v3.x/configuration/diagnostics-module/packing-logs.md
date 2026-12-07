---
title: Packing logs
description: >-
  Record every fit and pack request as NDJSON so you can see which bin sizes and functions get used. The
  configuration was flattened in v3.0.0.
nav:
  parent: Diagnostics module
  order: 3
  icon: 📦
---

Packing logs write every fit and pack request to a file - the bins, the items and the result - so you can
see:

- 📊 **Usage**: how much the API is called.
- 📏 **Popular sizes**: which bin and item sizes come up most.
- 📦 **How often it fits**: how many requests have every item placed.
- 🔄 **Popular functions**: which fit and pack functions are called most.

The files are **NDJSON** (newline-delimited JSON), one request per line. Binacle.Net only writes them;
reading them is up to your own tools.

> **The configuration was flattened in v3.0.0 and the change is breaking.** A configuration left in the old
> nested shape with `Enabled: true` now fails startup validation. See
> [Upgrading from v2.1.x](#upgrading).
{: .block-warning}

## 🛠️ Configuration
The settings live in `PackingLogs.json`. The default:

```json
{
  "PackingLogs": {
    "Enabled": false,
    "Path": "data/pack-logs/",
    "FileName": "{0}.ndjson",
    "DateFormat": "yyyyMMdd",
    "ChannelLimit": 100,
    "RetentionDays": null
  }
}
```

To change one, add a `PackingLogs.Production.json` holding only what changes, or set an environment variable.

- 📁 **Location**: `/app/Config_Files/DiagnosticsModule`
- 📌 **Full path**: `/app/Config_Files/DiagnosticsModule/PackingLogs.Production.json`

The [Configuration]({% vlink /configuration/index.md %}#%EF%B8%8F-overriding-configuration) page has every
way to override a setting.

## 🔧 Configuration options
- `Enabled` (_boolean_): turns packing logs on.
- `Path` (_string_): the folder the files are written to.
- `FileName` (_string_): the file name. `{0}` stands for the date, and it is required.
- `DateFormat` (_string_): how the date in `{0}` is written, such as `yyyyMMdd`.
- `ChannelLimit` (_integer_): how many entries may wait to be written:
    - `0` = no limit \
      Only the machine's memory limits it.
    - `> 0` = at most this many. \
      When requests arrive faster than the file is written and the queue is full, the newest entries are
      dropped, so the app does not run out of memory.
- `RetentionDays` (_integer?_): delete files older than this many days. See below.

Fitting and packing share one log. Both write to the same file.

## 🗑️ Retention
`RetentionDays` is **off by default** (`null`), which keeps every file until you remove it yourself.

Set it to a positive number of days and the app sweeps once on start and once a day after that, deleting log
files older than that. Each deletion is logged. Only files matching the configured `FileName` pattern in the
configured `Path` are touched, and only at the top level - nothing else in the folder is at risk.

```json
{
  "PackingLogs": {
    "Enabled": true,
    "RetentionDays": 30
  }
}
```

Left unset on a busy deployment, these files grow until the disk is full.

## 📄 What a log line looks like
One JSON object per line. Bins and items are written in a compact form, keyed by the id you sent:
`LxWxH` for a bin, `LxWxH [quantity]` for an item, and `LxWxH (x,y,z)` for a placed one.

```json
{"Timestamp":"2026-01-13T09:41:22.1830000+00:00","Parameters":["Packing","FFD"],"Bins":{"Small":"60x40x10"},"Items":{"box_1":"2x5x10 [2]"},"Results":{"Small":{"Status":"FullyPacked","PackedBinVolumePercentage":0.83,"PackedItemsVolumePercentage":100,"PackedItems":{"box_1":["2x5x10 (0,0,0)","2x5x10 (0,5,0)"]},"UnpackedItems":{}}}}
```

`Timestamp` is new in v3.0.0. Anything reading these files can ignore an unknown field, but a parser that
rejects one will need updating.

## 🔼 Upgrading from v2.1.x {#upgrading}
`Path`, `FileName`, `DateFormat` and `ChannelLimit` used to sit in nested `Fitting` and `Packing` blocks. They
now sit directly under `PackingLogs`, and the two blocks are gone.

**Before**
```json
{
  "PackingLogs": {
    "Enabled": true,
    "Fitting": {
      "Path": "data/pack-logs/fitting/",
      "FileName": "{0}.ndjson",
      "DateFormat": "yyyyMMdd",
      "ChannelLimit": 100
    },
    "Packing": {
      "Path": "data/pack-logs/packing/",
      "FileName": "{0}.ndjson",
      "DateFormat": "yyyyMMdd",
      "ChannelLimit": 100
    }
  }
}
```

**After**
```json
{
  "PackingLogs": {
    "Enabled": true,
    "Path": "data/pack-logs/",
    "FileName": "{0}.ndjson",
    "DateFormat": "yyyyMMdd",
    "ChannelLimit": 100
  }
}
```

Three things to do:

1. Move the four settings up one level and delete both blocks. Left as they were with `Enabled: true`, startup
   validation fails.
2. Repoint whatever collects the logs from `data/pack-logs/packing/` to `data/pack-logs/`. The old `packing/`
   and `fitting/` directories are safe to delete once you have kept what you want from them.
3. If you set these with environment variables, the names lose a level too:
   `PackingLogs__Packing__Path` becomes `PackingLogs__Path`.
