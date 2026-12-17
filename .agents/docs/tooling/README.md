---
id: tooling
description: "tooling/ — every task the repo can run, called by CI and by hand alike: the test, coverage, openapi, agents, regen, changelog, serve, build, check, image, smoke and ci modules for just, the bench and measure modules, the wrangler configs, the local compose stacks, and emulator state"
verified: 2026-12-16
check: "Script list, tooling/agents/ holds generate-index.py and indexes.toml and the agents module calls the script, tests.just recipes and its four group recipes and the three runners in tooling/tests/, coverage.just recipes, openapi.just, agents.just, regen.just, changelog.just and the two changelog.*.sh beside it, bench.just, measure.just, serve.just, build.just (the API publish/image pair and the three site builds), check.just and its lychee.toml, image.just as a door onto tooling/image/*.sh (the stack script and the four verify checks, whose certificate identity must match SECURITY.md) and smoke.just recipes, ci.just recipes and the tooling/ci/*.sh files they call, and the compose stack/file/service table match tooling/"
also_update:
  - commands
  - samples
paths:
  - "tooling/**"
---

# Tooling

`tooling/` holds **every task the repo can run** — the just modules for tests, coverage, OpenAPI, the
agent indexes, the build, the image stacks and the smoke suite, plus the benchmarks, local Docker
Compose and emulator state. CI calls these same recipes rather than keeping its own copy, so a workflow step
and a maintainer typing the command do the same thing. It is **not** a deployment template; user-facing
deployment starting points live in samples (`$samples`). For the quick "how do I run X" reference see
`$commands`; this doc describes what's in the directory.

## Scripts and `just` modules (run from the repo root)

