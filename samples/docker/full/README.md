# Full

**Everything switched on at once** - Swagger UI and Scalar UI, the web UI, accounts and auth, health checks,
packing logs and the `/_debug` endpoint. It exists so you can see what every part of Binacle.Net does without
assembling a configuration first.

## ⚠️ Do not deploy this

`DEBUG_ENDPOINT` is on, which mounts `/_debug`. That endpoint echoes the caller's **entire request** back to
them - every header they sent, including `Authorization` - plus the connection address the app resolved. It is
on here because seeing it is the point. It must not be reachable by anyone you do not trust.

For a real deployment use [prod](../prod), or [service](../service) if you need accounts.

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
| Web UI | http://localhost:8080/ |
| Swagger UI | http://localhost:8080/swagger/ |
| Scalar UI | http://localhost:8080/scalar/ |
| Health | http://localhost:8080/_health |
| Request echo | http://localhost:8080/_debug |

Log in as `admin@binacle.net` / `B1n4cl3Adm!n`, seeded on first start. Both are in `docker-compose.yml` in
plain text, which is another reason this is not a deployment.

`/_health` lists which modules are on under `Features` - a quick way to confirm a flag did what you expected.

## ✅ Tested on every release

This configuration is smoke-tested against the image on every release.
