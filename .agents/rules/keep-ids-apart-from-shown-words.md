---
description: An id the code matches on is never the word a person reads. Give it a short fixed id and keep the shown word apart.
load: on-trigger
when: choosing a key, id or lookup value, or matching on text that is shown on a page
paths:
  - "**/*.cs"
  - "**/*.cshtml"
  - "**/*.ts"
  - "**/*.js"
  - "**/*.scss"
  - "**/*.html"
  - "**/*.rb"
---

# Keep ids apart from shown words

**An id the code matches on is never the word a person reads.** Give the thing a short fixed id - `kettle`,
`length`, `bin-1` - and use it for every lookup. The shown word is only shown.

When the two are one, a copy edit breaks the code. Change a field's message to *"Length (cm)"* and the field
stops turning red; rename an item type on the page and it loses its picture. Neither throws an error.

**The one exception:** a name the API owns. The demo's box names are the API preset's ids, so they stay one.

**Why:** message keys, as every translation library uses them. The maintainer, 2026-11-08, on a field's error
key: *"split"*; on an item type's name: *"id"*; on a row whose id was its size: *"number"*.
