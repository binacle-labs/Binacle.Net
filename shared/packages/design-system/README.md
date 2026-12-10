# design-system

`@binacle/design-system`. The look every Binacle site shares: colours, type, spacing, the page blocks and the
components, plus the fonts and the mark. Each block keeps its Sass and its behaviour in one folder, and its shared
markup in `_includes/`. A site builds its own CSS from the parts it needs. Nothing here is built on its own.

`www`, `docs`, `demo` and the UI module read it by `pkg:` and by import.

## 📂 What is in it

| Path | What it is |
|---|---|
| `abstracts/` | Sass that outputs no CSS: the tier boundaries, the `rem` helper for text sizes, how many item colours there are, and mixins for the deep ground, the strong line, and the panel and drawer |
| `base/` | the custom properties for both themes, and the bare elements |
| `layout/` | one folder per block that frames a page: the page width, header, footer, bands, hero, split, columns, the tool page, and the docs page with its sidebar and outline |
| `components/` | one folder per block that sits inside a page: buttons, code, tables, the drawing, the 3D view, forms, callouts and the rest |
| `utilities/` | the type styles - `label`, `muted`, `prose` and the rest - that go on any element, beside a block's class |
| `fonts/` | Familjen Grotesk and Martian Mono, one Latin subset file each, with their licences |
| `mark/` | the logo, and the small mark for icons. `just assets` copies `mark.svg` to each site as `media/logo/binacle-logo.svg` |
| `_includes/components/` | a component's shared markup, for the Jekyll sites |
| `index.scss` | forwards every part that writes CSS, for a surface that wants all of them |
| `index.ts` | re-exports every init function, and the 3D view's `createPackView` with its types |
| `binacle-design-system.gemspec` | makes the folder a Jekyll theme gem, so a site can read `_includes/` |
| `tests/` | the jest tests, in the same folders as the code |

A block's folder holds `_index.scss`, its look, and a `.ts` file when it has behaviour: `components/drawer/` holds
`_index.scss` and `drawer.ts`. The theme button's `theme-init.ts` is the script that sets the theme before the first
paint.

## 📂 Why it is not a top-level folder

**It is one package that several surfaces read** - the three sites and the UI module - so it sits in `shared/`,
with the other code more than one slice uses. A top-level folder is for an area with several parts of its own,
as `vipaq/` is.

**It is close.** It is an npm package and a Jekyll theme at once, and it carries the fonts and the mark. It gets a
top-level folder of its own if it grows past one package - the tokens, the icons and the components apart, or a
Razor library for the UI module - or if it is ever published on its own.

## 🧱 How a partial is written

**One folder per block, named after it.** `.drawer` is in `components/drawer/_index.scss`.

**A block's file styles only its own classes,** as BEM has it. `.callout` is in `callout/`; `.doc__callout`, which
places one on a docs page, is in `doc/`. A selector may look at another block, as `.field-row` does with
`:has(> .field)`, but what it styles is its own. The page width, `container`, and the type styles - `label`,
`prose`, `mono` - do not count: `.site-header .container` is in `site-header/`.

**Every class is written out in full, never glued with `&`,** so a search for its name finds it - the
*Sass Guidelines* rule on selector nesting. `&--primary` is not used; `.button--primary` is.

**What is nested, and what is flat.** A block's `is-` states, its `:hover` and `:focus`, its media queries and
the bare HTML elements inside it are nested in the block. Each modifier and each `__element` is its own rule
after the block, one class, as BEM has it: `.band--tint`, never `.band.band--tint`.

**A block inside another block.** If it changes what the block sets, or reaches its elements, it is a modifier
in the block's own file: `.close-button--bin`. If it only places the block, it is an element of the parent,
mixed on: `class="copy-button command__copy"`. Two blocks on one element never set the same property.

**Every fixed colour is a custom property in `base/_tokens.scss`.** A component's own colours carry its name, as
`--drawing-*`; every overlay reads `--scrim`. A shade worked out from a token, as
`oklch(from var(--body) calc(l - 0.08) c h)`, and black in a mask are not fixed colours and stay where they are.

**A state a script sets is an `is-` class**, always written beside its block: `.drawer.is-open`, never
`.is-open` alone.

