# Changelog

## [Unreleased]

### 🔎 Overview
- **The web UI has a new look, and so do the website, the documentation and the demo site.** All four now share one design.  
- **V4 gained `pack/cheapest-bin`**, for when each bin has its own cost. V4 remains experimental.  
- **The web UI needs no change on upgrade.** Its page addresses and the `UI_MODULE` switch are the same.  

### ⚙️ Core Changes
- **New on V4: `pack/cheapest-bin` returns the cheapest bin that fits the items.** The request is the same as for `pack/smallest-bin`, with a `cost` on each bin, in any unit. When two bins cost the same, the smaller one wins. When no bin packs everything, it returns the bin that packs the most of the items by volume, even if it costs the most, and cost decides only between bins that pack the same amount. A `cost` of 0 is allowed, below 0 is a 422, and a missing one is a 400. The bin comes back without its cost, so match it by its `id`. There is no fit route and no preset route. In traces and metrics its mode is `cheapest_bin`.  
- **A null `bins` or `items` now returns a 400 that names the field, on V3 and V4.** So does a null inside either list. Before, they returned a 500. The message is such as `'items[1]' must not be null.`  
- **On V4, a null `id`, `parameters` or `bin` is now a 400 instead of a 422.** A null counts as a missing value, and a missing field is already a 400. On V3 a null `id` or `parameters` is still a 422. A null `algorithm` is still a 422 on both.  
- **On V4, `pack/smallest-bin` now returns the bin that packs the most of the items when no bin packs them all.** The most is counted by volume, and on a tie the smaller bin wins. Before, it returned the smallest bin, even with nothing packed in it. When a bin packs everything, the answer is the same as before. `fit/smallest-bin` uses the same rule, so when the items fit in no bin, the bin it returns can be a different one. Whether they fit does not change. `pack/best-bin` is unchanged.  

### 🎨 UI Module
- **Every page is redesigned.** As before, nothing on a page is fetched from the internet, so it works on a closed network.  
- **The Packing Demo is now called Custom Sizes.** It is still at `/packing`.  
- **The home page now shows the state of the instance**: the version, which of Swagger UI, Scalar UI, the health checks and the debug endpoint are on, and how many presets are loaded.  
- **The instance page now draws the boxes of each preset.** Press a preset to see every box with its size.  
- **Editing the form on Custom Sizes now clears the results.** Before, the old results stayed next to the new numbers.  
- **`Add bin` and `Add item` now add an empty row.** Before, they filled in a copy of the last bin and an item of random size.  
- **Two rows with the same numbers now work on Custom Sizes.** Before, the API refused the request, because the page gave both rows the same id.  
- **The items that did not fit are now listed under the result, with their sizes.** They were in a tooltip.  
- **The ViPaq Decoder draws every string you add.** Before, only the first one was drawn until you picked another. Each sample now has a `Use` button that adds it, and a string that cannot be read is reported next to the box instead of in a dialog.  
- **The mouse wheel now scrolls the page over the 3D view.** To zoom, hold Ctrl or Cmd and use the wheel. On a phone, two fingers zoom, and a swipe up or down scrolls the page.  
- **The 3D view now works from the keyboard.** The arrow keys step through the items, Space plays them, Shift and the arrows turn the view, and plus and minus zoom.  
- **The theme button now has three settings: auto, light and dark.** Auto follows the system. A choice of light or dark is now forgotten when the browser closes, instead of after a year.  

### 🏗️ Internal Work
- **Some licences changed. Nothing changes for running the image.** The TypeScript API client, now in `api/packages/api-client`, went from AGPL-3.0 to Apache-2.0. The Ruby gems that only the Binacle sites use moved to `sites/ruby/` and went from MIT to AGPL-3.0. The gems left in `ruby/` stay MIT. `NOTICE` lists all of it, and the two fonts that now ship in the image.  
- **Patched a high-severity advisory in `Microsoft.Bcl.Cryptography`**, a denial of service. It comes in through the JWT package, and is now lifted to 10.0.16.  
- **Minor and patch updates to the packages inside the image**: ASP.NET Core, Microsoft.Extensions and Microsoft.Data.Sqlite 10.0.16, OpenTelemetry 1.22.0, Serilog 4.4.2, Npgsql 10.0.4, Dapper 2.1.100 and Alpine.js 3.17.6.  
- **Test and build dependencies updated**: Grpc.Tools 2.86.0, Google.Protobuf 3.37.1, the npm dev tools and the Ruby gems the Jekyll plugins are tested with.  

## [3.2.0] - 2026-11-22

### ⚙️ Core Changes
- **The command line now beats environment variables and config files.** Before, a config file beat it, so `--OpenTelemetry:Otlp:Enabled=true` lost to a `false` in `OpenTelemetry.json`. Environment variables still beat every config file.  

