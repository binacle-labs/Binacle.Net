---
id: shared/design-system
description: Why the design system is built and looks the way it is - each surface builds its own CSS, the Sass conventions, the tiers, colour, type, lines and space, how a script finds an element. What a later change would otherwise undo. Also why the 3D view is here and a site loads only what it calls, the one copy of the mark, one folder per block, and why the shared markup is a Jekyll theme gem.
verified: 2026-12-10
check: DS1 against the build:css script in each site's package.json and the UI module's, which runs sass with --pkg-importer=node on that surface's own main.scss. DS2 to DS5 against shared/packages/design-system - its README, the folders, no @import and no "as *" in any .scss of the repo outside vendored lib/, every @media in range syntax naming a tiers. variable, and every one with a bare < on something only small screens have. DS6 against abstracts/_tiers.scss, where a boundary only docs reaches starts $docs- and every other is used by more than the docs site. DS7 against base/_tokens.scss, one @font-face per family, and fonts/, one woff2 each. DS8 against .field__input[aria-invalid] in components/field, a border colour and no background. DS9 against components/callout, a left edge and a label in --info, --warn or --error. DS10 against the two theme blocks in base/_tokens.scss, each setting its own --accent. DS11 against every var(--accent) in the package, each a background or a border. DS12 against a search for border-radius and box-shadow, and for --radius and --shadow, which must not exist. DS13 against a search of sites/, shared/ and the UI module for fonts.googleapis and fonts.gstatic, which must find nothing. DS14 against the --size- tokens, each given through units.rem() in abstracts/_units.scss, and a search for a font-size in px outside components/drawing, which must find none. DS15 against a search of every stylesheet for min-width and max-width, which must find none, and a search for mobile-only, tablet-only and desktop-only. DS16 against --step and --band-pad in base/_tokens.scss and their use in layout/. DS17 against every querySelector, closest and getElementsByClassName in the TypeScript of shared/packages, sites/*/_js and the UI module, none taking a class but an is- state. DS18 against components/tabs/tabs.ts and its test - aria-controls, aria-labelledby, the roving tabindex, the arrow, Home and End keys - and against every role="tablist" in sites/ carrying an aria-label, and every role="tab" in sites/ and the UI module carrying no id or aria-controls of its own. DS19 against the module and moduleResolution in the root tsconfig.base.json, esnext and bundler, which every tsconfig.json extends, and against components/pack-view holding the drawing code while the Alpine wrapper is in shared/packages/apps. DS20 against shared/packages/design-system/mark/mark.svg being the only copy and gulpfile.js copying it. DS21 against each component folder holding its Sass beside its .ts, and layout/ and components/ holding the scripts. DS22 against shared/packages/design-system/binacle-design-system.gemspec shipping _includes only, and against theme: in the _config.yml of www and demo. DS24 against a search of every .scss outside base/_tokens.scss for a hex, rgb() or oklch(), which must find only shades taken from a var() and the black in a mask.
paths:
  - "shared/packages/design-system/**"
---

# Design system - decisions ledger

Why `shared/packages/design-system` is the way it is. Its `README.md` says what is in it, how a partial is
written and where it leaves a convention; this says why, so a later change does not undo a choice made on purpose.
The values themselves are in `base/_tokens.scss` and `abstracts/`.

## Decided

### DS1 - each surface builds its own CSS from the partials

**Decided (the maintainer, 2026-10-31):** asked whether to build the CSS once and copy it to every surface, or
have each surface build from the shared partials: "lets ttry B".

Each surface's `build:css` runs `sass` on its own `main.scss`, which names the parts it uses, through the `pkg:`
importer: `@use 'pkg:@binacle/design-system/components/drawer'` finds the part through `node_modules`, as Node finds a
package. The importer is the Sass team's and needs Dart Sass 1.71 or later, and the script passes
`--pkg-importer=node`. It replaced `--load-path` to a folder at the repo root. His reasons, given
2026-10-27: "css size optimize / sites required unique styles to them / sites conflict at a style and need other
ways to resolve it". A surface carries only the CSS it uses, and a rule only one site needs stays in that site.

