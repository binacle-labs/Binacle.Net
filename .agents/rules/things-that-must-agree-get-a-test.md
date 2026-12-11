---
description: When the same fact has to live in two places that cannot read each other, a unit test checks they agree.
load: on-trigger
when: copying a value from one system, language or file into another that cannot read it
paths:
  - "**/*.cs"
  - "**/*.cshtml"
  - "**/*.ts"
  - "**/*.js"
  - "**/*.scss"
  - "**/*.html"
  - "**/*.rb"
---

# Things that must agree get a test

**When a fact has to live in two places that cannot read each other, a test checks they agree.** First try
to compute it from one place - [compute-derived-state](compute-derived-state.md). When that cannot work, the
copy stays, and a unit test fails the moment the two drift.

The worked cases: the demo draws its boxes before the API answers, so their sizes are copied from the API's
presets, and a test reads the presets file to check the copy. The number of item colours lives in the Sass
tokens and in TypeScript, and a test checks they match.

**Why:** two systems that must agree get a contract test. The maintainer, 2026-11-08, offered *fetch*, *keep*
or *test* for the box sizes: *"test"*; and for the colour count: *"test"*.