| Script | What it does |
|---|---|
| `serve.just` | **Not a script** — the `serve` module for the root `justfile`, everything run **from source**. `just serve api [profile]` runs the API via `dotnet run -lp <profile>` (`Normal`/`WithServiceModuleOnly`/`WithUiModuleOnly`/`WithAllModules`, aliases `N/S/U/All`, default `Normal`); `just serve docs`, `just serve demo` and `just serve www` run jekyll with the sass and webpack watches from `sites/<site>`, and `just serve admin`, experimental and local only, runs jekyll with the webpack watch alone; `just serve services-up [-d]` / `just serve services-down` bring up what the API talks to |
| `tests.just` + `tests/*.sh` | **The `test` module plus the three runners** - `dotnet.sh`, `rspec.sh`, `jest.sh`, one per language, in `tooling/tests/` with the `ruby-coverage.rb` that `rspec.sh` loads. The module holds the names and the lists and every name is a door onto a runner; the runners are files so `just check scripts` reads them. One recipe per suite, run with `just test <name>`, plus four group recipes — `image`, `sites`, `all` and `all-with-services`. The tests are `[private]`, so completion offers the four groups; a bare `just test` prints every test name. The three test lists in it are the only copy of the set of tests, and `all` is written out as the sum of the other two with nothing run twice. A group is for a laptop; CI names every test as its own step. See `$commands` for the list |
| `measure.just` | **Not a script** — the `measure` module for the root `justfile`. `just measure lib` and `just measure vipaq` run the slice's measure project (`lib/measure/Binacle.Lib.PackingEfficiency`, `vipaq/measure/Binacle.ViPaq.EncodedSize`), which writes its reports into the slice's tracked `results/measurements/`; `just measure all` both |
| `bench.just` | **The `bench` module.** One recipe per benchmark project and tier under `<slice>/bench/`, each recipe's comment its cost. Every recipe starts with `lib-` or `vipaq-`. The tier is the first word of the class name (`Smoke_`, `Sample_`, `Full_`); `lib-result-selection` and `lib-scaling` have one tier each and run `--filter '*'`. Every recipe takes one optional word, `dry | quick | precise`, meaning the dry, short and default job, and then an optional launch count: each case runs in that many processes, which is the only way a run-to-run spread shows. `[arg(..., pattern=...)]` checks both before anything runs. What differs per recipe is the job with no word, named in its comment and passed on its own line (short: smoke, full, the two parallel-identical recipes, result-selection, `vipaq-smoke`; default: sample, overhead, scaling, `vipaq-sample`). **One private `_bench_run` recipe holds the only `dotnet run` line and the only copy of the word-to-job mapping**; each recipe calls it with its project, its filter and its own default, so a recipe body is one line. `lib-algorithms-full` is the exception: it asks inside its script, not with `[confirm]`, so `dry` skips the prompt, then calls `_bench_run`. Each project's `Main` is `BenchmarkProgram.Run` from `shared/test/Binacle.Benchmarking`, which exits 1 when nothing ran or a case failed - BenchmarkDotNet itself exits 0. The BDN config is C# there too, so no config file sits here. Per case, the default job costs 13-20 s whatever the method does and `short` about 5 s (read from the BDN 0.15.8 source, 2026-09-21); `short` keeps Mean and Ratio but widens Error and RatioSD, so a ratio under 1.1 needs the default job. Today: `lib-algorithms-smoke`, `-sample`, `-full`; `lib-parallel-algorithms-identical` and `lib-parallel-bins-identical` (no tier: each runs the `Identical_` classes, the bins one takes the algorithm first); `lib-parallel-overhead` (no tier, `--filter '*'`); `lib-result-selection`; `lib-scaling`; `vipaq-smoke`, `-sample` |
| `build.just` | **Not a script** — the `build` module for the root `justfile`, **everything this repo builds**. `just build publish` runs the asset copy and the UI module's `npm run build`, then publishes the API (`-c Release -o artifacts/binacle-net --no-self-contained --runtime linux-x64`) — the bundles first, because dotnet collects static web assets at publish time; `just build image [version]` publishes then `docker build -t binacle-net:<version>` (default `local`), applying the three per-build OCI labels. `just build docs`, `just build demo` and `just build www` build the three Jekyll sites under `sites/` into gitignored `artifacts/docs`, `artifacts/demo` and `artifacts/www` — asset copy, then `npm run build` for the stylesheet and the scripts, then `jekyll build` with `_config.yml,_config.prod.yml`; they mirror `just serve <site>` and are the build half of that pair, and the deploy workflow hands what they produce straight to the host. None starts compose and none needs `sudo`, so CI calls them as they stand — see `$ci-cd` |
| `check.just` | **Not a script** — the `check` module for the root `justfile`. `just check links` checks the internal links in all three built sites with `lychee --offline`, `just check links <site>` one of them, `just check links-external <site>` every link including other people's servers, `just check workflows` runs actionlint over `.github/workflows`, and `just check actions` greps the `.github/actions` manifests for the `vars`/`secrets` expression actionlint cannot see, and `just check scripts` runs shellcheck over `tooling/*.sh` and `tooling/ci/*.sh`. All three list the files they were handed and end with a count, so a clean run reads differently from one that never started. Reads `artifacts/<site>`, so the site has to be built first — it stops with a pointer to `just build <site>` rather than checking nothing. `tooling/check.lychee.toml` holds the URLs it must never check and is named with `--config`, because lychee only finds a config in the working directory by itself |
| `coverage.just` | **Not a script** — the `coverage` module for the root `justfile`. Runs the tests with the collector attached and writes to gitignored `artifacts/tests/` + `artifacts/coverage/`; see `$commands` |
| `coverage.run.sh`, `coverage.table.sh` | The bodies behind `just coverage run` and `just coverage table`. Files rather than recipe bodies so `just check scripts` covers them. `coverage.run.sh` also merges the gem reports into one `ruby.json` for a `sonar` run; `coverage.table.sh` prints the per-suite table and the run's exit code. `tests/ruby-coverage.rb` is what `RUBYOPT` loads to start SimpleCov |
| `openapi.just` | **Not a script** — the `openapi` module for the root `justfile`. `just openapi generate [dir]` builds the v3/v4 documents into gitignored `artifacts/openapi/`, `just openapi generate-service [dir]` builds the service document into `artifacts/openapi-service/` with ServiceModule on - its own folder, because turning the module on changes v3 and v4 too - `just openapi lint [dir]` generates then Spectral-lints them against `tooling/openapi.spectral.yaml`, named with `--ruleset` and run with `--fail-severity=warn` so a warning fails the run, `just openapi check-all-copies` generates then fails if any committed copy has drifted from the generator, and `just openapi sync-all-copies` generates then writes them. `check-all-copies` and `sync-all-copies` run both generators. The copies are the docs site's two for the current version, the API client's `api/packages/api-client/spec/v4.json` - v4 only, so no v3 - and the service client's `api/packages/service-client/spec/service.json`. The docs folder compared is the one `current:` names in `sites/docs/_data/versions.yml`, read with a `shell()` at the top of the module; the frozen folders beside it never are. **No workflow calls `sync-all-copies`** - CI only checks |
| `agents.just` | **Not a script** — the `agents` module for the root `justfile`. `just agents all` regenerates the `_index.md` manifest for `.agents/rules`, `.agents/docs`, `.agents/design`, `.agents/plans` and `.agents/memory` (grouped by area); `just agents generate-index <name>` does one. The recipes call `agents/generate-index.py` |
| `agents/generate-index.py` | The generator behind that module. Python, not shell: nothing in CI calls it, so it can use a real parser. Reads `indexes.toml` beside it, walks `.agents/<name>/` and writes the manifest. Sorts by byte order, so two machines produce the same file |
| `agents/indexes.toml` | What `generate-index.py` writes — one table per manifest with its heading and blurb, the group names whose capitalisation cannot be guessed, and which front matter keys become entry fields. A directory under `.agents/` is indexed only if it has a table here |
| `regen.just` | **Not a script** — the `regen` module for the root `justfile`. The five generators whose output is **committed**: `just regen or-lib-scenarios` (OR-Library text → `shared/data/bischoff-suite`), `just regen vipaq-packed-data` (that plus `custom-problems`, packed → `vipaq/data/packed`), `just regen lib-data` (every scenario run with every algorithm, at the version the lib's factory builds → whole problem plus `Results` in `lib/data/bischoff-suite`, `custom-problems`, `demo-samples`; also copies `shared/data/known-answers` → `lib/data/known-answers`), `just regen vipaq-interop-vectors` (the C# and TS interop halves plus the header bytes → `vipaq/test-vectors`), `just regen demo-samples` (`shared/data/demo-samples` → the demo's sample set in `shared/packages/apps`), `just regen all` in dependency order, and `just regen check` which runs `all` then fails if any generated `.json` moved. None takes an argument — each tool runs every generator in its list so it cannot half-run. **No workflow calls `check`**. This module covers data generated *into* the repository and nothing else — the committed OpenAPI copies are checked by `just openapi check-all-copies`, not here |
| `changelog.just` + `changelog.extract.sh`, `changelog.check.sh` | **The `changelog` module plus its two scripts**, one per recipe. Reads `CHANGELOG.md` at the repo root. `just changelog extract <version\|Unreleased>` prints one release's section, with its headings promoted from `###` back to `##` for a release body; `just changelog check <version\|Unreleased>` exits 1 if that section is missing or empty. The release workflow calls both, so CI and a laptop parse the file the same way and the exact body can be previewed before the release is dispatched — see `$ci-cd/release-pipeline` |
| `image.just` + `image/*.sh` | **The `image` module plus one script per operation** - the same door shape as `ci.just`, for the same reason: a `.just` body can be neither run nor shellchecked, and `just check scripts` covers `tooling/image/`. Runs what `build.just` produced: `just image up [full\|volume\|bind]` (default `full`) and `just image down [name]`; extra arguments pass through to `docker compose`. `up` creates and opens the bind-mounted folders first, and every stack stops with a pointer to `just build image` if `binacle-net:local` is missing. **Two recipes are the odd ones out** — `just image verify <version> [check]` reads a *published* image off Docker Hub - or off GHCR, where a prerelease stops - and `just image dockerhub-overview <version>` renders the Docker Hub page; neither builds anything and neither logs in. See below |
| `smoke.just` | **Not a script** — the `smoke` module for the root `justfile`. Tests the image rather than the code. `just smoke test-structure [image]` runs `container-structure-test` against `tooling/smoke/structure.yaml`; `just smoke test <profile> [image]` does up → hurl → down for one profile; `just smoke up`/`down` are the manual halves; `just smoke all [image]` builds, checks the structure once, then runs every profile. Every recipe takes the image last, default `binacle-net:local`, so a published tag can be smoked too |
| `ci.just` + `ci/*.sh` | **The `ci` module plus one script per operation.** The shell a workflow runs, kept out of the YAML: a `.just` body can be neither run nor shellchecked on its own, and a `.sh` file is both - `just check scripts` is what actually checks them. `ci.just` is a door - two lines per recipe - and `tooling/ci/<name>.sh` is the code. The operations: `changed-paths`, `gate`, `deploy-message`, `create-tag`, `deploy-summary`, `sonar-summary`, `check-release-ref`, `check-version`, `check-release-tag`, `changelog-section`, `moving-tags`, `copy-tags`, `github-release`, `release-summary`, `pull-image`, `smoke-summary`, `codeql-summary`, `dockerhub-version`. Four more scripts sit beside them with no recipe - `install-actionlint.sh`, `install-container-structure-test.sh`, `install-hurl.sh`, `install-lychee.sh` - each called by path from the matching composite action, because an action that installs a tool must not need `just` installed first. Every one takes its inputs as arguments and reads no `github.*` context, so all of them run on a laptop; the ones that print `key=value` are teed into `$GITHUB_OUTPUT` and the ones that write a summary fall back to `/dev/stdout`. See `$ci-cd` |
| `cloudflare/` | **Not a script** — one wrangler config per site: `docs.wrangler.jsonc`, `demo.wrangler.jsonc` and `www.wrangler.jsonc`, plus a `README.md`. They are the whole deployment configuration for the three sites. **Nothing here is run by hand** — `deploy-site.yml` calls `wrangler deploy --config` against the site it deploys; see `$ci-cd` |