**The build is the `sass` command, not Jekyll's Sass,** so the three sites and the UI module build the same way.
Leaning yes (the maintainer, 2026-10-31): "problably custom so not to rely on jekyll".

### DS2 - the folders are by kind, after the 7-1 pattern

**Decided (the maintainer, 2026-10-31):** asked one folder or folders by kind: "4 lets go with converion". The
fifth folder, `utilities/`, and the split of page frames (`layout/`) from what sits inside a page
(`components/`) are his answers of 2026-11-01.

The 7-1 pattern is the best-known Sass layout: anyone who knows it finds a rule by its kind. The README, *Where
it leaves a convention*, says where this differs and why.

### DS3 - nested and flat, each where it makes sense

**Decided (the maintainer, 2026-10-31):** asked whether to nest BEM names with `&` or write them flat: "no i was
thinking nested and flat where it makes sense".

Where the line falls is the agent's (2026-10-31), written in the README, *What is nested, and what is flat*.
The reason for it: every class is written out in full, so a search for a class name lands on its rule.

### DS4 - the Sass module system, with the file name in front

**Decided (the maintainer, 2026-10-31):** asked `tiers.$tablet`, `@use ... as *` with `$tier-tablet`, or
`tiers.$tier-tablet`: "prefix".

So every partial loads another with `@use`, never `@import` and never `as *`, and a name does not repeat its
file's name. `@import` put every file's names in one shared pile, where two files could overwrite each other's
`$width` without a warning. With the prefix, `tiers.$tablet` says where it comes from.

### DS5 - media queries in range syntax, and states as `is-` classes

**Decided (the maintainer, 2026-10-31):** asked range syntax or `min-width:` and `max-width:`: "range". Asked
`--` modifiers or `is-` classes for a state: "yeah i went back and forth lets do is-".

Range syntax is Media Queries Level 4: `(width >= tiers.$desktop)` and `(width < tiers.$desktop)` name one
boundary from both sides, where `min-width` and `max-width` need two numbers a pixel apart.

**Mobile-first. Decided (the maintainer, 2026-12-02):** "mobile first". The plain rules are the phone's and `>=`
adds for wider. A `<` rule stays only where the thing exists only on small screens: the drawer and its burger, the
docs header that stays at the top, the section button, a stacked table. Written the other way round, each would
need a wider rule only to undo it.

An `is-` class tells a reader a script turns it on and off. **Where an ARIA attribute already carries the state**
- `aria-current`, `aria-expanded`, `aria-pressed`, `aria-invalid` - the CSS reads the attribute and no class is
added: the agent's (2026-10-31), and the package follows it.

### DS6 - a width a second site uses is a tier

**Decided (the maintainer, 2026-11-01):** asked whether the widths above desktop are tiers or the docs site's
own: "lets go with 1 and we see if it is only for docs then prepend a docs only ... if it turns we need them
for other sites they get bumped into normal tiers".

So a width only `docs` uses takes a `docs` name, and one a second site uses is a plain tier. Both sit in
`abstracts/_tiers.scss`. 1200 is the docs site's own - its sidebar, outline, section box and the parts of the header
only it shows. **Decided (the maintainer, 2026-11-25):** asked `docs-widest`, `docs-outline` or keep `$widest`:
"docs-widest".

### DS7 - one font file per face

**Decided (the maintainer, 2026-10-24):** "keep one file per font".

Each family is one variable `woff2`, Latin only, holding every weight the tokens use. A page fetches two font
files and no more. A new weight or script grows the file every visitor downloads, so check its size first.

### DS8 - an error is a red border and a word, never a fill

**Decided (the maintainer, 2026-10-24):** shown a red border and a 2px red left marker on a failing field: "i
like the boarder not the 2px left".

The field takes the red border and the message says what is wrong. The red is chroma-matched to the accent, so
the two differ in hue and not in loudness.

### DS9 - a callout is a coloured edge and label, the body in ink

**Decided (the maintainer, 2026-10-25):** "info = blue or bvlueish / warning yellow/orange / critical = red".
Of the palettes tried: "muted its nto strong or foolproof but lets go with that... a future might decide to
change".

