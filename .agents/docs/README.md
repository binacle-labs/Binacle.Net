---
id: docs
description: Repo overview and index of agent documentation
verified: 2026-12-16
check: The repo layout table matches `ls -d */` at the root plus the subpaths it names; the workflow list matches .github/workflows/; the just module list matches tooling/*.just. The root-directory set itself is deliberately not in `paths:` — see below.
paths:
  - ".github/workflows/**"
  - "tooling/*.just"
---

# Binacle.Net — Agent Docs

Binacle.Net is an API that checks if items fit in boxes (fit) and packs them with position data (pack).
Built with ASP.NET Core (.NET 10) Minimal APIs. Main code is C#.

## Repo Layout

> **What `paths:` can and cannot watch here.** The two entries above fire when a workflow or a `just` module is
> added or removed, which is most of what goes stale in the table below. **The set of top-level directories is
> not among them**: a pathspec broad enough to catch a new root folder (`*/`) matches every commit in the repo
> and would report this file as stale forever. So a new or deleted root directory has to be noticed by a reader,
> not by the date check.

| Path | What it is |
|---|---|
| `api/src/Binacle.Net` | Main API — entry point, versioned endpoints, `Program.cs` |
| `api/src/Binacle.Net.Kernel` | Shared tools: endpoint registration, OpenAPI, feature flags, validation |
| `api/src/Binacle.Net.DiagnosticsModule` | Diagnostics middleware, always on |
| `api/src/Binacle.Net.ServiceModule` | Optional module (3 projects): JWT auth, rate limiting, account management |
| `api/src/Binacle.Net.ServiceModule.Domain` | Domain layer for ServiceModule — entities and repository interfaces |
| `api/src/Binacle.Net.ServiceModule.Infrastructure` | Infrastructure layer for ServiceModule — DB providers |
| `api/src/Binacle.Net.UIModule` | Optional: the web UI, as Razor Pages — Custom Sizes, the ViPaq Decoder and This Instance |
| `api/test/Binacle.Net.IntegrationTests` | HTTP tests for v3 and v4 endpoints |
| `api/test/Binacle.Net.DiagnosticsModule.IntegrationTests` | What the OpenTelemetry pipeline exports, with OpenTelemetry, health checks and packing logs on |
| `api/test/Binacle.Net.ServiceModule.IntegrationTests` | Tests for auth and rate limiting (ServiceModule only) |
| `api/test/Binacle.Net.UIModule.IntegrationTests` | Page routes and rendered markup, with the demo on and off (UIModule only) |
| `api/test/*.UnitTests` | One unit suite per source project — `Binacle.Net`, `Kernel`, `DiagnosticsModule`, `ServiceModule`, `UIModule`. `Kernel.UnitTests` is split by feature folder |
| `api/packages/` | The TypeScript clients for the API - `@binacle/api-client` (`$api/api-client`) and the experimental `@binacle/service-client` |
| `lib/src/Binacle.Lib` | Core bin-packing algorithms and processors |
| `shared/src/Binacle.Packing` | The packing vocabulary shared between `Binacle.Lib` and the API layer |
| `lib/test/` | Lib unit tests and `Binacle.Lib.Testing` |
| `lib/data/` | The result-selection fixtures, the generated suites and known-answers copy, and `Binacle.Lib.Data`, which reads them |
| `lib/tools/` | `Binacle.Lib.DataGenerator` - records what every algorithm returns, at the version the lib's factory builds, for every scenario, into `lib/data/<suite>/` (whole problem plus `Results`), and copies `shared/data/known-answers` to `lib/data/known-answers` |
| `lib/measure/` | `Binacle.Lib.PackingEfficiency` - packs every scenario and writes `lib/results/measurements/` |
| `lib/bench/` | The lib benchmarks, one BenchmarkDotNet project per question |
| `vipaq/src/Binacle.ViPaq` | Compact binary format for encoding packing results |
| `vipaq/test/` | ViPaq unit tests and `Binacle.ViPaq.Testing` |
| `vipaq/data/` | The packed results ViPaq encodes, and `Binacle.ViPaq.Data`, which reads them |
| `vipaq/measure/` | `Binacle.ViPaq.EncodedSize` - encodes every pack and writes `vipaq/results/measurements/` |
| `vipaq/bench/` | `Binacle.ViPaq.Benchmarks` - the ViPaq timings |
| `vipaq/packages/vipaq/` | `@binacle/vipaq`, the TypeScript mirror of ViPaq |
| `shared/src/Binacle.Geometry` | Shared geometry leaf — generic `IWith*` interfaces + concrete `Dimensions<T>`/`Coordinates<T>` (BCL-only, referenced by Packing, ViPaq and CompactNotation, and through Packing by lib) |
| `shared/src/Binacle.CompactNotation` | Shared compact-string parser/formatter (`LxWxH (X,Y,Z) [Q]`) |
| `shared/src/Binacle.FluxResults` | Result and union types the service module returns instead of throwing |
| `shared/data/Binacle.Data` | Shared scenario models and the readers |
| `shared/data/Binacle.Data.Providers` | The shared scenario sets, for the generators and the API tests |
| `shared/test/Binacle.CompactNotation.UnitTests` | Tests for the shared compact notation |
| `shared/test/Binacle.FluxResults.UnitTests` | Tests for the shared result and union types |
| `shared/test/Binacle.Reporting` | The runner-and-reporter loop and the markdown writer the measure projects use; the data tools use only its `RepositoryRoot` |
| `shared/test/Binacle.Benchmarking` | The BenchmarkDotNet config every bench project runs with |
| `packages/` | The generic TypeScript packages, `cookies` and `theme-switcher`. Every npm workspace package and its folder is in `$packages` |
| `shared/packages/` | The TypeScript packages more than one slice reads - `@binacle/design-system`, `@binacle/apps`, `@binacle/compact-notation` |
| `ruby/` | Ruby gems (Jekyll plugins) |
| `sites/` | Every published site, one directory each (`$sites`) |
| `sites/docs/` | Jekyll documentation site — the published one (`$sites/docs`), not `.agents/docs/` |
| `sites/demo/` | Jekyll demo site (`$sites/demo`) |
| `sites/www/` | Jekyll marketing site (`$sites/www`) |
| `sites/admin/` | Jekyll admin site - experimental, local only, never built or deployed |
| `sites/ruby/` | Not a site: the gems only the sites read (`$sites/ruby`) |
| `api/requests/` | HTTP request files for manual testing (subfolders: v3, v4, Service) |
| `samples/` | Docker and Kubernetes deployment samples (user-facing starting points) |
| `tooling/` | Every task the repo can run, called by CI and by hand alike — the `just` modules (agents, bench, build, changelog, check, ci, coverage, image, measure, openapi, regen, serve, smoke, tests), the scripts they call, the wrangler configs, local compose, emulator state |
| `.github/workflows/` | The GitHub Actions workflows — the PR gate, the shared image tests, the shared site tests, Sonar, CodeQL, the release pipeline, image smoke, the Docker Hub overview push, and the site deploy (`$ci-cd`) |
| `shared/data/` | Fixture data more than one slice reads — `or-library/` (raw), `bischoff-suite/`, `custom-problems/`, `demo-samples/` |
| `assets/` | Shared images and the vendored swagger-ui, copied into the docs, demo and www sites and the UI module by `gulpfile.js`, which also copies the design system's fonts and mark |
| `LICENSE.GPL-3.0/` | The GPL-3.0 text, kept because images and tags published before v3.0.0 link to this path |
| `lib/results/`, `vipaq/results/` | Measured results. `measurements/` is what the measure projects write and overwrite, so a change is a diff; `benchmarks/` holds bench runs kept by hand; each file at the root answers one question from those two |
| `artifacts/` | Build output only — `binacle-net/`, one folder per site, `openapi*/`, `tests/`, `coverage/`. Never edit |

## Commands

See Commands (`$commands`) — how to set up a clone, run the API and the sites, run tests and
benchmarks, and build the Docker image.

## Common Tasks

| Task | Read these |
|---|---|
| Add a v4 endpoint | `$api/endpoints`, `$api/v4/add-endpoint`, `$api/v4/contracts`, `$api/service`, `$api/kernel`, `$api/openapi` |
| Add or understand a contract type | `$api/v4/contracts`, `$api/v4/add-endpoint` |
| Work with ServiceModule (auth, rate limiting) | `$api/modules/service`, `$api/modules` |
| Understand startup and module wiring | `$api`, `$api/modules`, `$api/kernel` |
| Understand fit vs pack | `$concepts` |
| Understand how results are selected | `$lib/result-selection`, `$lib/processors` |
| Understand how OperationResult is built | `$lib/result-building` |
| Add or modify algorithm processing | `$lib/algorithm-factory`, `$lib/processors` |
| Add or modify a lib test | `$lib/tests`, `$shared` (scenario data & formats) |
| Add or modify an API integration test | `$api/tests`, `$shared` (scenario data & formats) |
| Work with presets | `$api/presets`, `$api/v4` |
| Understand v3 vs v4 differences | `$api/v3`, `$api/v4` |
| Work with ViPaq | `$vipaq` |
| Configure modules / env vars / overrides | `$api/configuration` |
| Run behind a proxy / resolve the real client IP | `$api/configuration`, `$api/modules/diagnostics` |
| Run or deploy with Docker / Kubernetes | `$samples`, `$commands`, `$build-topology` |
| Understand the build & workspace layout | `$build-topology`, `$commands` |
| Change a GitHub Actions workflow | `$ci-cd`, `$tooling` (the recipe it calls) |
| Understand how the image gets released | `$ci-cd/release-pipeline`, `$build-topology` |
| Add a CI check or a PR gate | `$ci-cd`, `$tooling` |
| Name a branch, or open one | `$ci-cd/branches` |

## Slice Docs

- Concepts (`$concepts`) — fit vs pack; ideas that span slices
- API (`$api`) — endpoints, contracts, service, kernel, modules (Diagnostics, ServiceModule, UIModule)
- Configuration (`$api/configuration`) — config file layout, env-var conventions, feature flags
- Lib (`$lib`) — algorithms, processors, result building and selection; lib tests
- Shared (`$shared`) — Binacle.Data scenario models, Binacle.Data.Providers scenario sets, compact formats; OR-Library data
- ViPaq (`$vipaq`) — `Binacle.ViPaq` binary format and TypeScript mirror
- Packages (`$packages`) — TypeScript npm packages
- Ruby (`$ruby`) — the generic Ruby/Jekyll plugins
- Sites (`$sites`) — every published site, and what they share
- Site Gems (`$sites/ruby`) — the gems only the sites read, `binacle-robots`, `binacle-docs`,
  `binacle-sites-core`, `binacle-www` and `binacle-demo`
- Docs Site (`$sites/docs`) — the published Jekyll site at `sites/docs/`
- Demo Site (`$sites/demo`) — the published Jekyll site at `sites/demo/`
- WWW Site (`$sites/www`) — the published Jekyll site at `sites/www/`
- Samples (`$samples`) — Docker & Kubernetes deployment starting points
- Tooling (`$tooling`) — every task the repo can run: the `just` modules, scripts, local compose, emulator state
- CI/CD (`$ci-cd`) — the GitHub Actions workflows, their conventions, vars and secrets; the release pipeline
  is `$ci-cd/release-pipeline`
- Build Topology (`$build-topology`) — solution, npm workspaces, asset copy, Docker build chain
