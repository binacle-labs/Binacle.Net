---
title: Docker Minimal
menu_title: Minimal
description: >-
  The smallest Docker Compose setup that still answers requests: the API, your presets, and somewhere to write
  logs. Nothing else is switched on.
nav:
  order: 1
  parent: Docker
  icon: 1️⃣
---

The smallest setup that answers: the API, your presets, and somewhere to write logs. Nothing else is switched
on.

## 🛠️ Prerequisites

- [Docker](https://www.docker.com/get-started)
- [Docker Compose](https://docs.docker.com/compose/install/) (included with Docker Desktop)

## 📥 Download the files
- [`docker-compose.yml`]({% vlink /samples/docker/minimal/docker-compose.yml %}){:download="" target="_blank"}
- [`Presets.json`]({% vlink /samples/docker/minimal/Presets.json %}){:download="" target="_blank"}

Put both in one folder, and run every command below from there.

## 📂 Make the data folder
The logs are written to a `data` folder beside the files. Docker does not make it for you, and the container
does not run as root, so on Linux give the folder to the user it runs as, `1654`:

```bash
mkdir -p data
sudo chown -R 1654:1654 data
```

## ✏️ Change this first
Edit `Presets.json` and replace the example bins with your own. Until you do, the answers describe someone
else's packaging. After a change, restart to load it:

```bash
docker compose restart
```

## 🚀 Run it

```bash
docker compose up
```

The API answers on `http://localhost:8080/`, and writes its logs to `data/logs`.

There is no Swagger UI or Scalar UI in this setup. The [API]({% vlink /api/index.md %}) pages cover the
endpoints, or take [Quick Start]({% vlink /samples/docker/quickstart/index.md %}) to have both.

## 📄 Additional resources
- [Docker Compose reference](https://docs.docker.com/compose/)

Happy packing! 📦✨
