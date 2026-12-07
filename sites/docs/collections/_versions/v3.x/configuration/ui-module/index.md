---
title: UI module
description: >-
  The UI module adds the web UI: try Binacle.Net from a browser without writing API calls, and see what your
  instance loaded. Off by default, and it has no settings of its own.
nav:
  parent: Configuration
  order: 4
  icon: 🖥️
---

The UI module adds the web UI: three pages, served by the API itself, so you can try Binacle.Net from a browser
without writing a request.

> This module is off by default.
{: .block-note}

## 📦 Packing Demo
Put in your own bins and items, pick an algorithm, and watch it pack.

- 🔹 Step through it one item at a time.
- 🔹 Watch each item land in the bin as it is placed.

## 📜 ViPaq Decoder
Paste a ViPaq string and see the packing drawn. Step through the layout to check how it was arranged.

- 📌 To get a ViPaq string, set `includeViPaqData` on a packing request in
  [V3]({% vlink /api/v3.md %}) or [V4]({% vlink /api/v4.md %}) of the API.
- 📌 The decoder reads the **v3.0.0 format only**. Data produced by v2.1.1 and earlier is rejected - see
  [ViPaq protocol]({% vlink vipaq-protocol.md %}).

## 🔍 This Instance
What this container is running, what is switched on, and the presets it loaded. Open it after a change to check
that your configuration arrived the way you meant it to.

## 🔧 Activating the UI module
Set one environment variable:

```bash
UI_MODULE=True
```

Then open the API's own address, such as `http://localhost:8080/`.

That is the whole setup. The module has no settings of its own - its pages call the API they are served from,
over relative URLs, so there is nothing to point anywhere.
