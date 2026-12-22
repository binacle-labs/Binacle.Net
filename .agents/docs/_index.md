---
description: Manifest of every file under .agents/docs, grouped by area. Regenerate with just agents all.
---

# Agent Docs Index

Every doc in `.agents/docs/`, grouped by area. Scan for your topic, then read that file. Do not work
from this summary. Task-based entry points ("I want to add a v4 endpoint") are in the "Common Tasks"
table of [README.md](README.md).

## General

```yaml
- file: build-topology.md
  description: "Build & workspace topology — the .slnx solution, npm workspaces, gulp asset copy, Directory.Build.props (including the SonarQubeTestProject rule for support projects), central package management, the global.json test-runner opt-in, the publish/Dockerfile chain, and the NoTargets content projects"
  paths: ["Binacle.Net.slnx", "Directory.*.props", "global.json", "**/*.csproj", "Dockerfile"]
- file: commands.md
  description: "How to set up a clone, run the API and the sites, run tests and benchmarks, and build the Docker image"
  paths: ["justfile", "tooling/**"]
- file: concepts.md
  description: "Fit exits early on first failure; pack continues and returns positions. Both return the same result shape — packed items and unpacked items. Used by both Lib algorithms and API endpoints."
  paths: ["lib/src/Binacle.Lib/Algorithms/**"]
```

## API

```yaml
- file: api/README.md
  description: "Index for API slice docs — endpoints, contracts, service, kernel, presets, and module docs (Diagnostics, ServiceModule, UIModule)"
  paths: ["api/**"]
- file: api/api-client.md
  description: "@binacle/api-client in api/packages/api-client - the hand-written TypeScript client for the v4 API, its committed copy of the OpenAPI document, and the contract test that holds the two together."
  paths: ["api/packages/api-client/**"]
- file: api/configuration.md
  description: "Config file layout, env-var conventions, override precedence, and feature flag list"
  paths: ["api/src/Binacle.Net/Config_Files/**", "api/src/Binacle.Net/Configuration/**"]
- file: api/dependencies.md
  description: "API slice dependency tree — Binacle.Net as composition root, the Kernel floor, the always-compiled modules (Diagnostics, Service, UI), the ServiceModule clean-architecture split, the eight test projects, and who sees internals."
  paths: ["api/**"]
- file: api/endpoints.md
  description: "Endpoint pattern, registration, request validation flow, and route groups for v3 and v4"
  paths: ["api/src/Binacle.Net/v3/**", "api/src/Binacle.Net/v4/**"]
- file: api/kernel.md
  description: "Binacle.Net.Kernel — shared patterns used by all API projects and modules"
  paths: ["api/src/Binacle.Net.Kernel/**"]
- file: api/modules/README.md
  description: "Optional module system — feature flags, structure, available modules"
  paths: ["api/src/Binacle.Net.*Module*/**"]
- file: api/modules/diagnostics.md
  description: "DiagnosticsModule — always-on logging, OpenTelemetry, health checks, and packing logs"
  paths: ["api/src/Binacle.Net.DiagnosticsModule/**"]
- file: api/modules/service.md
  description: "ServiceModule — JWT auth, rate limiting, account/subscription management. Three projects using clean architecture."
  paths: ["api/src/Binacle.Net.ServiceModule/**", "api/src/Binacle.Net.ServiceModule.Domain/**", "api/src/Binacle.Net.ServiceModule.Infrastructure/**"]
- file: api/modules/ui.md
  description: "UIModule — optional Razor Pages demo host. Routes, the webpack and sass build, the applet list, and how error pages are decided."
  paths: ["api/src/Binacle.Net.UIModule/**"]
- file: api/openapi.md
  description: "OpenAPI wiring — IOpenApiDocument, the Kernel transformers (JWT, 429, response descriptions, enum-as-string), what endpoint groups auto-wire, and the external OpenApiExamples package"
  paths: ["api/src/**/OpenApi/**"]
- file: api/presets.md
  description: "What presets are, where they're configured, how route params map to bins, and how to add one for tests"
  paths: ["api/src/Binacle.Net/Configuration/BinPresetOptions.cs", "api/src/Binacle.Net/Config_Files/Presets.json"]
- file: api/service.md
  description: "IBinacleService — method reference for SingleBinAsync, MultipleBinsAsync, SmallestBinAsync, BestBinAsync, CheapestBinAsync; return types, call pattern, and algorithm selection"
  paths: ["api/src/Binacle.Net/Services/**", "api/src/Binacle.Net/Telemetry/**"]
- file: api/tests.md
  description: "api/test integration tests — layout, v3/v4 HTTP conventions, validBinId, preset keys, special bins, base-class asserts, and test host config"
  paths: ["api/test/**"]
- file: api/v3/README.md
  description: "v3 API — stable, do not modify. Endpoints, algorithm selection, response shape, field names, and enum values."
  paths: ["api/src/Binacle.Net/v3/**"]
- file: api/v3/contracts.md
  description: "v3 request and response contracts — field names, outer response wrapper, and enum values for fit and pack."
  paths: ["api/src/Binacle.Net/v3/Contracts/**"]
- file: api/v4/README.md
  description: "v4 API — active development. Endpoints, algorithm selection, parameters, contracts, and response shape."
  paths: ["api/src/Binacle.Net/v4/**"]
- file: api/v4/add-endpoint.md
  description: "Step-by-step guide for adding a new v4 endpoint"
  paths: ["api/src/Binacle.Net/v4/**"]
- file: api/v4/contracts.md
  description: "Request/response contract types, validators, and OpenAPI examples for v4 (v3 follows the same shape)"
  paths: ["api/src/Binacle.Net/v4/Contracts/**"]
```

