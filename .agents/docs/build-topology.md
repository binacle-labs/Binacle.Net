---
id: build-topology
description: Build & workspace topology — the .slnx solution, npm workspaces, gulp asset copy, Directory.Build.props (including the SonarQubeTestProject rule for support projects), central package management, the global.json test-runner opt-in, the publish/Dockerfile chain, and the NoTargets content projects
verified: 2026-12-16
check: Every solution folder and project list matches Binacle.Net.slnx; the cross-slice edges against the site Gemfiles, the webpack configs and gulpfile.js, and the global-Using claim against a grep for `<Using Include=` over **/*.csproj; Directory.Build.props, Directory.Packages.props, global.json and Dockerfile match the repo root; the content .proj list resolves to files that exist; the root package.json scripts and devDependencies match
also_update:
  - commands
  - samples
  - ci-cd
paths:
  - "Binacle.Net.slnx"
  - "Directory.*.props"
  - "global.json"
  - "**/*.csproj"
  - "Dockerfile"
---

# Build Topology

How the pieces fit together — the solution, the JS workspaces, the asset copy, the shared MSBuild props, and the
Docker build. For the commands themselves see `$commands`.

## Solution — `Binacle.Net.slnx`

The repo uses the XML `.slnx` solution format. Its projects - `.csproj`, `.proj`, `.dcproj` and `.rbproj` - are
grouped by solution folder, mirroring the repo slices:

