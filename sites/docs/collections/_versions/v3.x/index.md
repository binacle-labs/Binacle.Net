---
title       : Binacle.Net Docs
seo_title   : API, Docker setup and configuration - Binacle.Net Docs
layout      : home
breadcrumbs : false
description: >-
  Documentation for Binacle.Net: quick start, the HTTP API, configuration, Docker and Kubernetes samples,
  and the release notes.
menu_title  : v3.x
nav:
  exclude: true
  order: 1
  icon: 🏠
---

Binacle.Net answers which box an order goes in, in milliseconds. Give it your box sizes and a list of items
and it tells you which of them hold the items, and where every item sits. It is a free and open source 3D
bin packing API that you host yourself.
{: .prose--marketing }

These docs cover the HTTP API, configuration, deployment, and the ViPaq result format. If you just want to
see it work, start with the quick start.

[Quick start]({% vlink /quick-start.md %}){: .button }
{: .actions }

{% include picture.html name="home-still" size="45 x 30 x 25" text="13 items, the default sample" larger_text="The default sample: 13 items packed in a 45 x 30 x 25 bin" %}

## Contents

- [🚀 Quick start]({% vlink /quick-start.md %}) - One `docker run`, then a request. Start here if you have not run it yet.
- [🛠️ Release notes]({% vlink release-notes.md %}) - What changed in {{ page.version_label }}, and how to move from the version before.
- [🔍 Core concepts]({% vlink /core-concepts.md %}) - What a dimension must be, fit against pack, and what each algorithm does.
- [📡 API]({% vlink /api/index.md %}) - The endpoints and their shapes. V3 is stable; V4 is experimental and adds the `Best` algorithm.
- [🧰 Generate a client]({% vlink /generate-a-client.md %}) - A typed client from the published OpenAPI documents - hey-api for TypeScript, Kiota for C#.
- [🔧 Configuration]({% vlink /configuration/index.md %}) - The files under `/app/Config_Files`, how to override a setting, and one page per module.
- [📦 Samples]({% vlink /samples/index.md %}) - Docker Compose and Kubernetes setups to copy, including one for running behind your own backend.
- [🗜️ ViPaq protocol]({% vlink vipaq-protocol.md %}) - The compact format the packing endpoints return. Stable from v3.0.0.
- [🔏 Verifying a release]({% vlink /verifying-a-release.md %}) - Check the signature and read the bill of materials of a published image.
{: .doors .doors--grid }