**Media queries use range syntax and the named boundaries:** `(width >= tiers.$desktop)`, never a number.
`abstracts/_tiers.scss` holds them: `$tablet`, `$desktop`, `$wide`, `$wider`, `$docs-widest`.
One only a single site uses starts with that site's name.

**Media queries are mobile-first:** the plain rules are the phone's, and `>=` adds for wider. `<` is only for something that
exists only on small screens, as the drawer.

## 🔀 Where it leaves a convention

On purpose, each for a reason:

- **The groups are 7-1's; `utilities/` is ITCSS's.** 7-1 puts the type styles in `base/`, which loads early.
  They share elements with blocks and have to win, so they sit in a last layer, as ITCSS has it.
- **States are `is-` classes, as in SMACSS and BEMIT; nothing else takes a prefix.** BEM writes a state as a
  modifier. BEMIT would also mark the type styles as utilities, `u-label`; here they are `label`.

## 🚀 How you use it

The Sass, through the `pkg:` importer. The site's `sass` command needs `--pkg-importer=node`. A site names the
parts it uses in its own `main.scss`:

```scss
@use "pkg:@binacle/design-system/base/tokens" with ($font-path: "/fonts/");
@use "pkg:@binacle/design-system/base/elements";
@use "pkg:@binacle/design-system/layout/band";
@use "pkg:@binacle/design-system/components/button";
@use "pkg:@binacle/design-system/utilities/typography";
```

A part named twice is built once.

The behaviour, from the package root. The pre-paint script has its own path, so its bundle holds nothing else:

```ts
import {initCopyButton, initDrawer, initThemeButton} from "@binacle/design-system";
import {initTheme} from "@binacle/design-system/theme-init";
```

`currentTheme` comes from the root too, so a site that reads the theme does not depend on `theme-switcher` itself.

**The 3D view** is `createPackView`, from the root as well. It draws with three.js and knows nothing of Alpine; the
apps wrap it. The figure's markup belongs to the host. The view finds its parts by data attributes and fills them:
`data-pack-view-stage`, `data-pack-view-empty`, `data-bin-dim`, `data-bin-dim-number`, `data-placed` and
`data-pack-view-controls`. Its colours are custom properties read off the figure, from `components/pack-view/`.
**A host that does not load them fails when the view starts**, with an error that names the value.

The markup, once the site's `Gemfile` names the gem by path and its `_config.yml` sets
`theme: binacle-design-system`:

```liquid
{% include components/copy-button.html class="code-block__copy" %}
{% include components/copy-button.html copy="run-text" %}
```

From the repo root:

```
just test ts_binacle-design-system_unit
```

## ⚠️ What will bite you

**The fonts are not served from here.** A font URL resolves from the built CSS, so each site copies `fonts/` next
to its CSS and passes that path as `$font-path`.

**Load `base/tokens` first when you pass `with`.** Sass only takes settings on a module's first load. If
another partial loaded it earlier, the build stops with *already loaded, so it can't be configured*.

**Load `utilities/` last.** A type style shares its element with a block - `band__body prose` - and both set
`gap`. Written on purpose, the type style has to win, so it comes after every block.

**Inside a file, order matters.** A later rule beats an earlier one of the same weight. `drawing/` and `form/`
depend on it; moving a rule there can change the look.

**`drawing/` still writes its modifiers with the block,** `.drawing.drawing--painted`, and so does
`.band__body.band__body--code-left`. Their rules win by that extra class; taking it off changes which rule wins.
`.split .split__title` has one for the same reason: it has to beat `display-1`, which loads later.

**Between the other files order does not matter, today.** No two blocks set the same property at the same
weight on the same element, so their `@use` lines can come in any order. A rule placed in the wrong file is how
that breaks.

**A host must build its scripts as ES modules.** Webpack drops the parts a site does not call only from ES
modules. Built as CommonJS, every site would carry the 3D view and all of three.js.

**`pack-view.ts` is not covered and is not meant to be.** It needs a WebGL context, so a test there could only
assert that a call happened. What needs no WebGL is split out of it and tested - the colours, the camera fit, the
prints, the position.

**The gem ships `_includes/` only.** Jekyll loads plugins only from gems a theme names as dependencies, so Ruby
code does not belong here.

**A site's own include of the same name wins** over the theme's.
