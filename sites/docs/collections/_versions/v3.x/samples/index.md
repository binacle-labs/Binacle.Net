---
title: Samples
description: >-
  Starting points for running Binacle.Net: five Docker Compose setups and a minimal Kubernetes deployment.
  Download a folder and change the presets.
nav:
  order: 7
  icon: 📦
---

Starting points for running Binacle.Net. Each one is a folder of files to download and change.

## 🐳 Docker
Five setups, from nothing switched on to everything.

- [Minimal]({% vlink /samples/docker/minimal/index.md %}): the smallest setup that still answers requests.
- [Quick start]({% vlink /samples/docker/quickstart/index.md %}): a first look, with Swagger UI, Scalar UI and the web UI on.
- [Prod]({% vlink /samples/docker/prod/index.md %}): the API behind your own backend. **Most deployments want this one.**
- [Service]({% vlink /samples/docker/service/index.md %}): Binacle.Net offered to callers you do not control.
- [Full]({% vlink /samples/docker/full/index.md %}): everything on at once, for a machine nobody else can reach.

The [Docker]({% vlink /samples/docker/index.md %}) page explains the choice between **Prod** and **Service**.

## ☸️ Kubernetes
- [Minimal]({% vlink /samples/kubernetes/minimal/index.md %}): a minimal deployment on a cluster you already run.

---

## 💻 Requirements

| | CPU | Memory |
|---|---|---|
| Minimum | 1 | 1 GiB |
| Recommended | 2 | 2 GiB |

The memory is for the whole machine, with Docker on it. Binacle.Net itself uses a small part of it.

Self-hosted, the machine is the whole cost. There is no per-call fee.

## 📖 Change the presets first

**`Presets.json` is your bin set.** Every sample ships an example one. Replacing it with your own boxes,
lockers or pallets is the first thing to do; until then the answers describe someone else's packaging.

## 🏷️ About the image tag
Every sample pins `binacle/binacle-net:{{ page.version_tag }}` - the major tag, which picks up every minor and
patch release in the {{ page.version_tag }} line and never a breaking change. A copied sample should not jump to
a new major on the next pull, which is what `latest` would do.

The one exception is [Service]({% vlink /samples/docker/service/index.md %}), which pins `3.2`, the minor. A
minor release may change the Service module, so that sample moves to a new minor only when you move it.

## 📄 Copying these files
Every file on these pages is under the **MIT License**, not the license that covers the API code. Copy one into
your own project and nothing follows it. The
[NOTICE](https://github.com/binacle-labs/Binacle.Net/blob/main/NOTICE) file in the repository is the full map
of which license covers which part.
