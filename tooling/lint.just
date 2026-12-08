# Linters. Settings live in each tool's own file at the repo root, so an editor picks up the same ones.
#
#   just lint ts         Prettier and ESLint over the TypeScript and JavaScript, report only
#   just lint ts-fix     apply what both can fix on their own
#   just lint scss       Prettier and Stylelint over the stylesheets, report only
#   just lint scss-fix   apply what both can fix on their own
#
# Nothing in CI calls these yet.

# Recipes in a module run from the folder the module is in. Every path below is written from the repo root.
set working-directory := '..'

# Both tools print every finding with its file and line, so just's own "Recipe failed" line adds nothing.
set no-exit-message := true

ts_files := "**/*.{ts,mts,cts,js,mjs,cjs}"
css_files := "**/*.{scss,css}"
# Stylelint does not read .gitignore, and the built CSS is gitignored.
scss_files := "**/*.scss"

# List the recipes
default:
    @just --list lint

# Prettier and ESLint over the TypeScript and JavaScript; changes nothing
ts:
    #!/usr/bin/env bash
    set -uo pipefail
    status=0
    npx prettier --check --log-level warn "{{ ts_files }}" || status=1
    npx eslint . || status=1
    exit $status

# Format with Prettier, then apply ESLint's own fixes
ts-fix:
    npx prettier --write --log-level warn "{{ ts_files }}"
    npx eslint --fix .

# Prettier and Stylelint over the stylesheets; changes nothing
scss:
    #!/usr/bin/env bash
    set -uo pipefail
    status=0
    npx prettier --check --log-level warn "{{ css_files }}" || status=1
    npx stylelint "{{ scss_files }}" || status=1
    exit $status

# Format with Prettier, then apply Stylelint's own fixes
scss-fix:
    npx prettier --write --log-level warn "{{ css_files }}"
    npx stylelint --fix "{{ scss_files }}"
