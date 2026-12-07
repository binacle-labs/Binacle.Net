---
title: Full
description: >-
  Every part of Binacle.Net switched on at once, including /_debug, so you can see what each one does. Do not
  deploy it where others can reach it.
nav:
  order: 5
  parent: Docker
  icon: 5️⃣
---

**Everything switched on at once** - Swagger UI and Scalar UI, the web UI, accounts and auth, health checks,
packing logs and the `/_debug` endpoint. It exists so you can see what every part of Binacle.Net does without
assembling a configuration first.

> **Do not deploy this.** `DEBUG_ENDPOINT` is on, which mounts `/_debug`. That endpoint echoes the caller's
> **entire request** back to them - every header they sent, including `Authorization` - plus the address the
> app resolved them to. It is on here because seeing it is the point. It must not be reachable by anyone you do
> not trust.
{: .block-warning}

For a real deployment use [Prod]({% vlink /samples/docker/prod/index.md %}), or
[Service]({% vlink /samples/docker/service/index.md %}) if you need accounts.

## 🛠️ Prerequisites

- [Docker](https://www.docker.com/get-started)
- [Docker Compose](https://docs.docker.com/compose/install/) (included with Docker Desktop)

## 📥 Download the files
- [`docker-compose.yml`]({% vlink /samples/docker/full/docker-compose.yml %}){:download="" target="_blank"}
- [`Presets.json`]({% vlink /samples/docker/full/Presets.json %}){:download="" target="_blank"}
- [`JwtAuth.json`]({% vlink /samples/docker/full/JwtAuth.json %}){:download="" target="_blank"}

Put them in one folder, and run every command below from there.

## 📂 Make the data folder
The database, the logs and the packing logs are written to a `data` folder beside the files. Docker does not
make it for you, and the container does not run as root, so on Linux give the folder to the user it runs as,
`1654`:

```bash
mkdir -p data
sudo chown -R 1654:1654 data
```

Without it the container stops on start with `unable to open database file`.

## 🚀 Run it

```bash
docker compose up -d
```

| What | Where |
|---|---|
| Web UI | `http://localhost:8080/` |
| Swagger UI | `http://localhost:8080/swagger/` |
| Scalar UI | `http://localhost:8080/scalar/` |
| Health | `http://localhost:8080/_health` |
| Request echo | `http://localhost:8080/_debug` |

The admin account is `admin@binacle.net` with the password `B1n4cl3Adm!n`, seeded on first start. Get a token
with it the way [Service]({% vlink /samples/docker/service/index.md %}) shows. Both are in
`docker-compose.yml` in plain text, which is another reason this is not a deployment.

`/_health` lists which modules are on under `Features` - a quick way to confirm a flag did what you expected.

## 📄 Additional resources
- [Docker Compose reference](https://docs.docker.com/compose/)

Happy packing! 📦✨