The launch profiles live in `serve.just`.

The TS tests (`ts_*`) run jest from the repo root. Run
`just install` first — it does the root `npm install` (the packages are npm workspaces, so one install covers
them all), `bundle install` for all three jekyll sites, for `ruby/` and for `sites/ruby/`, and copies `assets/` into
`sites/docs/`, `sites/demo/`, `sites/www/` and the UI module's `wwwroot/`.

## Local Docker Compose

**Each file sits with the module that runs it.** `serve.services.yml` brings up what the app talks
to and no binacle-net at all, so it belongs to `serve`, alongside `just serve api` (and it is what the
Postgres/AzureStorage tests need). The three under `image/` follow `just build image` and answer a
different question — does the shipped image work — so they are the `image` module's stacks, and that is why
only they check for `binacle-net:local`. The five under `smoke/` answer a narrower question again — does it
work *as configured* — and are driven entirely by `just smoke`, never by hand.

**Three stacks come out of the image files.** `volume` and `bind` are one container differing only in where
`/app/data` goes, so `image/local.yml` serves both and `stack.sh` picks with `-p` and `BINACLE_DATA_DIR` out
of its table.
`image/full.yml` `include:`s that file and `serve.services.yml`, and merges `image/full.override.yml` onto
the app for its storage and telemetry — so postgres, azurite and the dashboard are declared once, in
`serve`, and the app once, in `image/local.yml`.

