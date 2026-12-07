---
title: Kubernetes
description: >-
  Run Binacle.Net on a cluster you already have, beside your shops and not exposed. What the Kubernetes samples
  assume before you start.
nav:
  order: 2
  parent: Samples
  icon: ☸️
---

Run Binacle.Net on a Kubernetes cluster you already have, beside your shops, where only the cluster can reach
it.

The samples assume you:
- Have a Kubernetes cluster running.
- Run one or more online shops in it, usually behind an ingress controller.
- Will run Binacle.Net in the same cluster, reachable only from inside it.
- Have `kubectl` set up for that cluster.

## 1️⃣ Minimal
The API, your presets, and a volume for the logs. Nothing else is switched on, which suits a cluster: you
rarely want the web UI exposed in one.

[Minimal]({% vlink /samples/kubernetes/minimal/index.md %}) has the files and the steps.
