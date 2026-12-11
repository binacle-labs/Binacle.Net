---
id: api/configuration
description: Config file layout, env-var conventions, override precedence, and feature flag list
verified: 2026-11-19
check: The file tree matches api/src/Binacle.Net/Config_Files/ and the AddJsonConfiguration calls in Program.cs; the Precedence table matches the source order in Program.cs and each module's AddXModuleConfiguration(); the Cors and ForwardedHeaders keys match their options classes in Configuration/ and the mapping in ExtensionMethods/ForwardedHeadersExtensions.cs; the feature flag table matches every Feature.IsEnabled call site in api/src
also_update:
  - api/modules/service
  - api/modules/diagnostics
  - api/modules
paths:
  - "api/src/Binacle.Net/Config_Files/**"
  - "api/src/Binacle.Net/Configuration/**"

---

# Configuration

## Config File Tree

All config files live under `/app/Config_Files` in the container.

```text
app
└── Config_Files
    ├── Presets.json                             required — app fails to start without this
    ├── Cors.json                                optional — CORS allowed origins, one key per policy
    ├── Cors.{Environment}.json                  optional override
    ├── ForwardedHeaders.json                    optional — proxy trust for resolving the caller's address
    ├── ForwardedHeaders.{Environment}.json      optional override
    ├── appsettings.json                         optional — host settings (e.g. AllowedHosts)
    ├── appsettings.{Environment}.json           optional override
    ├── DiagnosticsModule                         module is always on, so these are always loaded
    │   ├── HealthChecks.json                     required — app fails to start without this
    │   ├── HealthChecks.{Environment}.json      optional override
    │   ├── OpenTelemetry.json                    required — app fails to start without this
    │   ├── OpenTelemetry.{Environment}.json     optional override
    │   ├── PackingLogs.json                      required — app fails to start without this
    │   ├── PackingLogs.{Environment}.json       optional override
    │   ├── Serilog.json                         required — read by Serilog directly, not an options class
    │   └── Serilog.{Environment}.json           optional override
    └── ServiceModule
        ├── ConnectionStrings.json               optional — DB connection strings
        ├── ConnectionStrings.{Environment}.json optional override
        ├── RateLimiter.json                     required when SERVICE_MODULE=True — rate limiter rules
        ├── RateLimiter.{Environment}.json       optional override
        ├── JwtAuth.json                         optional — JWT issuer, audience, secret
        ├── JwtAuth.{Environment}.json           optional override
        ├── Cors.json                            optional — the module's ServiceApi origins; same section as the root Cors.json
        └── Cors.{Environment}.json              optional override

`Presets.json` and the four DiagnosticsModule base files are the only ones the app refuses to start without,
and the DiagnosticsModule four because that module is never switched off (`$api/modules`). Everything else is
optional or gated behind its module's flag.
```

Every file above with a `.{Environment}.json` line can be overridden by that sibling (any ASP.NET environment
name: Development, Production, Staging, etc.). Only include the keys you want to change. `Presets.json` is the
exception and takes no override at all (`$api/presets`).
Bind-mount individual files in Docker with `-v $(pwd)/Presets.json:/app/Config_Files/Presets.json:ro`.

> **Note:** the `Cors.json` and `ServiceModule` base files (`ConnectionStrings.json`, `JwtAuth.json`) are not
> committed to the repo — only their `.Development.json` variants ship. The base files are supplied at deploy time.
> `RateLimiter.json` does ship a base file.

### CORS (`Cors.json`)

The `Cors` section is one dictionary, policy name to allowed origins, owned by the Kernel (`$api/kernel`,
*Cors*). Each owner adds its own file and names its policy; the core adds `Cors.json` and registers `CoreApi`,
the ServiceModule adds `ServiceModule/Cors.json` and registers `ServiceApi`. All files feed the same section,
so the keys may also sit together in one file:

```json
{
  "Cors": {
    "CoreApi": { "AllowedOrigins": ["https://example.com"] },
    "ServiceApi": { "AllowedOrigins": ["https://admin.example.com"] }
  }
}
```

Every v3 and v4 endpoint requires `CoreApi` (`.RequireCors(CorsPolicy.CoreApi)`); the token route and the
admin group require `ServiceApi`. A key absent or empty means that policy allows nothing. Validated on start:
a bad origin under a registered key fails startup; a key no owner registered - `ServiceApi` with the module
off, say - is ignored.

### Forwarded headers (`ForwardedHeaders.json`)

Bound to `ForwardedHeadersConfigurationOptions` (section `ForwardedHeaders`), loaded for the core API in
`Program.cs` via `builder.ConfigureForwardedHeaders()` (`ExtensionMethods/ForwardedHeadersExtensions.cs`).
Ships **disabled**.

```json
{
  "ForwardedHeaders": {
    "Enabled": false,
    "TrustLoopback": true,
    "TrustPrivateNetworks": true,
    "TrustedProxies": [],
    "ForwardLimit": 1,
    "ForwardedForHeaderName": null
  }
}
```

When enabled, `UseForwardedHeaders()` rewrites `Connection.RemoteIpAddress` and `Request.Scheme` from
`X-Forwarded-For` / `X-Forwarded-Proto` before anything reads them. It runs first in the pipeline, ahead of
`UseHttpsRedirection()`. Two consumers depend on it: the health check `RestrictedIPs` allow-list
(`$api/modules/diagnostics`) and the ServiceModule auth rate limiter.

The trust settings widen in order — loopback, then private networks, then named entries:

| Key | Default | Effect |
|---|---|---|
| `TrustLoopback` | `true` | Keeps the framework's loopback defaults (`127.0.0.0/8`, `::1`). `false` clears both framework lists. |
| `TrustPrivateNetworks` | `true` | Adds `10.0.0.0/8`, `172.16.0.0/12`, `192.168.0.0/16`, `fc00::/7`. Covers container and tunnel setups without naming a gateway address. |
| `TrustedProxies` | `[]` | Additive. Every entry is parsed by `IPEntry` (`$api/kernel`, Network) and added to `KnownIPNetworks` — a single address is a network of one, and the middleware checks both lists alike. |
| `ForwardLimit` | `1` | Header entries processed, right to left. |
| `ForwardedForHeaderName` | `null` | Read a vendor header instead — `CF-Connecting-IP`, `X-Real-IP`, `X-Azure-ClientIP`. |

**An entry must read as the host it trusts.** `IPEntry` refuses the spellings the BCL would quietly rewrite —
`010.10.10.10` is octal for `8.10.10.10`, `172.17.1` is shorthand for `172.17.0.1` — because this list decides
whose forwarded header is believed. See `$api/kernel` (Network) for the full rule.

**Both flags off with an empty `TrustedProxies` fails startup validation.** Two empty trust lists make the
middleware skip the check entirely rather than match nothing (`checkKnownIps` is false), so every caller's header
would be believed. That is the one unsafe state and it is refused at boot.

Three framework behaviours worth knowing, all measured against `Microsoft.AspNetCore.HttpOverrides` 10.0:

- `ForwardedHeadersOptions.ForwardedHeaders` defaults to `None`, so a bare `UseForwardedHeaders()` is a silent
  no-op. The flags must be set.
- `KnownProxies` and `KnownIPNetworks` **cannot be bound from configuration** — they are get-only and neither
  `IPAddress` nor `IPNetwork` has a type converter. Binding a section onto `ForwardedHeadersOptions` silently
  drops them with no error. Hence the separate options class and the hand-written translation.
- `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true` enables the middleware from the environment **and empties both trust
  lists**. Our `Configure` delegate runs after the framework's and writes `ForwardedHeaders.None` when the feature
  is disabled, so the variable has no effect. Do not document it as a supported option.

The startup log prints the expanded trust list, so the flags are never opaque.

## Override Conventions

**Env vars** — use `__` to separate nested keys. They beat every file; only the command line beats them.

```bash
Settings__Logs__Retention=5
Settings__Enabled=True
```

**Production override files** — place a `<filename>.Production.json` next to the base file.
Only include the keys you want to change. The rest come from the base file.

```json
{
  "Settings": {
    "Enabled": true,
    "Logs": { "Retention": 5 }
  }
}
```

**Connection-string fallback** — for connection strings that contain credentials, use:

```
<NAME>_CONNECTION_STRING=<value>
```

Example: `DATABASE_CONNECTION_STRING=endpoint=https://localhost:1413`

The name is uppercased. The variable is read only when `ConnectionStrings.<Name>` is empty in config.

## Precedence

Higher number wins.

| Priority | Method | Example (Logs.Retention) | Example (ConnectionStrings.Database) |
|---|---|---|---|
| 1 (lowest) | Connection-string fallback | N/A | `DATABASE_CONNECTION_STRING=...` |
| 2 | Base file | `Settings.json` | `ConnectionStrings.json` |
| 3 | Environment file | `Settings.Production.json` | `ConnectionStrings.Production.json` |
| 4 | User secrets, Development only, with `SERVICE_MODULE=True` | `secrets.json` | `secrets.json` |
| 5 | Environment variable | `Settings__Logs__Retention=5` | `ConnectionStrings__Database=...` |
| 6 (highest) | Command line | `--Settings:Logs:Retention=5` | `--ConnectionStrings:Database=...` |

`Program.cs` adds every JSON file first, then environment variables and the command line once. Each
environment file loads right after its base file. Between two files that set the same key, the later one wins:
the core's files load first, then the DiagnosticsModule's, then the ServiceModule's. A module that is off loads
none of its files.

User secrets beat the files only because `AddServiceModuleConfiguration()` adds them after its own files. The
host also loads them by default, below every file, so with the ServiceModule off they lose to any file.

Feature flags are read before any module file loads, from `appsettings.json`, its environment file,
environment variables and the command line. A flag set in a module file does nothing. How a flag reads:
`$api/modules`.

## Feature Flags

All flags are boolean env vars. All default to `False` (disabled). The value is spelled `True` or `False`,
capitalised — `$api/modules` has the three rules that decide how a flag reads, and why lowercase silently is not
one of them.

| Env Var | What it enables | Default |
|---|---|---|
| `SERVICE_MODULE=True` | JWT auth, rate limiting, account management | False |
| `UI_MODULE=True` | the web UI, as Razor Pages — Custom Sizes, the ViPaq Decoder and This Instance | False |
| `SWAGGER_UI=True` | Swagger UI at `/swagger` | False |
| `SCALAR_UI=True` | Scalar UI at `/scalar` (alternative OpenAPI UI) | False |
| `DEBUG_ENDPOINT=True` | `/_debug` — echoes the caller's own request: connection address, every header, and server info. Unauthenticated; use it to read the proxy address when configuring forwarded headers, then turn it off. | False |

`ASPNETCORE_HTTP_PORTS` controls the internal listen port. Default is `8080`.

`BINACLE_ADMIN_CREDENTIALS` — sets the default admin account credentials on first run (ServiceModule only).
Not a feature flag and not in any config file — set it as an environment variable.
Format is defined by ServiceModule; see `$api/modules/service` for details.

```bash
ASPNETCORE_HTTP_PORTS=80
```

See `$api/modules` for how modules are wired at startup.