| File | Module | Command | Project name | Runs |
|---|---|---|---|---|
| `serve.services.yml` | `serve` | `just serve services-up` | `binacle-net-services` | **Backing services only** — `aspire-dashboard`, `azurite`, `postgres`. No API. The only place those three are declared |
| `image/full.yml` | `image` | `just image up full` | `binacle-net-full` | **Full** — `include:`s the other two files and declares nothing itself; the app's storage and telemetry are in `full.override.yml` beside it, merged under the include. Local image + `azurite` + `postgres` + `aspire-dashboard`, all modules on; injects `OpenTelemetry.Production.json` on top of the `JwtAuth.json` it inherits. All three storage backends run; Postgres wins on provider order, swap by moving the comment. The `image` module's default |
| `image/local.yml` | `image` | `just image up volume` | `binacle-net-volume` | **Simple** — the local image alone, ServiceModule on SQLite, data in the named volume `binacle-net-data` |
| `image/local.yml` | `image` | `just image up bind` | `binacle-net-bind` | **Simple** — the same file, with `BINACLE_DATA_DIR` set by the recipe so `/app/data` is a bind at `tooling/data`, written `../data` because the file reads paths from `tooling/image/`. Compose then drops the volume declaration, so this stack leaves none behind |
| `smoke/<profile>.yml` | `smoke` | `just smoke up <profile>` | `binacle-smoke-<profile>` | **Throwaway stacks** — `minimal`, `quickstart`, `prod`, `service`, `full`, one per smoke profile, and each name is also a `samples/docker/` folder. Storage is a named volume dropped on teardown, so they need no `_prepare`. They take the image from `$BINACLE_IMAGE` (default `binacle-net:local`); `service`/`full` inline `JwtAuth.json` and raise `RateLimiter__ApiUsageAnonymous` so a second run inside the hour does not go red on 429s; `prod` mounts its own `Presets.json` so reading it back proves the config-mount path |

