# Regenerates the data that is committed to the repository.
#
#   just regen all                     every generator, in order
#   just regen or-lib-scenarios        OR-Library text -> shared/data/bischoff-suite
#   just regen vipaq-packed-data       those + custom-problems, packed -> vipaq/data/packed
#   just regen lib-data                every scenario x every algorithm, and known-answers copy -> lib/data
#   just regen vipaq-interop-vectors   the interop pair -> vipaq/test-vectors
#   just regen demo-samples            shared/data/demo-samples -> the demo's sample set
#   just regen check                   regenerate, then fail if any of it changed
#
# Every tool here rewrites committed files, as measure.just's do. No recipe takes an argument, so a run does
# its whole list and cannot leave the data half written.

# Recipes in a module run from the folder the module is in. Every path below is written from the repo root.
set working-directory := '..'

# The tools print why they failed, so just's own "Recipe failed" line adds nothing. The exit code still
# gets through.
set no-exit-message := true

ts_package := "vipaq/packages/vipaq"
apps_package := "shared/packages/apps"

# List the recipes
default:
    @just --list regen

# or-lib-scenarios writes what vipaq-packed-data and lib-data read, so the order is the recipe.

# Run every generator
all: or-lib-scenarios vipaq-packed-data lib-data vipaq-interop-vectors demo-samples

# OR-Library text -> the scenario JSON in shared/data/bischoff-suite
or-lib-scenarios:
    dotnet run --project shared/tools/Binacle.OrLibrary.Converter

# Pack those + custom-problems -> the placed results in vipaq/data/packed
vipaq-packed-data:
    dotnet run --project vipaq/tools/Binacle.ViPaq.PackedDataGenerator

# One version per algorithm (the lib's factory builds it), for those + custom-problems and demo-samples; copies known-answers -> lib/data
lib-data:
    dotnet run --project lib/tools/Binacle.Lib.DataGenerator

# The two halves write cs/ and ts/ of the same matrix from one input.json. Running one alone is the drift
# InteropIntegrityTests exists to catch, so they are one recipe.

# Both interop halves and the header bytes -> vipaq/test-vectors
vipaq-interop-vectors:
    dotnet run --project vipaq/tools/Binacle.ViPaq.VectorGenerators
    npx ts-node --project {{ ts_package }}/tsconfig.json {{ ts_package }}/tools/generate-vectors.ts

# shared/data/demo-samples -> the demo's sample set in shared/packages/apps
demo-samples:
    npx ts-node --project {{ apps_package }}/tsconfig.json {{ apps_package }}/tools/generate-samples.ts

# Every generator is deterministic and its output is committed, so a clean tree after a full run is the whole
# check. Nothing in CI calls this.

# Regenerate everything, then fail if the committed data changed
check: all
    #!/usr/bin/env bash
    set -euo pipefail

    # Only what the generators write. These folders also hold their own README, vipaq/test-vectors holds the
    # hand-written vectors no generator touches, and the demo's package is otherwise hand-written.
    generated=(
        ':(glob)shared/data/bischoff-suite/**/*.json'
        ':(glob)vipaq/data/packed/**/*.json'
        ':(glob)lib/data/bischoff-suite/**/*.json'
        ':(glob)lib/data/custom-problems/**/*.json'
        ':(glob)lib/data/demo-samples/**/*.json'
        ':(glob)lib/data/known-answers/**/*.json'
        ':(glob)vipaq/test-vectors/header/**/*.json'
        ':(glob)vipaq/test-vectors/interop/cs/**/*.json'
        ':(glob)vipaq/test-vectors/interop/ts/**/*.json'
        'shared/packages/apps/src/custom-sizes/sample-data.ts'
    )

    changed="$(git status --porcelain -- "${generated[@]}")"
    if [[ -n "$changed" ]]; then
        echo "Committed data does not match what the generators produce:" >&2
        echo "$changed" >&2
        exit 1
    fi

    echo "Committed data matches the generators."