## CI/CD

```yaml
- file: ci-cd/README.md
  description: "CI/CD — the GitHub Actions workflows in .github/workflows and the shared actions in .github/actions, what triggers each, the conventions they all follow, and the repo variables, secrets and environments they need"
  paths: [".github/workflows/**", ".github/actions/**"]
- file: ci-cd/branches.md
  description: "Branch names — the three kinds in use, the snake_case subject, and the two constraints that are mechanical: Sonar analyses main and pull requests targeting main, and only main or the release/v<x>-<y>-<z> branch named after the version may dispatch the release workflow"
  paths: [".github/workflows/**"]
- file: ci-cd/release-pipeline.md
  description: "The release pipeline in release-docker-image.yml — seven jobs from a dispatched version to a published GitHub release and the git tag it creates last, GHCR as the staging registry, the copy-to-Docker-Hub step a release reaches and a prerelease skips on its way to a GitHub prerelease, the CHANGELOG.md release body, and the Docker Hub page written last"
  paths: [".github/workflows/**"]
```

## Lib

```yaml
- file: lib/README.md
  description: "Binacle.Lib — the algorithm layer, the only project in lib/src"
  paths: ["lib/**"]
- file: lib/algorithm-factory.md
  description: "IAlgorithmFactory — how algorithm instances are created, DI registration, and how tests construct algorithms directly"
  paths: ["lib/src/Binacle.Lib/AlgorithmFactor*"]
- file: lib/algorithms.md
  description: "Packing heuristics (FFD/WFD/BFD) — versions, operation types, trade-offs, and the fit/pack guarantee"
  paths: ["lib/src/Binacle.Lib/Algorithms/**"]
- file: lib/dependencies.md
  description: "Lib slice dependency tree — Binacle.Lib as the single src project, its own result-selection data project, who sees internals (IVT), and the composition-root rule (only Binacle.Net references the packer)."
  paths: ["lib/**"]
- file: lib/models.md
  description: "Lib model types and IWith* interfaces — Bin, Item, packed/unpacked results, and the constraints used in generic type parameters"
  paths: ["lib/src/Binacle.Lib/Models/**", "shared/src/Binacle.Packing/**", "shared/src/Binacle.Geometry/**"]
- file: lib/processors.md
  description: "IAlgorithmProcessor, IBinProcessor, and IMultiAlgorithmBinProcessor — their factories and which algorithms each execution path uses"
  paths: ["lib/src/Binacle.Lib/AlgorithmProcessing/**", "lib/src/Binacle.Lib/BinProcessing/**"]
- file: lib/result-building.md
  description: "OperationResultBuilder — how OperationResult is constructed, status rules, volume percentages, and integrity checks"
  paths: ["lib/src/Binacle.Lib/Models/OperationResultBuilder.cs", "shared/src/Binacle.Packing/Models/**"]
- file: lib/result-selection.md
  description: "IResultSelector, IResultSelectionStrategy, ICostedResultSelectionStrategy, and the four selection strategies — scoring rules, tie-breaking, and how tests verify them"
  paths: ["lib/src/Binacle.Lib/ResultSelection/**"]
- file: lib/tests.md
  description: "lib/test projects — Binacle.Lib.Testing (the one AlgorithmFactories, the scenario checks, the benchmark providers), unit tests, the bench projects in lib/bench with their tiers, and the measure project in lib/measure; CommonTestingFixture, ResultSelectionTestingFixture, and run aliases"
  paths: ["lib/test/**", "lib/measure/**", "lib/bench/**", "shared/test/Binacle.Benchmarking/**"]
```

## Packages