### 🧪 Diagnostics Module
- **Each OpenTelemetry signal can be turned off on its own for OTLP.** `Otlp.Metrics`, `Otlp.Tracing` and `Otlp.Logging` are new keys, each `true` by default, so an existing config sends the same as before. A signal turned off is not exported over OTLP at all. Azure Monitor ignores these keys and still gets all three. With all three off, OTLP sends nothing and a warning is logged at startup.  
- **With any of the three off, the per-signal `OTEL_EXPORTER_OTLP_<SIGNAL>_*` environment variables are not read.** The signals still on share the one endpoint from `Otlp.Endpoint` or `OTEL_EXPORTER_OTLP_ENDPOINT`. With all three on they work as before.  
- **`ServiceInstanceId` is now `null` by default, so each start gets its own unique id.** It shipped as `"1"`, which made every running copy look like the same one. If a dashboard or alert filters on `"1"`, change it, or set `ServiceInstanceId` yourself to keep one id across restarts.  
- **The `AdditionalAttributes` under `Metrics`, `Tracing` and `Logging` are deprecated.** They still work, and a warning is logged at startup when one has values. Move the values to the top-level `AdditionalAttributes`, which applies to every signal. They will be removed in 4.0.0.  
- **Packing spans are now sent in production.** The `Binacle.Net` trace source was only listed in the Development config, so other environments never sent the pack and fit spans. It is now always on, and `Tracing.AdditionalSources` is only for extra sources.  
- **The resource now carries `host.name` and `process.pid`.** Before, only log records carried the machine name and process id, so traces and metrics had no host at all. A value set in `AdditionalAttributes` still wins.  
- **The resource now carries `deployment.environment.name`**, the host environment in lowercase, such as `production`. Dashboards can now split production from development. `OTEL_RESOURCE_ATTRIBUTES` and `AdditionalAttributes` still win over it.  
- **The `Binacle.Net` and `Binacle.Net.DiagnosticsModule` meters and the `Binacle.Net` trace source now carry the Binacle version.** OpenTelemetry sends it with every batch, so a backend can tell which release produced a series.  
- **`OTEL_RESOURCE_ATTRIBUTES` and `OTEL_SERVICE_NAME` now work.** They were read, but lost to the values Binacle sets, so `host.name`, `process.pid`, the instance id and the service name could not be changed through them. They now win over Binacle's defaults and over `ServiceInstanceId`. The top-level `AdditionalAttributes` still wins over them. With Azure Monitor, `OTEL_SERVICE_NAME` also changes the role name.  
- **Health-check requests no longer appear in traces or in the HTTP request metrics.** Each probe made a span and counted as a request, which buried real traffic under probes. The health checks themselves are unchanged.  
- **Health checks can now be opened with a key as well as by address.** Set `AccessKey` in `HealthChecks.json`, or `HealthChecks__AccessKey` in the environment, and send it in the `X-Health-Key` header. A probe whose address changes, such as one on a home connection, then gets in from anywhere. With `RestrictedIPs` set too, either one lets a request in. A wrong key is refused even from an allowed address. With a key set and `RestrictedIPs` empty, only the key gets in. With no key set the header is ignored, so an existing config behaves as before. The key must be at least 32 printable ASCII characters with no spaces, or startup fails. Send it over HTTPS only.  
- **Binacle now sends its own metrics.** On the `Binacle.Net` meter, `binacle.packing.operation.duration` is the time spent packing, in seconds. `binacle.packing.operation.items` is the number of items in an operation, counting quantity. `binacle.packing.results` counts the results returned, by algorithm and status, so it shows which algorithm wins when none is given and how often items do not fit. With packing logs on, the `Binacle.Net.DiagnosticsModule` meter adds `binacle.packing_log.processed`, which counts every entry: written, dropped because the queue was full, lost because the write failed, or not written because the packing log had stopped. On a normal stop or restart the packing log now writes what is queued first, for up to 5 seconds, and only what is left after that counts as not written. Before, every restart lost the queue, and a write in progress at the stop was logged as a failure. After too many failed writes in a row the packing log stops at once and takes no more entries. `binacle.packing_log.queue.size` shows how full the queue is, and `binacle.packing_log.queue.capacity` its limit when `ChannelLimit` is set. Before, a full queue or a failing disk lost entries without any sign.  
- **The packing spans now carry the request and the result.** Each operation span is tagged with fit or pack, the mode, the algorithm asked for, the bin and item counts, and for a single result its algorithm and status. A failed operation marks its span as an error and records the exception.  
- **The packing spans are renamed, and the endpoint spans are gone.** The operation span is now named for the operation and the mode, such as `pack single_bin`, instead of `Single Bin Operation`. `Create Response` is now `create response`, and `Send Channel Request` is now `queue packing_log`. The per-endpoint spans, such as `Pack Custom Bin: v4`, are removed: the HTTP request span already carries the route. The operation's log line uses the new name too.  
- **The `Binacle.Lib` spans are renamed and tagged.** `Process Bins: Loop` and `Process Bins: Parallel` are now `process bins`, and the same for `process algorithms` and `process multi_algorithm_bins`. `Build Operation Result` is now `build result`. Each processor span carries `binacle.lib.processor`, `loop` or `parallel`, and `binacle.packing.operation`, `fit` or `pack`. Each `build result` span carries the result's algorithm and status. They are still sent only when `Tracing.AdditionalSources` lists `Binacle.Lib`, as the Development config does.  
- **Binacle's own metric, attribute and span names are experimental in 3.x.** That covers every `binacle.*` metric and attribute, the span names on the `Binacle.Net` and `Binacle.Lib` sources, and the `Binacle.Net`, `Binacle.Net.DiagnosticsModule` and `Binacle.Lib` meter and source names. A minor release may change one, and the changelog will say so. The built-in names, such as `http.server.request.duration`, follow OpenTelemetry and .NET.  
- **The per-operation log line, such as `pack single_bin completed in 12.3ms`, is now Debug instead of Information.** The span and `binacle.packing.operation.duration` already carry the same time, and at Information every request also sent one log record over OTLP. It no longer shows in the console, the log file or OTLP at the default level. To see it again, set `Serilog:MinimumLevel:Override:Binacle.Net.Telemetry` to `Debug`. `OperationDurationMs` stays in milliseconds.  
- **Log records sent over OpenTelemetry now carry the finished message as their body.** Before, the body was the template, such as `pack single_bin completed in {OperationDurationMs}ms`, with the value only in an attribute. Text values appear in quotes, as Serilog renders them, such as `Now listening on: "https://localhost:7194"`. The attributes and the trace id are unchanged.  
- **`Otlp.Endpoint` is now checked at startup.** With OTLP on, it must be an absolute `http` or `https` URL, such as `http://localhost:4317`. Before, nothing checked it, and a value that is not a URL threw a raw `UriFormatException`. A bad `Otlp.Protocol` next to an endpoint also threw a raw exception before its own check ran. Both now stop startup with a clear message naming the key.  

### 🔌 Service Module
- **With Postgres, database calls now appear in traces and metrics.** Each command gets a span with its SQL text, and no password. Npgsql's own metrics, such as `db.client.operation.duration` and the connection pool ones, are sent too. Nothing changes with OpenTelemetry off. SQLite and Azure Storage send nothing new.  

### 🏗️ Internal Work
- **The OpenTelemetry packages inside the image moved from 1.18 to 1.21.**  
- **Minor and patch updates to the other NuGet packages inside the image**: Scalar 2.21.0, Swagger UI 10.3.1, FluentValidation 12.2.0, Azure.Data.Tables 12.13.0, Microsoft.OpenApi 2.13.1 and the bundled SQLite build 2.1.14.  
- **Test and build dependencies updated**: code coverage 18.12.0, Grpc.Tools 2.85.0 and the time provider testing package 10.11.0.  

## [3.1.1] - 2026-11-16

### 🧪 Diagnostics Module
- **`Otlp.Protocol` accepts `"http/protobuf"`, the value the documentation gives.** Only `"httpProtobuf"` was accepted, so a config copied from the docs failed validation at startup. `"httpProtobuf"` still works.  

### 🏗️ Internal Work
- **Patch updates to the NuGet packages inside the image.** ASP.NET Core and Microsoft.Extensions 10.0.15, Microsoft.Data.Sqlite 10.0.15, Dapper 2.1.89 and Scalar 2.17.14. The `Microsoft.OpenApi` and bundled SQLite pins moved up to what those packages now require.  
- **Build and test dependencies updated**: the GitHub Actions, the npm dev tools (including a critical `handlebars` advisory) and the Ruby gems behind the sites.  
- **The site jobs in CI run on Ubuntu 24.04.** `ubuntu-latest` moved to 26.04, which has no build of the Ruby version the sites use.  

## [3.1.0] - 2026-10-08

### 🔎 Overview
- **The demo now calls V4.** Both the demo site and the UI module inside the image moved off V3.  
- **The demo gained the `Best` algorithm**, which was never reachable from V3, and now shows which algorithm won.  
- V3 endpoints are unchanged and remain stable. V4 remains experimental.  
- **A major tag, `3`, is published beside `3.1` and `3.1.0`.** It follows every minor and patch in the 3 line.  
- **The documentation site keeps one folder per major line**, and the current line is served at the site root. A minor release no longer moves every documentation URL.  
- **The ServiceModule's routes can be called from a browser.** A `ServiceApi` CORS policy covers the token and admin routes, configured beside the existing `CoreApi` one. Nothing is allowed until you list an origin.  