Each file carries its own `name:` as a fallback, but `stack.sh` passes `-p` — two stacks share one file, so
without it `up bind` would recreate the `volume` container. **One table in `tooling/image/stack.sh` holds the
mapping** — four columns per stack: compose file, project name, `/app/data`, and the other folders it
bind-mounts. `up` and `down` both go through it, so the two and the folder setup cannot
disagree about what a name means, and it is the only place an unknown name is rejected. `smoke.just` gets the
same guarantee for free, since the profile name **is** the filename.

**Both named volumes carry a fixed `name:`** — `binacle-net-postgres` and `binacle-net-data` — so compose does
not prefix them with the project. That is what makes `serve services-up` and `image up full` one database
rather than two that look alike, and it means `-v` in either place wipes it for both. The two also publish the
same 5432, so they cannot run at once; the second one fails on the port, loudly, and leaves the first alone
(checked 2026-08-15).

### What compose does here — tested 2026-08-15 against compose v5.4.0

Four behaviours the shape above rests on. They were **run, not reasoned**. Do not re-derive them.

- **`include:` resolves an included file's relative paths against that file's own directory.** `-f a.yml -f
  b.yml` resolves every path against the **first** file instead. Same two files, same `./azurite` source, two
  different answers. **This retires the subfolder trap**: the 2026-08-07 attempt to move these files into a
  subfolder was reverted because the shared azurite bind silently stopped being shared — that was an `-f`
  failure, and `include:` does not have it. The image files sit in `tooling/image/` (since 2026-11-22), and
  `serve.services.yml`, included from there, still binds `tooling/azurite`.
- **An including file cannot change an included service.** Compose 2.40.3 refuses it: `services.binacle-net
  conflicts with imported resource` (tested 2026-11-22). The change goes in an override file listed under the
  include, `path: [local.yml, full.override.yml]`, which merges key by key the way `-f` does; everything the
  override does not name carries through, so it is not a second copy of the app. The merge reads every
  relative path from the first file's folder, which is why the two sit side by side. An included `name:` is
  ignored in favour of the including file's.
- **`${BINACLE_DATA_DIR:-app_data}:/app/data/` is what switches a named volume for a bind.** Unset gives
  `type: volume`; `./data` gives `type: bind` at the resolved absolute path **and drops the top-level
  `volumes:` declaration**, so the bind stack leaves no orphan volume. A value with no leading `./` is read as
  a volume name and refuses to start — `refers to undefined volume data: invalid compose project` — which is
  the good outcome: it fails before anything writes data where nobody looks.
- **A fixed volume `name:` is shared across projects** with no `external: true` and no pre-creation step.
  `down -v` still removes it when nothing else references it, and prints `Resource is still in use` when
  something does. Both are legible; what compose does **not** do is warn that the volume being dropped is
  shared by another stack.

**A bare `just image up` means `full`**, the expensive stack, because that is the one that exercises the whole
image, which is what the module is for.

### Do not

