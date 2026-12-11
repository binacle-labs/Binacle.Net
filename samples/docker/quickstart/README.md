# Quickstart

**A first look at Binacle.Net.** The same API as [minimal](../minimal), with Swagger UI, Scalar UI and the
web UI switched on so you can click around before writing any code against it.

Those three pages are on because looking around is the point. For something you keep running, [prod](../prod)
has nothing browsable at all, and [service](../service) keeps the docs but adds accounts and rate limiting.

## 📂 Make the data folder

The logs are written to a `data` folder beside the files. Docker does not make it for you, and the container
does not run as root, so on Linux give the folder to the user it runs as, `1654`:

```bash
mkdir -p data
sudo chown -R 1654:1654 data
```

## 🚀 Run it

```bash
docker compose up -d
```

| What | Where |
|---|---|
| Web UI | http://localhost:8080/ |
| Swagger UI | http://localhost:8080/swagger/ |
| Scalar UI | http://localhost:8080/scalar/ |

The API itself is under `/api/v3` and `/api/v4` and needs none of them. Swagger and Scalar both send real
requests, so the quickest first call is a `fit` from either page.

## ✏️ Change this first

**`Presets.json` is your bin set.** The shipped presets are examples, and until you replace them the answers
describe someone else's packaging. Edit the file, then restart to pick it up:

```bash
docker compose down
docker compose up -d
```

## ✅ Tested on every release

This configuration is smoke-tested against the image on every release, so it is a shape that is checked rather
than one nobody runs.
