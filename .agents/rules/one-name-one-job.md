---
description: Each name, value or number in the code means one thing. When one starts doing two jobs, split it.
load: on-trigger
when: naming something in code, or giving an existing name, value or class a new use
paths:
  - "**/*.cs"
  - "**/*.cshtml"
  - "**/*.ts"
  - "**/*.js"
  - "**/*.scss"
  - "**/*.html"
  - "**/*.rb"
---

# One name, one job

**Each name, value or number means one thing.** A name for two things, or a value doing two jobs, ties them
together: change one and the other breaks with no error.

- **One name for two things** - `kind` once meant both the item types and their colours.
- **One value doing two jobs** - `kind: 1` was the item type, its colour, its picture and what lit up.
- **A thing known by how it looks** - found by its colour, its place in a list or its class, where it could
  have a name.

The two rules that follow from it: [keep-ids-apart-from-shown-words](keep-ids-apart-from-shown-words.md) and
[compute-derived-state](compute-derived-state.md).

**Why:** separation of concerns, in its smallest form. The maintainer asked for every place like `kind` to be
found, 2026-11-08: *"are there mothre things done this way in the system meaning dis ew convolute?"* - and took
the fix each time.
