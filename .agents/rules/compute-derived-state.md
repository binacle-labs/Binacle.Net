---
description: A value that follows from another is computed where it is used, never written down beside it.
load: on-trigger
when: storing a value, adding a class or flag, or copying a number that already exists elsewhere in the code
paths:
  - "**/*.cs"
  - "**/*.cshtml"
  - "**/*.ts"
  - "**/*.js"
  - "**/*.scss"
  - "**/*.html"
  - "**/*.rb"
---

# Compute derived state, do not store it

**If a value follows from another, compute it.** Do not write it down as well. A stored copy has to be kept in
step by hand, and the day it is not, nothing says so.

The worked case: whether a band has a line above it follows from the band before it. Writing it by hand as a
class on each band meant reordering two bands drew the wrong lines. The band's Sass works it out from its
neighbour instead.

**When it cannot be computed** - TypeScript cannot read Sass, a page cannot wait for the server - keep the copy
and test it: [things-that-must-agree-get-a-test](things-that-must-agree-get-a-test.md).

**Why:** a single source of truth. The maintainer, 2026-11-08, on the band lines: *"compute then"*.
