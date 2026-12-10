---
description: Make the favicons and logo PNGs from the design system's mark at build time, instead of keeping hand-made copies.
state: idea
waits-on: "nobody - it is an idea"
horizon: undecided
paths: ["shared/packages/design-system/mark/**", "assets/media/logo/**"]
---

# The favicons and logo PNGs made from the mark

`shared/packages/design-system/mark/mark.svg` is the one copy of the mark. The PNG sizes in
`assets/media/logo/` and the sites' favicons are separate files, so a change to the mark does not reach them.
Generating them from the mark at build time would.

The maintainer, 2026-11-07: *"add that as amaybe"*.