A 2px left edge and the label in `--info`, `--warn` or `--error`, no fill, no border round it - drawn as
GitHub draws its alerts. The colour is never the only sign: the label says the level in words.

### DS17 - a script finds an element by a `data-` attribute, never by a class

**Decided (the maintainer, 2026-10-31):** asked `data-` attributes or a `js-` class prefix: "iver workw ith data
all my life sto data it is".

The class that styles and the hook a script looks for are never the same, so renaming a class to fix a look
cannot break a script without an error. A hook is named for its component, like its class: `data-code-block`,
`data-pack-view-stage`. The one class a script reads is an `is-` state it sets itself (DS5).

### DS18 - tabs follow the ARIA tabs pattern, and the script makes the ids

**Decided (the maintainer, 2026-11-22):** asked whether the ids that link a tab to its panel come from the
script or the markup: "script for now but... if it turns out later that markup is better for accessibility we
switch".

The pattern is the W3C ARIA Authoring Practices *Tabs*: each tab names its panel in `aria-controls` and the
panel names its tab in `aria-labelledby`; only the selected tab is a Tab stop; the arrows move and wrap, Home
and End go to the ends; the row names what it chooses between in `aria-label`, since nothing on the page
labels it; a tab is shown as soon as it takes focus, since a panel shows at once. The script makes
the ids, as Radix UI, Headless UI and Bootstrap do, so a page writes none by hand. The tabs need the script to
switch at all, so ids from markup would add nothing without it. An id the markup does give is kept, so the
switch he left open needs no script change.

### DS19 - the 3D view is part of the design system, and a site loads only what it calls

**Decided (the maintainer, 2026-11-08):** "ok 4d view is part of the design system... and yes the idea is sites only
load what they need from the design system... id expect www and docs not to load threejs".

The drawing code is in `components/pack-view/`, beside its Sass: the view, the colours, the palette, the camera fit,
the prints, the positions and the coordinate and dimension types. It imports only three. The Alpine wrapper stays in
`@binacle/apps`, which is level 4. **The agent read his answer as ES modules** (2026-11-08): only they let webpack
drop what a site does not call, so every package compiles as `module: esnext` with
`moduleResolution: bundler`, set once in the root `tsconfig.base.json`. Built as CommonJS, every site would carry the view and all of three.js.
three's deep imports end in `.js`: under that resolution its types resolve only with the extension, and the jest stubs
match both spellings.

### DS23 - a block's file styles only its own classes

**Decided (the maintainer, 2026-12-02):** asked whether a parent may style a block inside it: "strict  (i know we have
some exceptions)". The docs tables' `table--reference` is his "reference", 2026-12-10.

This is BEM's rule. A parent places a block with a class of its own mixed on, as `doc__callout`. A band hands its ground
down as `--band-ground`, so a drawing on it names no band. The strong line drops itself under a heading, inside the
mixin, so no list of blocks has to be kept. The README, *How a partial is written*, has the rule and what does not count.

### DS24 - every fixed colour is a token

**Decided (the maintainer, 2026-12-02):** "tokens". On the www drawings' colours, 2026-12-09: "drawng", for
component tokens named `--drawing-*`.

A colour written in a block's file cannot follow the theme, and nobody finds it from one place. So each is a custom
property in `base/_tokens.scss`, and one a single component uses carries that component's name. Overlays read
`--scrim` at their own strength. The README, *How a partial is written*, has the rule and what does not count.

## Pending

The agent's (2026-10-31 to 2026-11-05). None of these quotes him.

### DS10 - both themes stand on their own

Each theme's values are chosen and measured for that theme; dark is not light inverted or computed from it.
A colour that works on one paper fails on the other: the accent is 2.18:1 on light paper and 8.03:1 on dark.
**So the accent is a pair**, one orange per theme. A token layer with one orange for both themes is wrong.

### DS11 - the accent is a fill, never text

On light paper the accent is 2.18:1, below WCAG's 4.5:1 for text and its 3:1 for large text. Ink on the
accent is 6.49:1. So the accent is a fill - the primary button, one per page - or the edge of a current
entry that already shows itself in ink, weight and ground.