- **Give postgres a bind mount**, in any file, for any reason. It chowns its data directory to its own user
  and locks it to 0700, leaving a folder in the repo nobody can read — and `docker build` walks the whole
  context, so the next build fails on it. The named volume is deliberate and survives every rename.
- **Compose these together with `-f a.yml -f b.yml`.** Path resolution, above. That is the exact failure that
  got the 2026-08-07 attempt reverted.
- **Have `image/stack.sh` call a recipe in `serve.just`, or the reverse.** The `mkdir` and `chmod` lines are
  copied on purpose.
- **Let `image/local.yml` default `BINACLE_DATA_DIR` to a path.** The recipe sets it for `bind` and unsets it
  for the other two. Inside the file, unset must stay the named volume — otherwise a bare `docker compose -f`
  run starts leaving container-owned folders in the repo, and one of those fails the next `docker build`.
- **Drop `-p`** and rely on the file's own `name:`. Two paragraphs up for why.

## Rendering the Docker Hub page

`just image dockerhub-overview <version>`, a door onto `tooling/image/dockerhub-overview.sh`. `.github/dockerhub-overview.md` is the page Docker Hub shows,
and it carries `{{VERSION}}`, `{{MINOR}}` and `{{MAJOR}}` rather than a version — so it is right for every release instead
of for the one it was written in. This recipe fills them in and prints the result; it writes nothing.

**Here for the same reason `changelog extract` is.** The release workflow calls it and pipes the output to the
Docker Hub API, so what you read locally is exactly what gets published.

Two guards, both of which fail the release step rather than publishing:

| Guard | Why |
|---|---|
| Rejects a version with a hyphen, or one that is not `x.y.z` | A prerelease never reaches Docker Hub, so every tag the page would name is one that does not exist |
| Fails if any `{{...}}` survives the substitution | A raw placeholder on a public landing page is worse than a red job |

**The braces in the recipe are doubled.** The page's placeholders look exactly like `just` interpolation, and
doubling is how `just` is told they are not — halve them and the substitution silently stops matching.

## Verifying a published image

`just image verify <version> [check]`, a door onto `tooling/image/verify.sh`, which runs the four checks as
`tooling/image/verify-<check>.sh`. Each is one question and the order matters — every one answers something
the next assumes.

**Docker Hub by default, GHCR when told.** The fourth argument is the repository; `ghcr.io/binacle-labs/binacle-net`
is where a prerelease stops, and every check runs there the same way. The `tags` check is the one that
differs underneath - Docker Hub's web API lists tags with digests in one call, GHCR is a plain OCI registry
(anonymous pull token, tag list, one HEAD per tag) - so `verify-tags.sh` is two functions, `tags_hub` and `tags_ghcr`, behind one name, and on
GHCR the `sha256-*` signature tags are skipped rather than listed as names for the image.

| Check | What it proves |
|---|---|
| `tags` | The tag map. Rows sharing a digest are one image under several names — how you see what `latest` resolves to. On Docker Hub the **date** is the trap: it moves for reasons that are not a retag, so it is printed and never compared; GHCR has no date and no size to print |
| `signature` | `cosign verify` against the tag. A signature is a referrer stored beside the image, not inside the index, so it does not survive `imagetools create` and the pipeline signs after the copy as well as before it. Needs `cosign`; fails with a pointer when it is missing |
| `attestations` | The SPDX SBOM package count and the SLSA provenance builder id. Both are manifests **inside** the index, so the index digest hashes them and the one signature already covers them — nothing extra to verify, this only reports what is attached |
| `metadata` | The three OCI labels, then a throwaway run: `BINACLE_VERSION`, the uid, `/app/data`'s owner, and the `System.*.dll` count in `/app`. That count is the **framework-dependent proof** — 4 on a framework-dependent build, ~170 on a self-contained one |

**The version argument is required and never defaults**; a default rots into a tag nobody meant to check.
**No `docker login` anywhere** — these are the commands a user runs, and a check that only passes with a
credential is not checking a public artifact. The aggregate does **not** use `set -e`: it runs all four, ORs
the exit codes and fails at the end, because the first failure otherwise hides the three answers explaining it.