```yaml
- file: packages/README.md
  description: "The TypeScript npm workspaces - where each package lives and what decides it, how they are named, the skeleton each one has, and the two generic ones under packages/, cookies and theme-switcher, in full."
  paths: ["packages/**"]
- file: packages/dependencies.md
  description: "TypeScript packages dependency tree - the npm workspaces and which package imports (and declares) which."
  paths: ["packages/**", "api/packages/**", "shared/packages/**", "vipaq/packages/**"]
```

## Ruby

```yaml
- file: ruby/README.md
  description: "Ruby gems under ruby/ — the generic Jekyll plugins the sites under sites/ load, and which sites load which. The two only the sites read are in sites/ruby/."
  paths: ["ruby/**"]
```

## Samples

```yaml
- file: samples/README.md
  description: "Deployment samples — Docker Compose (minimal, quickstart, prod, service, full) and Kubernetes (minimal); each folder name is a smoke profile name, feature flags, config wiring, and the keep-in-sync rule"
  paths: ["samples/**"]
```

## Shared

```yaml
- file: shared/README.md
  description: "Shared slice — Binacle.Data (the scenario models, compact-string formats, the one embedded-resource reader), Binacle.Data.Providers (the embedded scenario sets and their set classes) and shared/data (the fixture corpus more than one slice reads)"
  paths: ["shared/**"]
- file: shared/apps.md
  description: "shared/packages/apps (@binacle/apps) - the Alpine.js apps behind Everyday Items, Custom Sizes and the ViPaq decoder. The names the hosts write by hand, the events, the call seam, and what each host build must set."
  paths: ["shared/packages/apps/**"]
- file: shared/dependencies.md
  description: "Shared slice dependency tree — Geometry (the BCL-only leaf everything geometric bottoms out on), CompactNotation, Packing, FluxResults, Reporting, Binacle.Data, the scenario models, and Binacle.Data.Providers, the source scenario sets; who references them and who sees internals."
  paths: ["shared/**"]
```

## Sites

```yaml
- file: sites/README.md
  description: "Every site lives under sites/, one directory each - three published, one experimental and local only. What they share, and what is per-site."
  paths: ["sites/**"]
- file: sites/demo.md
  description: "The published Jekyll demo site at sites/demo/ - a box picker home and the three interactive demos, Everyday Items, Custom Sizes and the ViPaq decoder. The look it takes from the design system, its bundles and its assets. `$sites/demo` always means sites/demo/."
  paths: ["sites/demo/**"]
- file: sites/docs.md
  description: "The published Jekyll documentation site at sites/docs/ — versioned API docs with Swagger UI embed. `$sites/docs` always means sites/docs/, never .agents/docs/."
  paths: ["sites/docs/**"]
- file: sites/ruby.md
  description: "sites/ruby/ - the gems only the Binacle sites read, binacle-robots, binacle-docs, binacle-sites-core, binacle-www and binacle-demo. What each stamps and writes, what fails the build, and how their bundle differs from ruby/."
  paths: ["sites/ruby/**"]
- file: sites/www.md
  description: "The published Jekyll marketing site at sites/www/ - its pages, the look it takes from the design system, the exchange data every API sample comes from, and what bites."
  paths: ["sites/www/**"]
```

## Tooling

```yaml
- file: tooling/README.md
  description: "tooling/ — every task the repo can run, called by CI and by hand alike: the test, coverage, openapi, agents, regen, changelog, serve, build, check, image, smoke and ci modules for just, the bench and measure modules, the wrangler configs, the local compose stacks, and emulator state"
  paths: ["tooling/**"]
```

## ViPaq

```yaml
- file: vipaq/README.md
  description: "Binacle.ViPaq — compact binary format for packing results. The wire is defined in PROTOCOL.md; this covers the C# API surface, repo layout, and tests."
  paths: ["vipaq/**"]
- file: vipaq/architecture.md
  description: "ViPaq architecture — the blind encode/decode layer, the layout codecs, and the serializer that chooses. The policy/mechanism split the rebuild keeps."
  paths: ["vipaq/**"]
- file: vipaq/cross-language-testing.md
  description: "ViPaq cross-language wire testing — the C#/TS shared-vector apparatus, its inventory, and the decode-to-input contract"
  paths: ["vipaq/**"]
- file: vipaq/dependencies.md
  description: "ViPaq project dependency tree — who references whom, who can see internals, and the deliberate walls (UnitTests references ViPaq.Data, never Testing; no test project references a generator)."
  paths: ["vipaq/**"]
- file: vipaq/typescript.md
  description: "Binacle.ViPaq TypeScript mirror (vipaq/packages/vipaq) — public API and how it differs from the C# library"
  paths: ["vipaq/**"]
```