### DS12 - one line weight, no radius, no shadow

Lines are 1px. Ink marks a boundary that means something - a page edge, a section top, a table head; `--rule`
separates entries inside a list. A 2px mark is the exception: a marker on a picked or current entry, a
callout's edge, the outline of a drawing's object.

Corners are square and nothing casts a CSS shadow, in both themes. An inset `box-shadow` used as a marker
line is a line, not a shadow. **There is no `--radius` and no `--shadow` token:** their absence is the rule,
and a token would invite one.

### DS13 - no font from a third party

Both families are subset files served by the surface itself. A request to a font host sends every visitor's
address to it, and a site that runs anywhere should not depend on another site answering.

### DS14 - type ships as roles, not sizes

A surface names a role - `--size-display-1`, `--size-label`, `--size-code` - never a size, so a size changes
in one place. A size one component uses alone stays in its own file.

**Text sizes are `rem`**, written in pixels through `units.rem()`, so text follows the reader's font size; space
and widths stay `px`. **Decided (the maintainer, 2026-12-02):** "rem"; on the sizes one component uses,
2026-12-09: "inline for now and we evaluate scale later after everything". Text inside a drawing stays `px`: it is
in the picture's own units and grows with the picture (agent's suggestion).

Display is Familjen Grotesk in sentence case. Labels, numbers and code are Martian Mono; a
number that lines up with others is tabular.

### DS15 - a tier is a change of shape, and its name is never a class

A boundary is where a page changes shape: below `$tablet` a table becomes label and value, below `$desktop`
columns stack. A change of density - gutters, tap targets - happens inside a tier and is not a boundary.

The tier names live in the Sass and nowhere in the markup: no `.mobile-only`, no `s12` / `m6` column classes
under any name. The markup stays plain and the stylesheet responds.

A docs table stays a table on a phone: it is reference, read across a row. `components/table/` says so. Code
in it breaks only at its name parts - the `<wbr>` that `code-wrap.ts` adds after `.`, `_` and `=` - never inside
a word, so a column is never squeezed to one letter. A table that still cannot fit scrolls in its own
`doc__table-scroll` box; the page never scrolls sideways.

### DS16 - space is one step

The space between bands, sections and blocks is a multiple of `--step`, so they line up from page to page.
A small gap inside a component is its own. The page width, the gutter and the two reading measures - prose
and marketing - are one token each.

### DS20 - the mark has one copy, here

**Leaning yes (the maintainer, 2026-11-07):** on the agent's split, "for now we go as you suggest". `mark/mark.svg`
is the logo, and `gulpfile.js` copies it to each target as `media/logo/binacle-logo.svg`, the address the sites ask
for. The favicons and the logo's PNG sizes stay in `assets/`, because each site serves them at fixed addresses from
its root. A second copy of the SVG would drift from the first.

### DS21 - one folder per block holds its Sass, its script and its markup

A component's look, behaviour and shared markup used to be three copies kept in step by hand, with the script
building markup out of the Sass class names. A block's folder now holds `_index.scss` and its `.ts`, and its markup
is in `_includes/components/`. A script sits with the block it works on: `nav-fade.ts` in `layout/site-header/`,
`sticky-sidebar.ts` in `layout/sidebar/`, and `code-wrap.ts` in `components/code-block/` though it also wraps the
`command` words. The groups stay DS2's.

### DS22 - the shared markup is a Jekyll theme gem, and the UI module writes it again

A Jekyll site shares `_includes` through a theme gem, which is Jekyll's own way. A site names it as `theme:` in
`_config.yml` and loads it from a path in its `Gemfile`. A file of the same name in the site wins, so a site can
override one include. A site has one theme, so all shared markup is in this gem. The gem ships `_includes/` only:
Jekyll loads plugins only from gems a theme names as dependencies, so Ruby code cannot live here. The UI module
cannot read Liquid, so its copy of the markup is Razor partials. `docs` has no include to share, because
`binacle-docs` writes its markup.