**Two just traps are why it is scripts.** A Go template in a recipe body needed four braces open and two closed, because two opening braces
are just's own interpolation; and a backtick in a recipe-body comment is executed by just before the shell
sees the line. Neither exists in a `.sh` file, and shellcheck reads it.

**Only `3.0.0-beta.3` and later can pass.** The recipe matches the signature against the `binacle-labs`
certificate identity, so it accepts only images signed after the repository moved. `3.0.0-beta.2` **is**
signed, but under the old identity, and fails `signature` for that reason alone. `3.0.0-beta.1`, `2.1.1` and
everything earlier were never signed and fail both `signature` (`no signatures found`) and `attestations`
(no SBOM). Neither case is a broken check. It also binds every user-facing surface: an example naming a tag
must name one that passes **today**.

**`3.0.0` is the reference tag** — the one to re-run against and the one to name in an example. Green on all
four checks, 2026-09-01: `3.0.0`, `3.0` and `latest` on one digest, signed by the release workflow under the
new identity, a 166-package SBOM, and provenance naming the build run. **`latest` passes now**, which it could
not before v3.0.0 published. `2.1.1` is still the tag to watch it fail against — no signature, no SBOM, and
172 System dlls where a framework-dependent build carries 4.

The cosign invocation was proven against **cosign 3.1.3**, the version `DEVELOPMENT.md` pins. Both flags were
kept; dropping the identity would make the check ask only whether anyone signed the image.

The smoke stacks are separate files from `samples/` on purpose. They run the image under test and carry
test-only tweaks — a raised rate limit, disposable storage — that a sample a user copies must never have.

**`tooling/smoke/README.md` is the authority on that suite** — what each profile claims, the two rules that
decide whether a check belongs in it (`assert what the image contains and wires, never what the algorithm
computed`; `every check must be able to fail`), and the setup gotchas. It is written for a human, and it holds the
design rationale. Read it before changing an
assertion; do not re-derive any of it here.

Which folders `up` prepares: `serve services-up` needs `tooling/azurite`; `image up full` needs that same one
and nothing more, since its `/app/data` is the named volume; `image up bind` needs `BINACLE_DATA_DIR` (default
`tooling/data`); `image up volume` needs none. It opens the **directory** only, never `-R` — the files inside
belong to whoever wrote them (the app as `APP_UID`, azurite as root) and stay writable to that writer, so a
recursive `chmod` would fail on them while making nothing more writable. `sudo` is used only for a directory
docker created itself, which the daemon makes as root. The few lines that do this are **copied** into both
modules rather than shared: a module reaching into another one restores the coupling the split removed.

## Emulator state
- `tooling/azurite/` holds Azurite emulator state (`__azurite_db_*__.json`).
- `tooling/tooling.proj` is a `Microsoft.Build.NoTargets` content project (no compile) that includes the config
  files in the solution — see `$build-topology`.

## The folder itself

`tooling/` holds recipes, not configuration - the API's own runtime settings live in `Config_Files`. Output
goes to gitignored `artifacts/`, the .NET convention. `artifacts/` is not `lib/results/` or `vipaq/results/`: those are committed
measured evidence, records that outlive a build.

**Every module sets `set working-directory := '..'`, which resolves relative to the module file.** The folder
therefore has to stay one level below the repo root. Moving it deeper or shallower breaks every path in every
recipe at once, and does it silently — the recipes still parse.

**References point one way: out of `tooling/`, never into it.** This folder may name anything; almost nothing
may name it. The exceptions are (a) whatever operates on it — the `justfile` `mod` lines, `Binacle.Net.slnx`,
the `.gitignore` state-dir patterns, the `/s:` argument in `sonar-analysis.yml`; (b) this `.agents/` layer,
whose job is describing the repo; (c) the repo's own top-level docs, `README.md`, `DEVELOPMENT.md` and
`CLAUDE.md`, because something has to say the folder exists. **Never a comment**, and never a file a user
copies — a sample that names a maintainer's path is handing a reader something they cannot use. A comment that
needs to talk about this folder is a briefing, not a trap, and belongs here or in design instead.
