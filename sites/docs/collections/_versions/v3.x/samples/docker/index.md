---
title: Docker
description: >-
  Five Docker Compose setups for Binacle.Net, from minimal to everything switched on, and how to choose between
  Prod and Service.
nav:
  order: 1
  parent: Samples
  icon: 🐳
---

Five Docker Compose setups. Pick the one that matches what you are doing, download the folder, and change
`Presets.json` to your own bin set.

| Sample | Use it when | What is on |
|---|---|---|
| [Minimal]({% vlink /samples/docker/minimal/index.md %}) | You want the smallest setup that still answers requests | nothing |
| [Quick start]({% vlink /samples/docker/quickstart/index.md %}) | You are trying Binacle.Net out for the first time | Swagger UI, Scalar UI, the web UI |
| [Prod]({% vlink /samples/docker/prod/index.md %}) | **Your own backend calls the API** | health checks, packing logs |
| [Service]({% vlink /samples/docker/service/index.md %}) | **Callers you do not control reach the API directly** | Prod's, plus Swagger UI, Scalar UI, accounts, JWT auth, rate limiting and a database |
| [Full]({% vlink /samples/docker/full/index.md %}) | You want to see everything it can do, on a machine nobody else can reach | everything, `/_debug` included |

## 🤔 Prod or Service?

What decides this is who calls the API, not how big your deployment is.

**Prod** is the API sitting behind your own backend. Your server calls it, so it needs no accounts, no tokens
and no database. Most deployments are this.

**Service** is Binacle.Net offered to other people. That is what the Service module is: accounts, JWT auth,
per-caller rate limiting, and storage to keep them in. Take it when callers you do not control reach the API
directly.

If you are unsure, start with **Prod**. Adding the Service module later is a flag, a connection string and a
token secret.

## ⚠️ Full is not a deployment

It switches on `DEBUG_ENDPOINT`, which mounts `/_debug`. That endpoint echoes the caller's entire request back
to them, including their `Authorization` header. It is on there so you can see what it does. Do not put that
configuration anywhere other people can reach.

## ✅ These setups are tested

Before every release, the image is started with the same settings as each sample and called over HTTP. If one
fails, the release stops.
