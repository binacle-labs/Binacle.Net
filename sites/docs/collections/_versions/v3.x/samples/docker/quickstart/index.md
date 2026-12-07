---
title: Docker Quick Start
menu_title: Quick Start
description: >-
  Docker Compose for a first look at Binacle.Net, with Swagger UI, Scalar UI and the web UI on. Download two
  files and run one command.
nav:
  order: 2
  parent: Docker
  icon: 2️⃣
---

Binacle.Net with everything you need to look at it: Swagger UI, Scalar UI and the web UI. Take it when you are
trying it out for the first time. It is the [Quick Start]({% vlink /quick-start.md %}) page's setup as a compose
file, with your own presets and a folder for the logs.

> This setup is for looking at Binacle.Net, not for running it. For a real deployment take
> [Prod]({% vlink /samples/docker/prod/index.md %}), or [Service]({% vlink /samples/docker/service/index.md %})
> if you need accounts.
{:.block-note}

## 🛠️ Prerequisites

- [Docker](https://www.docker.com/get-started)
- [Docker Compose](https://docs.docker.com/compose/install/) (included with Docker Desktop)

## 📥 Download the files
- [`docker-compose.yml`]({% vlink /samples/docker/quickstart/docker-compose.yml %}){:download="" target="_blank"}
- [`Presets.json`]({% vlink /samples/docker/quickstart/Presets.json %}){:download="" target="_blank"}

Put both in one folder, and run every command below from there.

## 📂 Make the data folder
The logs are written to a `data` folder beside the files. Docker does not make it for you, and the container
does not run as root, so on Linux give the folder to the user it runs as, `1654`:

```bash
mkdir -p data
sudo chown -R 1654:1654 data
```

## ✏️ Your own bins (optional)
The shipped `Presets.json` is enough to try things out. To use your own bins, edit it and restart:

```bash
docker compose restart
```

## 🚀 Run it

```bash
docker compose up
```

Then open:

- Swagger UI: [http://localhost:8080/swagger/](http://localhost:8080/swagger/) - read and call the endpoints
- Scalar UI: [http://localhost:8080/scalar/](http://localhost:8080/scalar/) - the same endpoints in another
  viewer
- Web UI: [http://localhost:8080/](http://localhost:8080/) - the Packing Demo, the ViPaq Decoder and This
  Instance

The logs go to `data/logs`.

## 📄 Additional resources
- [Docker Compose reference](https://docs.docker.com/compose/)

Happy packing! 📦✨
