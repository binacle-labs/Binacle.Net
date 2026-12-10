---
description: Linting is one decision for the whole repository, not a per-language one. TypeScript and Sass have their settings in the repository and a recipe. Ruby has the settings and no recipe. C# has no answer yet, and no linter runs in CI.
state: blocked
waits-on: "the maintainer - a recipe for Ruby, an answer for C#, and whether any of them gates a pull request"
horizon: undecided
paths:
  - "packages/**"
  - "shared/packages/**"
  - "api/packages/**"
  - "sites/**"
  - "api/src/Binacle.Net.UIModule/**"
  - "vipaq/packages/**"
  - "ruby/**"
  - ".editorconfig"
---

# Linting is a whole-repository decision

**Every language gets the same treatment.** The maintainer, 2026-08-27, on adding a linter to one of them: *"then no
we don't do. There is no linter for C#, there is for Ruby, but no - not yet, all need same treatment."* Before the
session logs, so the quote cannot be checked. TypeScript and Sass have since been set up; Ruby and C# are what is left.

## Where each language stands

**TypeScript: the settings stay in the repository.** Prettier and typescript-eslint `recommended`, their config
at the root, the packages as dev dependencies, `just lint ts` to report. **Decided (the maintainer,
2026-12-09):** "keep". Lines up to 120 characters, as the comments are written. **Decided (the maintainer,
2026-12-09):** "120". Prettier takes its tabs from `.editorconfig`, so an editor and the tool agree. A name may go
unused on purpose if it starts with `_` or sits beside `...rest`, typescript-eslint's documented setting. **Decided
(the maintainer, 2026-12-09):** "underscore".

**Sass: set up the same way, as the agent suggested; he has not answered for Sass itself.** Stylelint with
`stylelint-config-standard-scss`. **Decided (the maintainer, 2026-12-02):** "standard". Prettier formats the
`.scss` and `.css` with two spaces from `.editorconfig`. **Decided (the maintainer, 2026-12-02):** "prettier".
`sites/admin/css/admin.css` is left out of Stylelint by name; Prettier still formats it. **Decided (the
maintainer, 2026-12-02):** "skip". The class pattern accepts BEM and `scss/selector-no-union-class-name` refuses
`&__x`. **Decided (the maintainer, 2026-12-02):** "full". The five hand-written vendor prefixes are allowed by name,
since nothing in the build adds them. **Suggested (agent, 2026-12-09)**, from his "backwards support in general" of
2026-12-02. `just lint scss` reports.

**Ruby: settings nothing calls.** `ruby/.rubocop.yml` covers every gem, `sites/ruby/` too, and RuboCop and
`rubocop-rspec` are in both Gemfiles. There is no `just` recipe. Checked 2026-12-10: both folders are clean.

**C#: no in-build linter, but not nothing.** There are no analyzer packages, no `EnforceCodeStyleInBuild`,
no `AnalysisMode` and no `TreatWarningsAsErrors`. The single root `.editorconfig` carries formatting rules
and exactly one `dotnet_diagnostic` line, and it is a suppression (`IDE0130`, scoped to the ViPaq unit
tests). **What C# does have is SonarCloud**, run by `.github/workflows/sonar-analysis.yml` on merge, with
its rule set tuned in `Directory.Build.props` via `SonarQubeTestProject`. CodeQL runs beside it, security
only. **So the C# gap is a local, in-build style linter - not quality analysis, which already runs.**

## What is left to settle

- **A recipe for Ruby**, so `just lint` covers it. Ruby's version is not pinned in `ruby/` or `sites/ruby/`.
- **C#: a style linter in the build, or a written no.** SonarCloud already does the quality half.
- **Whether any of them gates a pull request.** Nothing in CI calls a linter today. A gate on code that is not clean
  blocks every pull request from the day it lands, so run each one first.
- **An HTML check** over the built sites (agent's suggestion). Nothing checks the markup today.
- **Update alerts for npm and the gems** (agent's suggestion). `.github/dependabot.yml` covers GitHub Actions
  only, and leaves npm out on purpose: it is reviewed by hand. The gems are in neither.

## Done when

- [ ] Every language here has an answer, and it is the same answer.
      **By eye.** TypeScript, Sass, Ruby and C# each either run a linter or are written down as deliberately not
      linted.
- [ ] A `just` recipe runs each linter, and `just lint` lists them.
      `just lint` shows them, and each exits non-zero on a seeded violation. `just lint ts` and `just lint scss`
      exist.
- [ ] Whether they gate a pull request is answered in the workflow, not only here.
      `grep -rn 'just lint' .github/workflows/` - either a step names it, or nothing does on purpose.