### 🎨 UI Module
- **The packing demo calls `pack/compare-bins` on V4**, where it called `pack/by-custom` on V3. It still packs every bin you give it and still lets you click between the results - the endpoint with the same shape, on the newer version. Nothing about the page's behaviour changed with it.  
- **The algorithm list gained `Best`.** It runs more than one heuristic and returns whichever packed best, and it exists only on V4, so the demo could not offer it before. It is listed as **Try all, keep the best**, to keep it apart from **Best Fit Decreasing**, which is one specific heuristic.  
- **Each result now says which algorithm actually ran**, shown only when you asked for `Best` - with a single heuristic selected it would repeat the dropdown a line below itself. The row splits its columns rather than growing taller.  
- **The demo no longer builds its own HTTP calls.** It goes through the new client package, which owns the request and response shapes.  
- **A rate-limited request now says so.** Hitting the demo too often used to show a message about a response that could not be parsed. It now tells you that you have been rate limited and to wait a moment before trying again.  
- **A result that could not fit everything now says what was left out.** An info button on the result row opens a small panel listing the items that did not fit and how many of each. It opens on hover, on tap and from the keyboard, and it floats over the row rather than making it taller.  
- **The Get results button can no longer stick.** It came back only once something had drawn the packed bin, so a page showing the form without the 3D view could leave it disabled. It now comes back as soon as the answer arrives.  
- **The instance page no longer calls the API to list its presets.** It renders them with the rest of the page, so the list still appears behind a proxy, an auth layer or a CORS rule - which is usually when you are looking at that page. A change to `Presets.json` shows up there after a restart.  
- **The demo site shows unpacked items too.** The tooltip that landed on the packing page inside the image is now on the public demo as well.  
- **The packing page shows the request it just made.** After a run, a `Request` button on the results opens a panel on the right with the call as one `curl` line against the instance serving the page - method, path and the JSON body - with a Copy button where the browser allows it. Paste it into a terminal and it answers. The public demo site does not have it, because the only host it could print is one nobody calls from their own code.  
- **`Try all, keep the best` is now first in the algorithm list and selected when the page opens.** It is the reason the demo moved to V4, so it is what you see first.  
- **A new worked example opens the page: two bins, one item set, two different winners.** First Fit Decreasing fills the first bin where Best Fit Decreasing cannot, and Best Fit Decreasing fills the second where First Fit cannot, so the first thing the page shows is why `Try all, keep the best` exists. The twenty earlier examples are still there under Randomize.  
- **The ViPaq Decoder offers five sample strings.** A Samples button opens a panel of known-good strings, each with a Copy button. Paste one into the decoder to see what a decoded pack looks like before you have a response of your own. Each is a packed result from one of the demo's own worked examples.  

### 🔌 Service Module

- **The token and admin routes carry a CORS policy of their own, `ServiceApi`.** Until now only the packing routes had one, so a browser page could log in against this module only through a proxy. The origins go under a `ServiceApi` key - in `Config_Files/ServiceModule/Cors.json`, or beside `CoreApi` in the one `Cors.json`, since both feed the same section. Absent means closed, as before.  
- **Deleting a subscription and creating a new one for the same account no longer answers 409 on Azure Table Storage.** The account update ran as a merge, which skips a null, so the removed subscription id stayed on the row. It now replaces the row. SQLite and Postgres were not affected.  

### 🏗️ Internal Work

- **Added `binacle-net-client`, a private TypeScript client for the v4 API.** Hand-written, with no generator and no runtime dependencies. It carries its own committed copy of the v4 OpenAPI document, and a test validates the hand-written types against that copy - so a contract change in the API fails a test rather than reaching a page. It covers `pack/compare-bins` to start with. Nothing is published; this remains an internal package, and the OpenAPI documents are still what an integrator generates their own client from.  
- **Restructured `binacle-net-ui` into apps, components and shared code.** It was three flat folders, and 19 of the 25 files in `utils/` turned out to be the visualizer's own internals sitting where any file could import them. The visualizer now owns them and offers an app its component and one contract type. No behaviour changed - the same 348 tests passed before and after, with no assertion edited.  
- **The committed OpenAPI copies are now kept in step as one set.** `just openapi check-site-copies` became `just openapi check-all-copies`, and a new `just openapi sync-all-copies` writes every copy. The check runs on every pull request and on release, as it did before. Nothing calls the sync - a person runs it and commits what it writes.  
- **Added an integration test for CORS.** Nothing asserted `Access-Control-Allow-Origin` before. A preflight from an allowed origin now has a test that fails the way the 2026-09-01 break did, and a second proves that with no `Cors.json` present no origin is allowed at all.  
- **A prerelease never reaches Docker Hub.** A beta is built, signed and smoke tested on GHCR, gets its git tag and a GitHub release marked prerelease, and stops there. `binacle/binacle-net` now only ever receives a released version, and nothing sits beside a release waiting to be deleted.  
- **A prerelease can be dispatched from the `release/` branch named after it.** `release/v3-1-0` may dispatch `3.1.0-beta.*` and no other version; a release still runs from `main` only. The betas of a version come from its branch, so a change to the workflow is proved by a beta before it reaches `main`.  
- **The release logs into Docker Hub with the run's own identity token.** No long-lived registry token is stored for the job that pushes the image; the token is minted per run and expires with it. The Docker Hub page is the one job that still uses a stored token, because the page is written through a different API.  
- **One fewer third-party action runs in the job that holds the registry credential.** Copying the image between registries is a registry call, not a build, and the runner already carries the tool it needs - so the job no longer sets up a builder first.  
- **No job holds a git credential after checkout.** The one tag CI pushed, the site deploy marker, is now created through the GitHub API, so every checkout runs with `persist-credentials: false`.  
- **The three site deploy workflows are one**, with the site chosen at dispatch. Deploys are still by hand.  
- **Sonar waits for its own result** through the scanner's quality gate flag instead of a polling loop, and a workflow-only pull request no longer builds all three documentation sites.  
- **Sonar analysis now runs on every pull request that can carry the token**, in parallel with the existing checks rather than only by hand. It reports and does not block a merge; a pull request from a fork or from Dependabot skips it rather than failing.  
- **CORS moved into the Kernel.** One `Cors` section, one entry per policy name; the core and each module add their own file and name the policy they need, and the Kernel binds the section once, builds the policies from it and validates the registered keys on start. Neither owner holds an options class or a validator any more.  
- **The ServiceModule's OpenAPI document can be exported.** `just openapi generate-service` builds with the module on into its own folder, because that run also changes the v3 and v4 documents, and the copy recipes gained a line for it.  
- **Added `binacle-net-service-client` and `sites/admin`, both experimental and local only.** A hand-written TypeScript client for the token and admin routes, kept honest by the same contract test as the v4 client, and a small Jekyll page that uses it against a local instance. Neither is built, published or deployed by anything.  
- **Added an `Instance` slice to the Kernel** holding what a running instance reports about itself. The feature list moved into it and its values became a small closed set of types, so the presets the instance loaded can sit beside the switched-on features without being mistaken for one. The instance page's javascript is gone with it.  

### 📚 Versioned Docs

Work on the documentation site. Nothing here changes the image you pull.

- **One folder per major line, the current line at the root.** `docs.binacle.net/quick-start/` is the current page; older lines live under `/version/2.1.1/` and `/version/1.3.0/`. A minor release adds to the current folder instead of opening a new one, so URLs stop moving.  
- **Every old URL redirects.** `/version/v3.0.x/...`, `/version/v2.1.x/...`, `/version/v2.0.x/...`, `/version/v1.3.x/...` and `/version/latest/` all land on the page that replaced them.  
- **The `v2.0.x` and `v2.1.x` folders are one `v2.x`**, carrying the whole v2 line, with a note where 2.1.0 added something.  
- **Configuration Basics folded into Configuration, CORS got its own page, and the Integration Guide left the docs.**  

## [3.0.0] - 2026-09-01

Binacle.Net v3.0.0 is a major update from v2.1.1.