- `/lib/src/`, `/lib/data/`, `/lib/test/`, `/lib/measure/`, `/lib/bench/` — `Binacle.Lib` (the only src project), `Binacle.Lib.Data` (the lib's scenario sets, result selection, known answers), `Binacle.Lib.UnitTests` + `Binacle.Lib.Testing`, `Binacle.Lib.PackingEfficiency`, and the benchmark projects (`Binacle.Lib.Benchmarks.Algorithms`, `.ParallelAlgorithms`, `.ParallelBins`, `.ParallelOverhead`, `.ResultSelection`, `.Scaling`)
- `/api/src/`, `/api/test/` — `Binacle.Net`, `Binacle.Net.Kernel`, the three modules (+ ServiceModule.Domain/.Infrastructure), three integration-test projects and five unit-test projects (one per source project that has unit tests: `Binacle.Net`, `Kernel`, `DiagnosticsModule`, `ServiceModule`, `UIModule`)
- `/vipaq/src/`, `/vipaq/data/`, `/vipaq/test/`, `/vipaq/measure/`, `/vipaq/bench/`, `/shared/src/`, `/shared/data/`, `/shared/test/` — ViPaq + `Binacle.ViPaq.Data` + `Binacle.ViPaq.UnitTests` and `Binacle.ViPaq.Testing` + `Binacle.ViPaq.EncodedSize` + `Binacle.ViPaq.Benchmarks` + `Binacle.Geometry`, `Binacle.CompactNotation`, `Binacle.Packing` and `Binacle.FluxResults` (in `shared/src`) + `Binacle.Data` (in `shared/data`) + `Binacle.Reporting`, `Binacle.Benchmarking`, `Binacle.CompactNotation.UnitTests` and `Binacle.FluxResults.UnitTests` (in `shared/test`)
- `/vipaq/tools/` (`Binacle.ViPaq.VectorGenerators`, `Binacle.ViPaq.PackedDataGenerator`), `/lib/tools/` (`Binacle.Lib.DataGenerator`), `/shared/tools/` (`Binacle.OrLibrary.Converter`) — standalone generators, not referenced by the shipped projects
- `/samples/`, `/samples/docker/` (`.dcproj` — quickstart, minimal, full, service, prod), `/samples/kubernetes/` (one `.proj`), `/api/` (requests), `/artifacts/`
- `/sites/` — `sites/docs/docs.proj`, `sites/demo/demo.proj`, `sites/www/www.proj`, `sites/admin/admin.proj`, and the site gems' `sites/ruby/ruby.rbproj`
- Outside any solution folder: `assets/assets.proj`, `tooling/tooling.proj`, `ruby/ruby.rbproj`
- `/_root/` — loose files (`.dockerignore`, `.editorconfig`, `.gitignore`, `.netconfig`, `Directory.Build.props`, `Directory.Packages.props`, `Dockerfile`, `global.json`, `gulpfile.js`, `package.json`, README)

## Shared C# props — `Directory.Build.props`

Applies to **every** C# project in the repo. Four unconditional properties:

```xml
<TargetFramework>net10.0</TargetFramework>
<Nullable>enable</Nullable>
<ImplicitUsings>enable</ImplicitUsings>
<NoWarn>$(NoWarn);AD0001</NoWarn>
```

So all C# is .NET 10, nullable-enabled, implicit-usings on. (No `LangVersion` or version props are set here.)

`AD0001` is suppressed because `Xunit.Analyzers`' `MemberDataShouldReferenceValidMember` crashes on valid member
data in xunit 3.2.2 (referenced as `xunit.v3.mtp-v2`, see below) — an analyzer bug, and AD0001 is raised by the
analyzer driver so editorconfig severity cannot reach it. The file carries the full reasoning.

### `SonarQubeTestProject` — the support projects {#sonar-test-projects}

A fifth property is set **conditionally**: any project whose directory path contains `/data/`, `/test/`, `/measure/`, `/bench/` or `/tools/` gets
`<SonarQubeTestProject>true</SonarQubeTestProject>`. The path is normalised to forward slashes first, because
`MSBuildProjectDirectory` is separator-native and the match would miss on Linux otherwise.

The Scanner for .NET identifies a test project by its `Microsoft.NET.Test.Sdk` reference. No project here has one -
the MTP test projects do not need it - so the folder rule is what marks the xunit suites too, and the support
projects beside them: the data projects,
`Binacle.Lib.Testing`, `Binacle.ViPaq.Testing`, `Binacle.Reporting`, `Binacle.Benchmarking`, the benchmark projects, the
measure projects, and the generator/converter tools. Without the property the scanner reads all of them as product code, which put 1203
lines into the coverage denominator that no test will ever cover (measured when there were ten projects, so
the real figure is now a little higher) and ran the product rule set over them (`S101` on benchmark class
names, `S2223` on the scenario key holders). Deriving it from the folder — `data/`, `test/`, `measure/`, `bench/` or `tools/` —
means a new support project is classified by where it lives, with nothing to remember.

The property is read only by the scanner's own targets, which are injected during a Sonar run and absent
otherwise, so a normal `dotnet build` never sees it. Sonar still applies **test-scope** rules to these files —
the `[AssertionMethod]` markers that answer `S2699` stay load-bearing.

## Package versions — `Directory.Packages.props`

The repo uses **Central Package Management**. Every NuGet version lives in this one file as a `PackageVersion`;
a csproj writes `<PackageReference Include="Serilog" />` with **no** `Version`. NuGet fails the restore with
**NU1008** if a project names a version anyway, so the file cannot be bypassed by accident.

That guard is the point. The test packages are referenced by every test project, and before this the
version was written out once per project - a bump that missed one file is exactly how the xunit/CodeCoverage platform
mismatch got in.

Two entries are used by no code and exist only to constrain the graph: `Microsoft.OpenApi` and
`SQLitePCLRaw.lib.e_sqlite3`. Both carry a floor (a transitive dependency would otherwise resolve to a version
with a known advisory) and a ceiling (the next major breaks). The reasoning sits next to each version, and the
csproj that names the package points here rather than repeating it.

Adding a package is two edits: the `PackageVersion` here, the `PackageReference` in the project.

## Test runner — `global.json`

Root `global.json` holds one key and no SDK pin:

```json
{ "test": { "runner": "Microsoft.Testing.Platform" } }
```

That is the .NET 10 opt-in to the Microsoft.Testing.Platform (MTP) `dotnet test`. It is not optional here: the
test projects run on **MTP v2**, and the .NET 10 SDK dropped the VSTest bridge those used to fall back to, so
without this file every C# test fails with "Testing with VSTest target is no longer supported". The opt-in is
repo-wide - once set, every test project must be an MTP one.

Two consequences for anything that shells out to `dotnet test`:

- The project comes from `--project`, never a bare path. A bare directory is now an error.
- Runner options go straight on the command line, **not** after a `--`. See `tooling/tests/dotnet.sh`.

The xunit reference is `xunit.v3.mtp-v2`, not plain `xunit.v3`. Same xunit version, different platform adapter:
`xunit.v3` pins `xunit.v3.mtp-v1`, which is MTP 1.x. `Microsoft.Testing.Extensions.CodeCoverage` moved to MTP 2.x
in 18.1.0, so the two cannot both be current - mixing them loads MTP 2.x under a v1 adapter and throws
`TypeLoadException` on `IDataConsumer` before a single test runs.

There is no `xunit.runner.visualstudio` and no `TestingPlatformDotnetTestSupport` property. Both belong to the
VSTest path this repo no longer has: the adapter bridged xunit to VSTest, and the property was the MTP **v1**
opt-in that `global.json` replaced. The xunit project template still emits both, so a new test project needs them
stripped. The one property that stays is `UseMicrosoftTestingPlatformRunner`, which makes the project a
standalone runner executable.

## JS workspaces & asset copy

Root `package.json` (name `binacle-net`, `private`) declares the workspaces: `packages/*`, `api/packages/*`,
`shared/packages/*`, `vipaq/packages/*`, `api/src/Binacle.Net.UIModule`, `sites/docs`, `sites/demo`, `sites/www`
and `sites/admin`.

**Every javascript build in the repo is a member, and `package-lock.json` at the root is the only lock file.**
One `npm ci` installs all of them, with one copy of each package. That matters most for `three`: only the design
system's 3D view imports it, but two copies in one bundle would make a mesh from one fail `instanceof` against
the other.

Root dev dependencies are `gulp` and `concurrently` (the latter is what lets one `just serve` run jekyll and
webpack together under a single Ctrl-C), and its only scripts are the asset-copy tasks:

- `npm run copy-assets-to-docs` → `gulp copy-assets-to-docs`
- `npm run copy-assets-to-demo` → `gulp copy-assets-to-demo`
- `npm run copy-assets-to-www` → `gulp copy-assets-to-www`
- `npm run copy-assets-to-uimodule` → `gulp copy-assets-to-uimodule`

`just assets` runs all four, and `just install` runs it after the npm and bundler installs.

`gulpfile.js` copies shared `assets/` (images, js, css, fonts, and the vendored `LICENSE`/`NOTICE` files) into
the docs, demo and www sites and the UI module's `wwwroot/`. Each target also gets the fonts and the mark from
`shared/packages/design-system`. The mark is that package's `mark/mark.svg`, copied to `media/logo/binacle-logo.svg`,
the address the sites ask for; `assets/` holds no second copy. The favicons and the logo's PNG sizes stay in
`assets/`, because each site serves them at fixed addresses from its root. `sites/admin` gets no copy. One `IGNORE`
block holds what each target skips, with the reason beside it — only docs takes `lib/`, which now holds swagger-ui
alone. Each of the four runs its own webpack build — see docs site (`$sites/docs`), demo site (`$sites/demo`),
marketing site (`$sites/www`) and the UI module (`$api/modules/ui`).

**To re-measure that `IGNORE` block**, grep each target for `lib/<name>` outside its own `lib/` folder; what
nothing references is what can be skipped. The copy is one-way and never deletes, so a target that stopped
loading a library still has the files until someone removes them by hand.

## Docker build chain

The Dockerfile is **single-stage** — the publish happens outside it, in the `build` just module
(`tooling/build.just`):

1. `just build publish` copies the assets into the UI module and runs its `npm run build` (dotnet collects
   static web assets at publish time), then `dotnet publish -c Release -o artifacts/binacle-net
   --no-self-contained --runtime linux-x64` of `api/src/Binacle.Net/Binacle.Net.csproj`.
   **Framework-dependent** — the runtime comes from the base image, so the app layer is ~18 MB rather than
   ~123 MB.
2. `Dockerfile` (`mcr.microsoft.com/dotnet/aspnet:10.0`) carries the constant OCI labels, sets
   `ARG VERSION → ENV BINACLE_VERSION`, installs `libgssapi-krb5-2` (Npgsql probes for GSSAPI on every
   connection), does `COPY ["artifacts/binacle-net", "."]` plus `NOTICE` and `LICENSE.AGPL-3.0`, creates
   `/app/data` owned by `$APP_UID`, then sets `USER $APP_UID` and `ENTRYPOINT ["dotnet", "Binacle.Net.dll"]`.
3. `just build image [version]` does step 1 then `docker build --build-arg VERSION=<version>
   -t binacle-net:<version> .` (default `local`), plus the three per-build OCI labels (version, revision,
   created). It stops there — run it with `just image up full`. CI builds the same image the same way; see
   CI/CD (`$ci-cd`).

`artifacts/binacle-net` is not configurable: the Dockerfile hardcodes it in its `COPY` and `.dockerignore`
allowlists it (with `NOTICE` and `LICENSE.AGPL-3.0`, and nothing else), so the publish has to land exactly
there.

There is no `EXPOSE`/`ASPNETCORE_HTTP_PORTS` in the Dockerfile — the aspnet:10.0 base defaults to port 8080;
compose/k8s map it. `artifacts/` is **output only** (generated `binacle-net/`, one folder per site, the `openapi*/`
output, plus `tests/` and `coverage/` from a test run) — never edit it. Each folder is named after what produced it, so a
look at `artifacts/` says which artifact is which.

## Content projects (`Microsoft.Build.NoTargets`)

Several `.proj` files don't compile anything — they use the `Microsoft.Build.NoTargets` SDK to pull non-code files
into the solution (and travel with build output): `assets/assets.proj`,
`tooling/tooling.proj`, `sites/docs/docs.proj`, `sites/demo/demo.proj`, `sites/www/www.proj`,
`sites/admin/admin.proj`, `api/requests/requests.proj` and `samples/kubernetes/minimal/minimal.proj`.
The Docker samples use `Microsoft.Docker.Sdk` `.dcproj` files instead. None of these affect the C# build.

**`lib/results/` and `vipaq/results/` are deliberately not in the solution.** They are markdown - written by
the measure projects, benchmark reports kept by hand, and one file per question read from both - never built,
so they carry no `.proj` and no solution folder. Open the markdown directly.

## Cross-slice edges, and the ones no project file declares

Derived 2026-08-17 from every `*.csproj`, `package.json`, `Binacle.Net.slnx`, both Gemfiles, both webpack
configs, the `Dockerfile`, the gulpfile and the `just` modules, then verified three ways — XML parse, an
independent shell re-derivation, and npm's own resolver. Re-checked 2026-08-27; the JavaScript and Gemfile edges
again 2026-11-09, by reading the manifests.

- **`lib` and `vipaq` are not standalone.** Both sit on `shared/src/Binacle.Geometry` in `src`, not only in
  tests.
- **No C# edge goes upward.** No project under `shared/` references `lib/` or `api/`. **The JavaScript does:**
  `shared/packages/apps` depends on `@binacle/api-client` in `api/packages/` and on `@binacle/vipaq`.
- **`vipaq/tools` reaches into both `lib` and `shared`.**
- **The sites are not graph leaves.** Their Gemfiles load `../../ruby/jekyll-*` and `../ruby/binacle-*` by
  path, demo's and www's also the design system as a gem, and the `package.json` of docs, demo and www names
  `@binacle/design-system`. `sites/demo/webpack.config.js` names the folders of `apps`, `api-client`, the design
  system's `pack-view` and `vipaq/packages/vipaq` to split its chunks. "Agents must not edit it" and "it is a
  leaf in the graph" are different claims.
- **`api/src/Binacle.Net.UIModule` is a JavaScript consumer too.** It has its own `package.json`,
  `tsconfig.json` and `webpack.config.js`, and that config names the same folders `sites/demo` does. A
  slice that was C#-only sits on both graphs.
- **There is no cycle between `shared/packages` and `vipaq`.** Shipped code flows one way, `apps` to `vipaq`;
  only test support and tool files cross back. `@binacle/compact-notation` sitting in `dependencies` rather than
  `devDependencies` in `vipaq/packages/vipaq/package.json` is the single line that makes the two folders look
  cyclic.
- **`.github` is a slice and sits above `tooling`.** It hashes `.config/dotnet-tools.json` and names
  `tooling/ci/sonar-analysis.xml`.

**Many global `Using` declarations have no matching `ProjectReference`** — in
`api`, `lib`, `shared` and `vipaq` alike. Every one resolves transitively, so they all compile today, and
**every one breaks the day the project it borrows from stops referencing what it borrows.** Whether the fix is
added references or a decision that transitive resolution is fine here has never been settled.

## `tooling/` vs `samples/`

`tooling/` holds **every task the repo can run**, CI included — one `just` module per `.just` file, local
compose files, and emulator state. `samples/` are
**user-facing deployment starting points** to copy and run the published image. See `$commands` for
the scripts and samples (`$samples`) for the deployment examples.
