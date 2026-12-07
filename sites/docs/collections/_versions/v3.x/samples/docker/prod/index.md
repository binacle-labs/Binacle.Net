---
title: Prod
description: >-
  Docker Compose for Binacle.Net behind your own backend: health checks and packing logs on, no Swagger UI, no
  accounts and no database.
nav:
  order: 3
  parent: Docker
  icon: 3️⃣
---

**The API behind your own backend.** Health checks and packing logs on, and nothing else: no Swagger UI or
Scalar UI, no web UI, no `/_debug`, no accounts and no database.

This is what most deployments should be. Your server calls Binacle.Net, so it does not need users or JWT auth,
and every surface you do not switch on is one you do not have to defend. If callers you do not control reach
the API directly, use [Service]({% vlink /samples/docker/service/index.md %}) instead.

## 🛠️ Prerequisites

- [Docker](https://www.docker.com/get-started)
- [Docker Compose](https://docs.docker.com/compose/install/) (included with Docker Desktop)

## 📥 Download the files
- [`docker-compose.yml`]({% vlink /samples/docker/prod/docker-compose.yml %}){:download="" target="_blank"}
- [`Presets.json`]({% vlink /samples/docker/prod/Presets.json %}){:download="" target="_blank"}
- [`ForwardedHeaders.json`]({% vlink /samples/docker/prod/ForwardedHeaders.json %}){:download="" target="_blank"} - only if you run behind a proxy
- [`OpenTelemetry.Production.json`]({% vlink /samples/docker/prod/OpenTelemetry.Production.json %}){:download="" target="_blank"} - only if you send traces somewhere

Put them in one folder, and run every command below from there. The last two are mounted behind comments in
the compose file. Download them if you uncomment their mount.

## 📂 Make the data folder
The logs and the packing logs are written to a `data` folder beside the files. Docker does not make it for
you, and the container does not run as root, so on Linux give the folder to the user it runs as, `1654`:

```bash
mkdir -p data
sudo chown -R 1654:1654 data
```

## ✏️ Change this first

**`Presets.json` is your bin set.** The shipped file is an example. Replacing it with your own boxes, lockers
or pallets is the first thing an integrator does, and until you do the answers describe someone else's
packaging.

## 🚀 Run it

```bash
docker compose up -d
```

The API answers on `http://localhost:8080`, and `http://localhost:8080/_health` reports whether it is up. There
is no Swagger UI or Scalar UI here, on purpose - the [API]({% vlink /api/index.md %}) pages cover the
endpoints.

## 🌐 Behind a proxy, a load balancer or a CDN

Uncomment the `ForwardedHeaders.json` mount in `docker-compose.yml` and edit that file.

Without it the app treats your proxy as the caller. Nothing crashes, which is what makes it worth calling out:
health check IP restrictions match the proxy instead of the real client, rate limiting puts every caller in one
bucket, and every log line records your proxy's address.

`TrustPrivateNetworks` is on by default and already covers `10.0.0.0/8`, `172.16.0.0/12` and
`192.168.0.0/16`, so in a normal container deployment you only need to set `Enabled`.

If a CDN sits in front, set `ForwardedForHeaderName` to the header **it** sends - `CF-Connecting-IP` for
Cloudflare, `X-Real-IP` for many nginx setups, `X-Azure-ClientIP` for Azure Front Door.

The full settings are on the [Forwarded Headers]({% vlink /configuration/core/forwarded-headers.md %}) page.

## 📡 Observability

Uncomment the `OpenTelemetry.Production.json` mount and edit the endpoint. The commented `aspire-dashboard`
service at the bottom of `docker-compose.yml` is the quickest thing to point it at while you are setting it up;
replace it with your real collector. Azure Monitor is the other exporter, in the same file.

See [OpenTelemetry]({% vlink /configuration/diagnostics-module/open-telemetry/index.md %}) for every setting.

## 💾 Keep the data folder

The packing logs live in `data`, so this deployment is not stateless. Keep the folder, or the logs go when the
container does.

`PackingLogs__RetentionDays` deletes files older than that many days, once a day; leaving it unset keeps
everything forever, which fills a disk eventually. See
[Packing Logs]({% vlink /configuration/diagnostics-module/packing-logs.md %}).

## 📄 Additional resources
- [Docker Compose reference](https://docs.docker.com/compose/)

Happy packing! 📦✨