> [!Warning]
> **v3.0.0 introduces breaking changes. Existing integrations must be reviewed and updated. V2 endpoints are removed, ViPaq strings from earlier versions no longer decode, and health check IP restrictions are matched differently.**

---

### 🔎 Overview
- **V2 endpoints** were removed.  
- **V4 endpoints** were introduced as experimental.  
- **V3 endpoints** remain stable and unchanged, and are the recommended version.  
- **ViPaq** was rebuilt with a smaller, simpler format. Strings from earlier versions no longer decode.  
- **ViPaq** left experimental status - the format is stable as of this release.  
- **Algorithms** were unified - fitting and packing now share one implementation.  
- **Packing Logs** configuration was flattened, with breaking changes for existing integrations.  
- **Forwarded headers** are now supported, so the real caller is resolved when running behind a proxy or CDN.  
- **Health check IP restrictions** are matched differently, with breaking changes for existing allow-lists.  
- **The demo UI was rebuilt**, its page addresses changed, and it gained a page describing the instance you are on.  
- **The image creates `/app/data`** and gives it to the app user, so a volume mounted there is writable.  
- **The image is signed**, and carries an SBOM and build provenance, so you can verify what you pull.  
- **The image is about a third smaller** - it uses the .NET runtime from its base image instead of bundling a second copy.  
- The project was **restructured**, separating the API, library, and ViPaq into their own roots.  
- **Versioned documentation** now covers every minor line, so older images keep their docs.  
- **The project moved** to the `binacle-labs` organization. Links redirect; the signing identity does not.  
- **Licensing is now stated per part.** The samples, the build tooling, the Ruby gems and the ViPaq and compact notation libraries are permissive, so they can be copied without taking on the code licence. The documentation moved from CC BY-SA 4.0 to CC BY 4.0, which drops the ShareAlike condition on quoting it.  
- **The code licence changed from GPL-3.0 to AGPL-3.0.** Run the image as it ships and there is nothing to do. Change it and run it as a service for other people, and you publish what you changed. The permissive parts stay permissive. Versions up to and including `3.0.0-beta.6` remain under GPL-3.0, and that text is kept at [`LICENSE.GPL-3.0/`](https://github.com/binacle-labs/Binacle.Net/tree/main/LICENSE.GPL-3.0).  

### ⚙️ Core Changes
- Removal of all V2 endpoints.  
- Added **16 experimental V4 endpoints**, covering everything V3 does.  
- V4 splits a request into three shapes. **One bin, one answer** - `fit/bin`, `pack/bin`, and their `{preset}/{bin}` variants.  
- **Many bins, one answer** - `pack/smallest-bin`, `pack/smallest-bin/{preset}`, `fit/smallest-bin`, and `fit/smallest-bin/{preset}` return the smallest bin that works; `pack/best-bin` and `pack/best-bin/{preset}` return the bin the items fill the most.  
- **Many bins, every answer** - `fit/compare-bins`, `pack/compare-bins`, and their `{preset}` variants return one result per bin, in the order the bins were sent.  
- Presets can be **listed** with `presets` or **fetched one at a time** with `presets/{preset}`.  
- V4 is **experimental and can change at any time**. V3 remains stable and is the recommended version.  
- V3 endpoints are unchanged and remain stable, apart from the ViPaq payload.  
- **A non-string `algorithm` value now answers 422 rather than 400.** `"algorithm": 1`, `true` or a list used to come back as `Invalid JSON Format` with no field named. It now comes back as a validation error naming the field - the same answer a misspelled name such as `"FFDD"` has always given. Both statuses were already declared on these endpoints, so the contract has not moved; what changed is which one you get.  
- **ViPaq is no longer experimental.** The format is settled as of this release, where it carried an experimental warning through v2.1.1. A future format change takes a new `Version` code rather than altering the current one, so an older decoder rejects a newer string outright instead of misreading it.  
- Added **forwarded headers** support, configured in `Config_Files/ForwardedHeaders.json`. **Disabled by default.**  
- When enabled, the caller's address and scheme are resolved from `X-Forwarded-For` and `X-Forwarded-Proto` before anything reads them, so rate limiting and health check IP restrictions see the real caller rather than the proxy.  
- Trust is explicit - a proxy on loopback or a private network is trusted by default, anything else must be named. The app **refuses to start** if nothing is trusted, because that would make every caller's header believable.  
- A different header can be read instead, for CDNs that send one - `CF-Connecting-IP`, `X-Real-IP`, `X-Azure-ClientIP`.  
- `ASPNETCORE_FORWARDEDHEADERS_ENABLED` is **ignored**. It switches the underlying middleware on with no proxy verification, which lets any caller choose their own address.  
- `TrustedProxies` entries are **read exactly as written**, the same rule as health check `RestrictedIPs`. `010.10.10.10` used to be read as octal and trust `8.10.10.10`, and `172.17.1` used to mean `172.17.0.1`; both now fail startup validation rather than trusting a host you did not name.  
- Added a **`/_debug` endpoint**, off by default, enabled with `DEBUG_ENDPOINT=True`. It echoes the caller's own request - connection address and headers - for working out what a proxy is sending.  
- A **startup warning** when a forwarding header arrives and does not take effect, either because the feature is off or because the trust list does not name your proxy. Logged once. Without it both states are silent and the app quietly reads the proxy as the caller.  
- **No `Strict-Transport-Security` header is sent.** The `UseHsts` call arrived with the demo UI's template and only ever ran when that UI was on. The image terminates no TLS, so the proxy or CDN in front of it is the only thing that knows whether HSTS is safe to pin, and a browser honours it until it expires.  
- **The image now creates `/app/data` and gives it to the app user.** A volume mounted there is writable with no extra setup. Previously docker created the mount point as root, the app does not run as root, and packing logs and the SQLite database could not be written to a fresh named volume.  
- The image ships `libgssapi-krb5-2`, so Npgsql stops printing `Cannot load library libgssapi_krb5.so.2` at every start. Nothing was broken - the app authenticates with a password, not Kerberos - but the message read like a fatal error.  
- The image carries **OCI labels** - title, description, source, url, documentation, vendor, licence and base image - plus version, revision and created per build.  
- **The description at the top of every API document changed.** The same one-line summary now appears in Swagger UI, Scalar and the image's `description` label.  
- **The image is signed, and ships an SBOM and build provenance.** Signing is keyless, so there is no public key to fetch - the signature is checked against the workflow that produced it - and it covers the digest, so it holds for every tag pointing at that image:

  ```bash
  cosign verify binacle/binacle-net:3.0.0 \
    --certificate-identity-regexp '^https://github\.com/binacle-labs/Binacle\.Net/\.github/workflows/release-docker-image\.yml@refs/heads/main$' \
    --certificate-oidc-issuer https://token.actions.githubusercontent.com
  ```

  The SPDX SBOM and SLSA provenance travel inside the image index; `docker buildx imagetools inspect binacle/binacle-net:3.0.0` lists them.  
- **The project moved to the `binacle-labs` organization, and the signing identity moved with it.** The command above names the new organization. GitHub redirects a moved repository's links, but a certificate identity is written into the signature and does not redirect - a stale one fails the check rather than warning.  
- **The image is smaller - 100 to 110 MB, where the same image built the old way was 150 to 160 MB.** The app is published framework-dependent, so it runs on the .NET runtime already in the `aspnet:10.0` base image instead of carrying a second copy of it. Nothing about running the container changes.  
- **One environment variable was removed - `BINACLEAPI_CONNECTION_STRING`.** The UI module used it to point the demo at another API host. The rebuilt module reads no configuration and always calls the API it is served from, so the variable is now ignored rather than rejected. `Config_Files/UiModule/ConnectionStrings.json` went with it, and the image no longer ships a `UiModule` config folder.  
- Every other environment variable is unchanged.  

### 🧪 Diagnostics Module
- Packing Logs configuration was **flattened** - `Path`, `FileName`, `DateFormat`, and `ChannelLimit` now sit directly under `PackingLogs`.  
- Removed the **fitting** configuration block, now that fitting and packing share one log.  
- Implementations depending on the old nested shape must be updated, or startup validation will fail.  
- The default log path changed from `data/pack-logs/packing/` to `data/pack-logs/`.  
- Packing log entries now include a `Timestamp` field.  
- Added **`RetentionDays`** to `PackingLogs`. When set, packing log files older than that many days are deleted once a day, and each deletion is logged. **Off by default** (`null`) - files are kept until you remove them yourself. Only files matching the configured `FileName` pattern in the configured `Path` are touched, and only at the top level.  
- **`/_health` now reports what the instance is running.** Its `System` entry carried only `Processors`. It now also carries `Version`, `Environment`, `StartedAt` and `Uptime`, plus `Features` - the names of everything switched on, such as `HealthChecks`, `UIModule` or `SwaggerUI` - and `ReservedPaths`, the path prefixes that never answer with a web page. `Processors` is unchanged, so an existing parser keeps working; the new keys are there to check that a configuration arrived the way you meant it to.  
- Health check **`RestrictedIPs` now uses CIDR notation correctly**. The value after `/` was previously read as an address mask, so `192.168.1.0/24` covered nearly the whole IPv4 range instead of 256 addresses. Existing CIDR entries are now **much narrower** than they were.  
- Health check `RestrictedIPs` now matches **IPv4 callers in containers**. Addresses arriving in IPv4-mapped IPv6 form are unmapped before comparison, which they previously were not - no IPv4 entry could match.  
- Removed the **`start-end` range form** from `RestrictedIPs`. Entries such as `192.168.1.0-192.168.1.255` now fail startup validation. Use CIDR instead.  
- `RestrictedIPs` entries are now **read exactly as written**. An IPv4 address must be four plain decimal parts with no leading zeros, and an IPv6 address must be in its short, lowercase form. `010.10.10.10` used to be read as octal and admit `8.10.10.10`; `10.1` used to mean `10.0.0.1`; `167772161` meant the same. All of these now fail startup validation instead of quietly admitting a host you did not name. `192.168.1.1/24` still means the whole `192.168.1.0/24` - that is what CIDR notation means - but the startup log now says so.  

### 🔌 Service Module
- **The Service Module has no public documentation.** Changes to it are listed here like anything else, but no migration steps are given for them. Changes before v3.0.0 were not listed at all. A breaking change to it does not force a major version: a **minor** release can break it, a **patch** will not. If you self-host with `SERVICE_MODULE` enabled, read every minor release before upgrading.  
- **Breaking. The auth token rate limit no longer reads `X-Forwarded-For`.** It partitions on the connection's remote address. Before this, varying the header reset your own login throttle. Behind a proxy with `ForwardedHeaders` off, which is the shipped default, every caller now shares one bucket.  
- **Breaking. An unrecognised enum value in an admin request body is rejected with 422.** It used to be dropped silently, so a `PATCH` carrying a bad `Status` or `Role` returned 204 and applied the rest of the body.  
- **Breaking. SQLite date columns are written in a new format** - UTC, invariant culture. Rows written by an earlier version under a non-invariant culture will not read back.  
- **Three new admin endpoints.** `GET /api/admin/accounts` and `GET /api/admin/subscriptions`, both paged, and `GET /api/admin/account/{id}/subscription`.  
- **The `Location` header on subscription create now resolves.** It pointed at a route that never existed.  
- **Startup configuration errors say what a valid value looks like.** One error per setting instead of up to three, naming the accepted formats and echoing what was supplied. No configuration that started before stops starting.  
- **SQLite connections open with WAL journalling and a 5 second busy timeout.** WAL is persistent in the database file and adds `-wal` and `-shm` files beside it.  
- **The bundled SQLite native library is pinned past GHSA-2m69-gcr7-jv3q**, a memory-corruption advisory. SQLite backend only.  
- **Rate limiting attaches by convention**, so the v4 endpoints are rate limited too.  

### 🎨 UI Module
- **The demo UI was rebuilt.** It was Blazor with an interactive server render mode; it is now Razor Pages, with everything interactive running in the browser. **No SignalR circuit and no WebSocket**, so the demo works behind a proxy or CDN that does not forward one.  
- **The page addresses changed** - `/PackingDemo` is now `/packing`, `/ProtocolDecoder` is now `/vipaq`, and `/Error` is now `/error/{errorCode?}`. Old links no longer resolve.  
- **The demo's static files moved under `/_content/Binacle.Net.UIModule/`.** `/favicon.ico`, `/css/main.css`, `/js/`, `/vendor/` and `/assets/` no longer answer at the root.  
- **API paths never answer with the demo's error page.** A miss under `/api`, `/openapi`, `/swagger`, `/scalar`, `/_health`, `/_debug` or `/_content` returns the bare status or the JSON the endpoint wrote. Only `/api`, `/swagger` and `/scalar` were exempt before, so a miss on `/openapi` or a diagnostics path answered a caller with a web page.  
- **The Protocol Decoder is now the ViPaq Decoder.** Same tool. It reads the **new ViPaq format only**, and strings from earlier versions are rejected.  
- **A new page, `/instance`.** The version and environment this container is running, which features are switched on and where each one answers, and the presets it loaded - so you can see whether your configuration arrived the way you meant it to. It also links to **GitHub Discussions**.  
- **The footer is one line** - copyright, version, licence, GitHub and Docker Hub. The Swagger UI and Scalar links that used to be footer badges are on the instance page, which also says whether each one is switched on.  
- **Nothing on a page is fetched from the internet.** The footer's `img.shields.io` badges are gone, and the stylesheet, the icon font, the logos and the 3D library are all served from the image. An air-gapped install renders the same as any other.  
- **The Packing Demo carries 20 worked examples instead of one**, and its two randomize buttons are now one. The same example always loads, so a link to the page shows everyone the same thing; Randomize moves to a different one. Every example was run against all three algorithms, and each is a set where the bins genuinely disagree - which is the comparison the page exists to show.  
- **Add bin copies the bin above it, and Add item is sized to the bins you already have.** Both used to roll a fresh random box, which could add an item no bin on the page could hold.  
- **The Packing Demo and ViPaq Decoder descriptions were rewritten.** What each tool does is unchanged.  
- **Validation errors from the API are listed again.** The dialog built its message list wrong and always came up empty, so a rejected request opened a dialog with nothing in it.  
- **A decoded bin with a zero side reads `0%` rather than `NaN%`** in the ViPaq Decoder. The bin comes out of a string a visitor pastes in, so a zero side is reachable.  
- **The error page names the problem** - a separate line for 404, 403 and 500 instead of one sentence for all of them - and links back to the home page. **It also answers with the status it names.** Opening it directly used to answer `200`, so a monitor pointed at that address was told the instance was fine.  
- **The demo follows your machine's light or dark setting on a first visit.** It used to start in light mode whatever the machine was set to. The switcher in the header still overrides it, and the choice is still kept in the same `theme` cookie, so anyone who already picked one keeps it.  
- **The theme now sticks on an instance served over plain http.** The `theme` cookie was always written `Secure`, which a browser drops off https, so the demo reset to the default on every page load. It is marked `Secure` only where the page is served over https.  
- **The module reads no configuration at all.** `UI_MODULE=True` is the whole setup - see Core Changes for the variable that went.  

### 📈 Algorithms
- **Fitting and packing now share one algorithm.** Fitting stops early on the first item that does not fit.  
- Packing results are unchanged - the shared algorithm is the previous packing implementation.  
- The separate fitting algorithm family was retired.  

### 🏗️ Internal Work

Work on the repository, the build and the dependencies. The dependency patches, the Binacle.Geometry extraction, the FluxResults move, the packing log rework and the licence label are inside the image; nothing else here reaches it.

- Patched two **high-severity advisories** in transitive dependencies - `Microsoft.OpenApi` and the bundled **SQLite** native library.  
- Extracted **Binacle.Geometry** into its own library.  
- **Took `FluxResults` in-tree** as `shared/src/Binacle.FluxResults`, dropping the NuGet package reference. Only the parts the API uses came over, the namespace changed, and no behaviour did. It has its own unit suite, which the package never had.  
- Reworked the packing log pipeline, moving the generic parts into the Kernel.  
- **Every part of the repository now names its own licence.** A `LICENSE` file now sits beside every part that has its own, `NOTICE` became the full map, and the image's `org.opencontainers.image.licenses` label lists all four. The ten Ruby gems declared MIT with no licence text anywhere, which they now ship, and the image now carries `NOTICE` and the licence text itself rather than only a label.  
- Restructured the repository - the API, library, ViPaq, and shared test data now live in their own roots. No route, contract or configuration moved with it, which is why it is listed here rather than as a change above.  
- Added benchmark suites for algorithms, bin processing, result selection, and ViPaq.  
- Added cross-language ViPaq interop tests between C# and TypeScript.  
- **Rebuilt the release pipeline.** A release is dispatched with a version. It builds the image once, smoke tests it in a staging registry, copies the tested digest to Docker Hub, and creates the git tag and the GitHub release last - so what is published is bit for bit what passed, a failure anywhere leaves Docker Hub untouched, and no tag exists for a release that did not finish. The release body is this changelog, extracted by the workflow.  
- Renamed two top-level folders - `config/` is now `tooling/`, and build output goes to `artifacts/` instead of `build/`.  
- **Added `CONTRIBUTING.md` and a pull request template.** Issues, bug reports and documentation corrections are welcome and the file names them first. Code contributions are not being taken while the contribution terms are written, and the file says that will change.  
- Every GitHub Action is pinned to a commit SHA, kept current by Dependabot.  

### 📚 Versioned Docs

Work on the documentation site. Nothing here changes the image you pull.

- Documentation is now versioned per minor line - `v1.3.x`, `v2.0.x`, `v2.1.x`, `v3.0.x` - so any image can be matched to its docs.  
- Backfilled the `v2.0.x` and `v2.1.x` documentation, which was previously missing.  
- The `latest` documentation now redirects to the current version, so existing links keep working.  

### 🛠️ Migration Guide
To upgrade to **v3.0.0**, follow these steps:

1. **Remove all V2 usage**  
   - Any calls to V2 endpoints must be removed or migrated.
   - Replace `/api/v2/presets`, `/api/v2/fit/by-custom`, `/api/v2/fit/by-preset/{preset}`, `/api/v2/pack/by-custom`, and `/api/v2/pack/by-preset/{preset}` with their V3 equivalents.

2. **Switch to V3 endpoints**  
   - V3 requires an algorithm to be selected, where V2 used a fixed one, and drops V2's other parameters.  
   - See the [v2.1.x documentation](https://docs.binacle.net/version/v2.1.x/) for the old contract.

3. **Regenerate all ViPaq strings**  
   - The format was rebuilt and is not backwards compatible.  
   - Strings from earlier versions no longer decode, and there is no fallback reader.  
   - Re-run the packing request to get a new one. Any stored string - a saved link or a bookmarked result - is stale.  
   - This applies to V3 responses as well, even though V3 is otherwise unchanged.

4. **Do not mix versions**  
   - Images before v3.0.0 produce the old ViPaq format; v3.0.0 onward produces and reads only the new one.  
   - An encoder and a decoder on different sides of this release will not interoperate.

5. **Update Packing Logs configuration**  
   - Move `Path`, `FileName`, `DateFormat`, and `ChannelLimit` out of the nested `Packing` block, directly under `PackingLogs`, and delete the `Fitting` block.  
   - Left in the old shape with `Enabled: true`, startup validation now fails.  
   - Repoint log collection from `data/pack-logs/packing/` to `data/pack-logs/`. The old `packing/` and `fitting/` directories are safe to remove.

6. **Review health check `RestrictedIPs`**  
   - Replace any `start-end` entries with CIDR - `192.168.1.0-192.168.1.255` becomes `192.168.1.0/24`. Left as they are, startup validation now fails.  
   - Re-check any CIDR entry. It now covers what it says, which is far less than before - confirm the addresses you expect are still inside it, or you will lock yourself out.  
   - A range that does not line up with a CIDR boundary must be split into several entries, or widened to the enclosing subnet.  
   - Drop any leading zeros - `010.10.10.10` becomes `10.10.10.10`, and note it used to admit `8.10.10.10`, so check that host was not the one you meant. Write IPv6 entries in the short lowercase form: `2001:0DB8::1` becomes `2001:db8::1`.  
   - If Binacle.Net runs behind a proxy, load balancer or CDN, enable **forwarded headers** as well. Without it the list is compared against the proxy's address and can never match your monitoring system.

7. **Drop `BINACLEAPI_CONNECTION_STRING`**  
   - Delete it from any compose file, Kubernetes manifest or environment file. It is ignored, not rejected, so nothing fails to start and nothing warns.
   - Only affects you if you set it. Pointing the shipped demo at a different API host is no longer possible; the demo calls the API it is served from.
   - Any `Config_Files/UiModule/` directory you mounted or edited can be removed. The image no longer reads it.
   - Bookmarks to `/PackingDemo` or `/ProtocolDecoder` need updating to `/packing` and `/vipaq`.

8. **Update any pinned `cosign verify` command**  
   - The repository moved to the `binacle-labs` organization and the certificate identity moved with it. Replace `ChrisMavrommatis` with `binacle-labs` in `--certificate-identity-regexp`.  
   - Only affects you if you verify signatures in a script or a pipeline. A stale identity **fails** the check, it does not warn - so it reads as a tampered image rather than an out-of-date command.

---

**Full Changelog**: https://github.com/binacle-labs/Binacle.Net/compare/v2.1.1...v3.0.0

## [2.1.1] - 2026-01-12

### Overview
- Internal refactoring.
- Removed Postman metadata from API documentation.
- Updated packages.

### ⚙️ Core Changes
- Removed external dependencies on `ChrisMavrommatis.Features` and `ChrisMavrommatis.StartupTasks` by implementing internal versions.
- Consolidated logging (`ChrisMavrommatis.Logging`) and testing (`ChrisMavrommatis.Shouldly`) utilities into kernel modules and removed `/dep` folder.
- Migrated solution file to new Visual Studio `.slnx` format.
- Updated NuGet packages to latest stable versions.
- Removed Postman-related metadata from API documentation files.

## [2.1.0] - 2025-12-03

### Overview
- Upgraded to .NET 10.
- Added CORS support for the API.
- Various fixes and improvements.

### ⚙️ Core Changes
- Upgraded to .NET 10.
- Added CORS support for main API endpoints (requires setup).
- Fixed various spelling errors.

### 🎨 UI Module
- Improved performance for the visualizer.
- Updated license URL and target in the footer.
- Added cache for the new Docker version badge.
- Added badge for Scalar.
- Both Scalar and Swagger badges will show up when they are enabled only.

## [2.0.1] - 2025-10-02

### Overview
- Fixed an issue with Open api resolving the servers automatically

## [2.0.0] - 2025-10-02

Binacle.Net v2.0.0 is a major update from v1.3.0.

> [!Warning]
> **v2.0.0 introduces breaking changes and new features. Existing integrations must be reviewed and updated.**

---

### 🔎 Overview
- **Service Module** was completely rewritten with new core business logic, breaking all existing integrations.  
- **V1 endpoints** were removed.  
- **V3 endpoints** were promoted from experimental to stable.  
- **Algorithms** were improved, primarily impacting V3 endpoints.  
- **Packing Logs** were updated, with some breaking changes for existing integrations.  
- **API documentation** now follows the OpenAPI 3.0 specification.  
- The project introduces **versioned documentation** with an official site.  [docs.binacle.net](https://docs.binacle.net)

### ⚙️ Core Changes
- Removal of all V1 endpoints.  
- V3 endpoints are now stable and fully supported.  
- Documentation migrated to the OpenAPI 3.0 specification (may affect users relying on the old format).  
- Swagger UI upgraded to OpenAPI 3.0.  
- Added support for **Scalar UI**.  

### 🧪 Diagnostics Module
- Packing Logs removed **legacy fitting** and **legacy packing** modes.  
- These have been consolidated into **packing** and **fitting**.  
- Implementations depending on the old paths must be updated.  
- The default log path changed.  

### 🔌 Service Module
The **Service Module** was entirely rewritten and its business logic has been fundamentally changed.

- Originally designed to power **Binacle.Net as a Service**, the module will now be developed exclusively for that use case.  
- While it remains part of the open-source project (and can still be self-hosted), **no public documentation will be provided**.  
- This change reduces maintenance overhead and ensures focus remains on the core hosted product.  

For additional details, see the [Service Module documentation](https://docs.binacle.net/version/v2.0.x/configuration/service-module/).  

### 🎨 UI Module
- Vendor libraries are now bundled directly into the image rather than loaded from a CDN.  
- Includes various fixes and general UI improvements.  

### 📈 Algorithms
- Enhanced performance for **BFD** and **WFD** algorithms.  

### 🏗️ Internal Work
- Migrated testing framework to **XUnit v3**.  
- Renamed project structure from *Binacle.Net.Api* to simply *Binacle.Net*.  

### 📚 Versioned Docs
- Launched an official documentation site, replacing the GitHub Wiki.  
- Documentation is now properly versioned, preserving older versions for reference.  
- Older versions will be gradually removed as they become obsolete.  

### 🛠️ Migration Guide
To upgrade to **v2.0.0**, follow these steps:

1. **Remove all V1 usage**  
   - Any calls to V1 endpoints must be removed or migrated.

2. **Review log configuration**  
   - All logs under `/app/data/logs` now use the `yyyyMMdd.ndjson` format instead of `log-yyyyMMdd.txt`.

3. **Switch to V2 or V3 endpoints**  
   - Update integrations to use stable V2 or V3 endpoints.  
   - Verify that algorithms behave correctly with the updated logic.

4. **Update Packing Logs usage**  
   - Replace any use of `legacy-fitting` and `legacy-packing` in `/app/data/pack-logs` with the new `packing` and `fitting` paths.

5. **Service Module users**  
   - All integrations with the old Service Module will no longer work.  
   - No public documentation is available - please contact directly if needed.  
   - For self-hosted setups, you will need to rely on the source code, as documentation will not be provided.

6. **Adopt new documentation**  
   - If you previously relied on the legacy JSON documentation, migrate to OpenAPI 3.0.  
   - Use Swagger UI or Scalar UI for interactive references.

---

**Full Changelog**: https://github.com/ChrisMavrommatis/Binacle.Net/compare/v1.3.0...v2.0.0

## [1.3.0] - 2025-03-27

This release introduces **OpenTelemetry** for improved observability, removes **Application Insights**, enhances logging, and restructures internal components for better maintainability.

### Breaking Changes

#### ⚠️ **Application Insights Removed** 
OpenTelemetry has replaced the previous Application Insights integration.
- **Action Required**: Migrate to **Azure Monitor** or another OpenTelemetry-compatible tool to maintain telemetry data.
- The previous integration using Serilog and the old SDK has been removed.


### Overview of New Features & Enhancements
- **OpenTelemetry** - Fully implemented, replacing the previous incomplete version, now supporting export via OTLP Exporter and Azure Monitor.
- **Packing Logs** - Added logs to track API usage for analytics and data gathering.
- **Service Module Logging** - Enhanced logging in the Infrastructure layer to display a clear message when no repository is configured.
- **UI Module Fix** - Resolved an issue where sample data did not reset correctly when new data was entered.
- **Docker Image Update** - Added `.dockerignore` to exclude development configuration files from the Docker image.


### Module-Specific Updates

#### Diagnostics Module
- OpenTelemetry has fully replaced Application Insights, supporting export via OTLP Exporter and Azure Monitor.
- Added Binacle Service Name and Version to logs for better traceability.
- Introduced Packing Logs to track API usage for analytics and data gathering.

#### Service Module
- Enhanced logging in the Infrastructure layer to ensure clearer messaging when no repository is configured.
- Improved error handling during initialization, ensuring clear error messages when the Service Module is not properly configured.

#### UI Module
- Fixed a bug where sample data persisted instead of being properly reset when new data was entered.

### Miscellaneous Changes
- Implemented Diagnostics for internal tracking using Activity Sources, improving telemetry and debugging capabilities.
- Added a `.dockerignore` file to exclude development configuration files from being included in the Docker image.

### Internal Improvements
- Moved configuration files to their respective modules, ensuring they are correctly copied during the build process.
- Addressed compiler warnings and formatted empty types for consistency and maintainability.
- Enhanced extension methods to simplify configuration setup.
- Restricted internal code visibility by moving public code to internal where appropriate.
- Integrated Aspire for local development, streamlining observability.
- Fixed issues with local tooling for Docker, improving the development experience.
-  Restructured the project to improve support for Docker-based samples, including renaming, relocating components, and adding new features.

### Upgrade Notes
- **Action Required**: If you were using Application Insights, you must migrate to Azure Monitor or another OpenTelemetry-compatible tool, as Application Insights is no longer supported.
- No performance or security changes are included in this release, but internal optimizations have been made to improve maintainability and stability.

## [1.2.2] - 2025-02-26

### Overview
- Various fixes.

### UI Module
- Fixed an issue in Packing Visualizer for the Protocol Decoder that was introduced in the camera adjustment in the previous version.

## [1.2.1] - 2025-02-25

### Overview
- Various fixes and improvements.

### Core
- Implemented validation logic to prevent volume overflow, which previously caused crashes.

### UI Module
- Resolved an issue in Packing Visualizer where entering large numbers caused the view to shift out of range. The correct distance is now calculated dynamically.
- Added validation logic to the Packing Demo form, ensuring smoother submission.
- The Packing Demo form now properly reads and displays API errors in the modal.
- Adjusted the close button to ensure proper visibility.

## [1.2.0] - 2025-02-12

### Overview
- Redesigned UI Module with new features.
- Introduced experimental v3 API endpoints; v1 endpoints are now deprecated.
- Introduced Binacle.ViPaq, an experimental Packing Visualization Protocol.
- Various fixes and improvements.

### Core
- Added an experimental v3 API that allows selection of packing algorithms.
- Deprecated v1 endpoints; they will be removed in version 2.0.0.
- Fixed a critical issue causing algorithms to exit prematurely.
- Documentation updates for new features and changes.
- Introduced Binacle.ViPaq, an experimental Packing Visualization Protocol that serializes packing results for efficient storage, transport, and easy copy-pasting.

### UI Module
- Complete UI redesign.
- Migrated from Materialize CSS to Beer CSS.
- Added Dark Mode support.
- Added Protocol Decoder applet to decode ViPaq-encoded data.
- Packing Demo now utilizes the experimental v3 API with algorithm selection support.

### Miscellaneous
- Removed Newtonsoft.Json dependency; migrated to System.Text.Json.
- Replaced FluentAssertions with Shouldly due to licensing changes.
- Replaced Bruno files with .http files for better compatibility with Rider and Visual Studio.
- Added a Docker sample for running the UI Module only.
- Various project tooling improvements.
- Added tests for the v3 API endpoints.
- Added initial tests for ViPaq.

## [1.1.4] - 2025-01-08

### Overview
Updated NuGet Packages

## [1.1.3] - 2024-11-26

### Overview
Migration and Improvements

### Core
Added Metadata class to hold information about the project

### UI Module
Added Improvements to the front end and reqorked badges

### Misc
Updated Project to plan to migrate to new repository

## [1.1.2] - 2024-11-25

### Overview
Update build

### Misc
Updated build proceedure planed migration to another dockerhub organization

## [1.1.1] - 2024-11-25

### Overview
Bug fixes

### UI Module
Critical fix in visualizer that caused it to not work due to internal improovements.
Fix in footer badge to display version 9

## [1.1.0] - 2024-11-25

### Overview
.Net 9
Various fixes
Tests

### Core
Updated projects to use the .Net 9 framework.
Fix in Packing service to order bins by volume.

### UI Module
Fixes in visualizer and camera adjustments.

### Misc
Docker Image now uses the unpriviled user provided by Microsfot instead of running as root.
Various algorithm changes that are in test.

### Tests
Refactored tests and benchmarks. 
Added packing efficiency tests for experimentation with new algorithms.

## [1.0.1] - 2024-10-11

### Overview
Bux Fixes
Text correction

### Core
Fixed logging of dimensions to be the correct sequence.
Corrected Swagger UI texts so BInacle.Net's slogan is uniform.

### Service Module
Corrected Swagger UI texts

### UI Module
Corrected Swagger UI texts so BInacle.Net's slogan is uniform.

## [1.0.0] - 2024-10-08

### Overview
Massive overhaul of the aglorithms. 
Added version 2 of the Binacle.Net API.
Internal restructures.
Service Module api changed.
Added UI for Packing visualization.

### Algorithms
Algorithms now are separated to Fitting and Packing as functions.

### Core
Added Version 2 to the API which supports Fitting and Packing
V1 remained unchanged. There will be plans to deprecate it in the future.

### Diagnostics Module
Health checks, Telemetry and logging now reside in their own module.

### Service Module
All endpoints are now prefixes with /api. this was done to separate the api from the front end

### UI Module
A New module exists that provides basic visualization of the Packing algorithms.

## [0.8.5] - 2024-08-30

### Overview
Nuget Package updates & internal restructure

### Details
- Updated all nuget packages
- Removed the following dependent projects as they were each made into a nuget package:
  - `ChrisMavrommatis.Results` 
  - `ChrisMavrommatis.Features` 
  - `ChrisMavrommatis.StartupTasks` 
  - `ChrisMavrommatis.Endpoints ` 
  - `ChrisMavrommatis.MinimalEndpointDefinitions` 

## [0.8.4] - 2024-07-22

### Overview
Minor and major improvements

### Details
- Code warning fixes 
- Updated swagger documentation for clarity and visibility in `ByPreset` and `ByQuery` endpoints
- Removed dependent project `ChrisMavrommatis.SwaggerExamples` as it was made into a nuget package

## [0.8.3] - 2024-07-18

### Overview
- Added reason to logging in find fitting bin

## [0.8.2] - 2024-07-18

### Overview
- Changed logged found bin
- Added open telemetry and export to azure in Service Module
- Disabled live metrics in application insights in Service Module

## [0.8.1] - 2024-07-12

### Overview
- Updated nuget packages

## [0.8.0] - 2024-05-21

### Overview
- Internal Restructure and maintenance.
- Added Experimental `v2` endpoint to Binacle.Net.
- Fixes
- Changes and added features in Service Module.


#### Binacle.Net Api
- Added experimental V2 endpoints.
- Changed Serilog file logs path to `/data/logs`.
- Added a Json converter that handles string to nullable enum gracefully `JsonStringNullableEnumConverter`.
- Fixed severe issue in Binacle.Net core that sent items without quantity.


#### Service Module
- Added Startup task to ensure admin user exists on startup.
- Added `IsActive` to Users.
- Fixed an issue on `EnsureAdminUserExistsStartupTask` that initialized the user with the email instead of the password.
- Added Update user endpoint.
- Added Swagger examples for token & user endoints.

##### Service Module  / Infrastructure Azure Tables
- Added normalization for the email as row key.

#### Internal
- Repository restructure to conform to OSS standards.
- Broke up `ChrisMavrommatis` project to smaller ones as these are dependencies and part of `Binacle.Net`.
- Merged the common test projects to a `TestsKernel`.
- Broke up lib into lib & abstractions to facilitate separation of concerns and be able to have `TestsKernel` depend on abstractions only.
- Brought requests in `res` folder instead on `res/Requests/`.
- Added Results in the style of discriminated unions as well as typed results.
- Added Shared kernel Project for the api.
- Restructures Service module to clean architecture style to allow multiple infrastructure providers.
- Endpoint restructure on Service Module to v0.
- Renamed Service Module Integration Tests to ServiceIntegration tests as adding the module slightly affects the core functionality by adding rate limiting.
- Improved Minimal endpoint definitions to include groups.
- Broken up the endpoints in service module to each endpoint in separate file.
- Added dependency StartupTasks.
- Internal restructure to Service Module.
- Restructured config files, added ConnectionStrings.
- Changes In swagger example to take application/json type only.

##### Tests
- Added Service integration test to ensure proper configuration of services.
- Added Service Integration Tests.
- Restructures in Tests

## [0.7.1] - 2024-04-29

### Overview
There are no functional changes in the core of Binacle.Net only in Service Module.

### Changes

#### Binacle.Net Api
- Updated swagger documentation to include link in Dockerhub.

#### Service Module
- Added a helper to resolve the connection string.
- Table Service client is now registered through AddAzureClients
- Added Serilog Default level for Azure.Core
- Updated swagger documentation to include link in Dockerhub.
- Used the secret in config instead of assembly attribute

#### Misc
- Corrected the list presets request in Binacle.Requests.http

#### API Tests
- Broke up Binacle.Net Api Integration tests into two project for separation of concerns
- Added Common tests project for the apis

## [0.7.0] - 2024-04-28

First public release
