---
description: On the sites, the words a reader reads go in markdown or a data file, never in HTML. And no raw HTML inside markdown.
load: on-trigger
when: writing or editing words on a site page, or adding a page, a band or an include to a site
paths:
  - "sites/**/*.html"
  - "sites/**/*.md"
  - "sites/**/_data/**"
---

# Words in markdown, not in HTML

**A page's words are markdown.** Headings, paragraphs, lists, links, tables: all of it. If markdown cannot draw
it, the words go in a data file under `_data/` and an include reads them.

**HTML holds markup only.** An include draws a picture or a component. Its words are passed in, or read from a
data file - the way the design system's `command.html` reads the command from each site's `_data/exchange.yml`.

**No raw HTML inside markdown.** No `{::nomarkdown}` block, no tags typed in. A look goes on the `{: }` line
under a heading or block, and the site gem draws it. If the gem cannot draw it yet, teach the gem.

**The same words twice is one too many.** A sentence or a number shown on two pages comes from one place: a
data file, or a shared markdown include.

**The exception: the demo's three tool pages and the web UI.** They are HTML because their markup is the app.
Their words stay where they are, but nothing new is added to them in HTML. A new band under a tool page takes
its words from a data file.

**Why:** the maintainer, 2026-11-25: *"i dont want test inside html too"*, and 2026-11-26: *"ideally it should
be markdown.. if we cant we can put a data file or somthing"*. Words inside markup are hard to find, and an edit
to one breaks the other.
