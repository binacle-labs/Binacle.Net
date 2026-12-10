---
id: sites/decisions
description: Decisions behind the demo and documentation sites — the link-preview pair, title order, what the demo host calls itself, why the demo has no collections, the two footer calls, why the docs site keeps one folder per major with the current line at the root, where the docs icons go, why Swagger UI keeps its own look, why an old line is restyled but never reworded, and why a docs heading id holds no hidden emoji character, why no demo page moves, and why a new row starts empty. What a review would otherwise re-litigate.
verified: 2026-12-10
check: S1 against the og_image in both sites' _config.yml and the twitter_card default in jekyll-page-meta, which must still agree; S2 against the page_meta title_separator in both _config.yml files; S3 against title in sites/demo/_config.yml and wordmark in sites/demo/_data/header.yml, which must agree; S4 against sites/demo/_config.yml, which must declare no collections: key at all, and against sites/docs/_config.yml, whose one collection is versions; S6 against sites/demo/_data/footer.yml and _includes/footer.html, which must fetch nothing from another host; S7 against sites/demo/_data/header.yml and footer.yml, which must both link the website and Docs; S8 against smart_quotes in sites/docs/_config.yml, which must still be set under kramdown; S9 against sites/docs/, every version folder, includes and _data included, which must hold no en dash and no em dash outside lib/swagger-ui; S11 against sites/docs/collections/_versions/, which must hold one folder per major and no permalink line, against sites/docs/collections/, which must hold _versions alone, and against sites/docs/_data/versions.yml, where every entry carries id, url_segment, label and version_tag; S13 against doc_body in sites/ruby/binacle-docs, which drops an opening emoji, and the nav.icon on the title in sites/docs/_layouts/page.html and on level 0 of _includes/menu.html; S14 against the swagger-dialog panel in _layouts/page.html, initSwaggerTheme in _js/main.ts and no !important in _sass/_swagger.scss; S15 against git diff main -- sites/docs/collections/_versions/v2.x and v1.x, which must change no word, and .doc__heading--2:has(> a) in the design system's layout/doc; S16 against input under kramdown in sites/docs/_config.yml, which must be DocsGfm; S17 against the permalink: lines in sites/demo/pages/, which must still be /, /packing/, /items/, /vipaq/, /404.html and /robots.txt; S18 against addBin and addItem in shared/packages/apps/src/custom-sizes/custom-sizes.ts, which must push a row with null sizes
paths:
  - "sites/demo/**"
  - "sites/docs/**"
---

# Sites — decisions ledger

Why the two published sites are the way they are. `$sites/demo` and `$sites/docs` say what they *are*; this
says why, so a later pass does not undo a deliberate choice.

**`sites/www` is not covered here.** Its record is `$sites/www-design`.

## Decided

### S6 - the demo footer carries no badge and no release line

**Decided (the maintainer, 2026-12-03):** "no", to a line naming the latest release in the footer.

`sites/demo/_data/footer.yml` holds the licences and four links, and nothing fetched from another host.

**A third-party badge is a request on every page**, for a line nobody came to the demo to read.

**A version written at build time is no better.** Nothing in the site knows the published version - there is no
version field in `_config.yml` - so it would be a string someone has to keep up by hand.

### S10 — the sites publish no CSS source map

**Decided (the maintainer, 2026-09-03):** "no source maps fix this"

**`sourcemap: never` in the `sass:` block of `sites/docs/_config.yml` and `sites/demo/_config.yml`**, set
2026-09-04.

**A Jekyll sass source map embeds `sourcesContent` - the full text of every `_sass` partial, comments and
all - and serves it at a public URL.** `docs.binacle.net/css/main.css.map` and the demo's equivalent both
answered 200 with it. Anything written in a stylesheet comment was public the moment the site deployed, which
is not how anyone treats a stylesheet comment.

**`sites/www` never had one** and needs no setting: it has no `sass:` block at all and compiles its CSS
through `package.json`'s `build:css`. Its webpack `devtool` is `false` in production on all three sites, so
webpack was never the source.

**What it costs: nothing a visitor sees.** The built CSS is byte-identical apart from the trailing
`sourceMappingURL` comment, and debugging a published stylesheet was not something anyone was doing. A local
build can turn it back on for one run.

**The vendored `lib/swagger-ui/*` files still carry `sourceMappingURL` comments and always did.** Those maps
are not shipped - `swagger-ui.css.map` answers 404 - so the references dangle, harmlessly, in third-party
code this repository does not build.

**What would reopen it:** wanting to debug a live stylesheet against its source. The answer then is a
development build, not shipping the map.

### S11 - one folder per major, the current line at the site root, no common layer

**Decided (the maintainer, 2026-09-11):** "1 ok ... 3 ok 4 ok but an agen will have to change and merge the changelog or mark whats 2.1.x only" (answering: no common layer, the six common pages move into `v3.x`, a selector on every page, `v2.0.x` and `v2.1.x` become one `v2.x`)

**Set by the maintainer on 2026-09-11 and 2026-09-12; landed 2026-09-12** across the version gem,
now `binacle-docs` in `sites/ruby/`, and `sites/docs`. Three rules replaced the old scheme: one folder per major (`v1.x`, `v2.x`, `v3.x`); the
folder named by `current` renders with no prefix and every other under `/version/<url_segment>/`; no page
renders once for every version.

**What it replaced, and why that was wrong.** Until 2026-09-12 every minor opened a new folder
(`v3.0.x`, then `v3.1.x`), rendered at `/version/<folder>/`, and six pages sat outside the versions as
"common" because the root had to hold something. The per-minor argument was that the API set changes at
minors (v1.2.0 added V3) so a folder must answer "what does my image do". It does - but semver says a minor
only adds, so a reader on 3.0 who sees a 3.1 page sees something their image does not have yet, never
something it lost, and an "added in 3.1.0" note says which. The cost of per-minor was paid at every release:
a minor copied 52 files, rewrote 18 permalinks, added a config block, and **moved every indexed URL** -
`current` moved, every URL search had ranked went `noindex`, and a set it had never seen went live. Landing
this before 3.1.0 made it the first minor that moved none.

**The common pages were not common - read on 2026-09-11.** `core-concepts` listed three algorithms and V4
has four (`Best`). `generate-a-client` named `v4.json`, `packCustomBin`, `Algorithm.Best` and "V4 is
experimental". `configuration-basics` named `/app/Config_Files`, `.Production.json` and the
`_CONNECTION_STRING` fallback. Only `integration-guide` was advice that survives any version. ViPaq had shown
it first: its common page had been stripped, category by category - codec, base64, integer widths, header,
body layout, then "experimental", when v3.0.0 made ViPaq stable and the shared page kept saying experimental
to a v3 reader - until it said nothing. A page that is true for every version lives in the current folder and
is copied forward with it; the six moved in with their content merged from the `v3.0.0` tag and the working
tree, and `generate-a-client`, written after the tag, into `v3.x` alone.

**A closed line is named by what it shipped last, not by its folder - 2026-09-12.** The maintainer's first
call was to leave the old URLs (`/version/v1.3.x/`) untouched ("yes", 2026-09-11, to keeping `v1.3.x` where it
is); the second, the one that stands, is that a closed line renders at the highest version it produced,
`/version/1.3.0/`, and the selector says `v1.3.0`: "the old versions must have the highest version url they
produced  and so will the dropdown" (the maintainer, 2026-09-11).
So every `versions.yml` entry carries four keys, nothing derived and the build stopping on a missing one:
`id` (the folder, never in a URL), `url_segment` (`1.3.0`), `label` (`v1.3.0`), `version_tag` (what docker
pulls - `1.3.0` for a closed line, a moving tag for the current one). The old URLs redirect through a
`_redirects` file Cloudflare reads, **302 until each has been checked on the deployed site, then 301** - a
browser caches a 301 and a wrong one cannot be taken back.

**Descriptions name no version - 2026-09-12.** Sixty-four of them said "Binacle.Net v2.x" or "for v1.3.x".
Front matter cannot read the label (`jekyll-page-meta` strips Liquid from it), a folder name is not what a
reader should see, and a written version would need editing at every release; the title suffix and the URL
carry the version, so the description does not. Prose writes `{{ page.version_label }}`.

**The gem is the only place a URL is decided.** Sixty-one hand-written `permalink:` lines went; a
`permalink` a page writes is overwritten. Static files needed a `StaticFile` subclass with a settable url,
because Jekyll's own reads the collection template and ignores data - and, measured on the way,
`site.documents` does include a collection's static files, which the plan had said it did not. The seven
swagger pages moved from `swagger/v4.html` to `swagger/v4/` for one URL shape; each old `.html` URL has an
exact redirect line. `{% vlink v2.x /path %}` links another line by file, so a cross-line link fails the build
rather than 404.

**What would reopen it:** a major that removes pages from the root - the gem prints the removed-page list at
build for exactly that day - or a minor that turns out to change what an existing page says rather than add
to it, which semver says does not happen.

### S12 - the last common page went, and with it the second layout; one sidebar order in every folder

**Decided (the maintainer, 2026-09-12):** "rule release notes always after quick start ... version must go it has no place now ... configuration basics was because that was the same across versions... maybe we can collapse it into jsut configuration", then "now for the rest ececute in one pass" (answering the proposed structure, Integration Guide deleted and salvaged)

**Set by the maintainer on 2026-09-12; landed the same day** in `sites/docs`. Three things, all one decision:
every page is a `versions` document; the top level reads in one order in every folder; two pages that only
existed to be version-free were folded into the pages that owned their facts.

**`version.html` had no place once the selector existed.** It was the one page left outside the versions,
listing the lines at `/version/` - and the selector on every page listed the same lines, on every page,
landing on the same page in the other line. A "Latest Version Docs" button beside it was a third way to the
current index, after the logo and the selector's `(current)` option. Both went. With the collection empty,
`_layouts/default.html`, `_includes/sidebar.html`, `_includes/menu.html` and `_data/sidebar.yml` had nothing
to render, so the `versions/` copies became the only ones and lost the prefix. `pages.xml` listed nothing
after that - `404.html` is excluded - and went too. `/version/` redirects to `/`.

**Release Notes is second, always.** The six pages that moved in on 2026-09-12 kept the `nav.order` they had
had on the old root, so the current line's sidebar read Quick Start, Release Notes, Core Concepts,
Configuration Basics, Generate a Client, API, Configuration, and the old lines read a different subset in a
different order. One sequence now, written into every folder; the numbers are in `$sites/docs#sidebar-order`.

**Configuration Basics folded into Configuration; Integration Guide left the docs.** Basics existed to be
version-free, and there is no version-free layer; every fact in it - the `Config_Files` tree, the four
override methods, the precedence table - is true in every folder and was already printed on the Configuration
page beside a second copy of the tree, with a third on Core. One page now, with Basics' headings kept so the
old anchors hold, and the two deleted pages redirect. The guide was a locker-shipping checkout story from
2023; its two reference facts - integers in one unit, box the irregular ones; the destination's sizes or your
own boxes as the bin set - went into Core Concepts and Presets, and the story is not documentation.

**Core lists one child page per file it reads.** `Cors.json` had been a section in the middle of the Core
page while `ForwardedHeaders.json` and `Presets.json` had pages; the switches (`SWAGGER_UI`, `SCALAR_UI`,
`DEBUG_ENDPOINT`, the port) were sections too. Core is now an overview, a file table and a switch table, and
CORS is the third child - the shape Diagnostics already had.

**What would reopen it:** a page that is genuinely the same in every line and changes often enough that
three copies drift - the answer then is a generated include, not a common collection.

### S13 - an icon on the page title and the top menu entries, nowhere else

**Decided (the maintainer, 2026-10-23):** "icons are done", shown one toned emoji on the page title and on each
top menu entry. On the markdown (2026-10-25): "we keep but not hard rule".

An emoji opening every heading and menu entry made the new look read as the old site. His aim, 2026-10-23: "I
want to achieve a clean and engaging look and I find icons bring out character and attention to the docs." So
the icons stay, in two places, toned down per theme. The markdown is left as it is written and the build drops
the rest, so no page had to be rewritten. How: `$sites/docs#icons`.

### S14 - Swagger UI keeps its own look, in a drawer that follows the theme

**Decided (the maintainer, 2026-11-06):** "trial but i dont think its called trial thater thatn modal or drawer /
we also need the dark mode i believe". On the drawer's left edge (2026-11-07): "grey".

Restyling Swagger UI means overriding its bundle, and each override can break at its next release. So the page
around it converts and the frame keeps the vendor's look. The bundle was raised to a version with a dark mode so
the frame can follow the site's theme. The edge is `--rule`, not ink. How: `$sites/docs#swagger`.

### S15 - an old line is restyled, never reworded

**Decided (the maintainer, 2026-11-07):** "i want the v2 and older docs home pages to remain their style but make
it a smaller a bit compact not the tiled style in version 3 but do give it a lift".

The layouts are shared, so every line takes the new look, and that is meant. Its words are a record of what was
true for that release (S11), so none change. The `v2.x` and `v1.x` home pages keep their link headings, smaller
and closer, each still a heading with an id. How: `$sites/docs`, *Versioning model*.

**The kind of a box may change, its text may not.** Two boxes in `v1.x`, on *Authentication* and *Users*, were warnings
about nothing that can go wrong. **Decided (the maintainer, 2026-12-10):** "note", over leaving them.

### S16 - a docs heading id holds no hidden emoji character

**Decided (the maintainer, 2026-12-10):** "clean", over fixing the one link that missed.

Some emoji end in a character nobody sees, and GFM keeps it in the id, as GitHub does. A link typed as `#-<heading>`
then misses. The docs drop it, on every version, old lines included. The cost, told to him first: a link saved from
outside to one of those headings opens the page at its top. How: `$sites/ruby`, *The markup*.

### S17 - no demo page changes its address

**Decided (the maintainer, 2026-12-03):** "none", asked which pages should move.

*Custom Sizes* stays at `/packing/`, though its name no longer says packing. A name is words and can change
freely. An address is what search engines ranked and what people saved, and moving it costs a redirect kept
forever. The addresses are the `permalink:` lines in `sites/demo/pages/`.

### S18 - Add bin and Add item add an empty row

**Decided (the maintainer, 2026-12-03):** "blank", keeping what the buttons already did.

The new row has no sizes; a new item's quantity starts at 1. A filled row would be a guess the visitor has to
clear first. Filled rows come from *Randomize*, which shows another hand-picked sample. The code is `addBin` and
`addItem` in `shared/packages/apps/src/custom-sizes/custom-sizes.ts`, which the image's packing page uses too.

## Pending

What the sites do and why. No quote from the maintainer covers these yet.

### S1 — the link preview is a square logo and a small card, and the two change together

Every page on both sites emits `og:image` pointing at `media/logo/binacle-logo-512x512a.png`, with
`twitter:card` set to `summary`.

**`summary` is not an oversight.** `summary_large_image` renders a wide card, and a wide card crops a square
image. The pair is only correct together: the day a 1200x630 image exists, `og_image` in each site's
`_config.yml` moves to it **and** `twitter:card` becomes `summary_large_image`. Changing either alone is worse
than changing neither.

**Why ship a logo rather than wait.** A missing `og:image` renders a bare grey card in Slack, Discord and
anywhere else a link is pasted. A small square card is worse than a designed one and better than none, and the
wiring is what takes the time — swapping the file later is one line per site.

### S2 — page first, brand last, separated by ` - `

`Custom Sizes - Binacle.Net`, not `Binacle.Net | Custom Sizes`.

**Tabs and search results truncate at the end.** Brand-first makes every tab and every search row open with the
same characters, so a reader with several open can tell none of them apart. The distinguishing words have to
lead. A page may override the whole string with `seo_title` when the composed one would stutter.

### S3 — the demo host calls itself Binacle.Net Demo, everywhere

`title` in `sites/demo/_config.yml` is `Binacle.Net Demo`, so it is the `<title>` suffix and `og:site_name`:
`Custom Sizes - Binacle.Net Demo`, the way `docs` ends in `Binacle.Net Docs`. The header bar's `wordmark` in
`_data/header.yml` says the same.

**A visitor needs to know which host they are on.** Without it the demo and the marketing site wear the same
name, and the nav's `Binacle.Net` link off the demo reads as a link to the page they are already on.

### S4 — the demo site has no collections at all

The two tool pages are pages in `sites/demo/pages/` carrying `applet: true` and an `order`. The chooser and the
nav menu select on that flag.

**They were an `apps` collection while the URLs were `/apps/:name/`.** Once the host became the index and the
tools moved to `/packing/` and `/vipaq/`, a collection expressed nothing a front-matter flag does not.

**A `sitemaps` collection went the same way**, and later than the first. A sitemap page under `pages/`
inherited the `pages/**` defaults — a layout and a sitemap entry — and needed two overrides to undo them,
which was the argument for keeping it a collection. `jekyll-multi-sitemap` removed the page entirely: the
`sitemaps:` block in `_config.yml` names the files and what each includes, and the gem generates them, so
there is nothing on disk to inherit a default. `sites/demo/_config.yml` declares no `collections:` key.

**`sites/docs` is the only site with a collection** — `versions` — and it is not a sitemap.

### S5 — legacy swagger pages keep `nofollow`; every other legacy page gets `follow`

De-indexed version pages are served `noindex, follow` so their links still lead somewhere worth crawling.
The swagger pages are the exception and stay `noindex, nofollow`, which is what they already were: a Swagger
shell has no links a crawler benefits from following.

**The inconsistency is deliberate and it is the smaller cost.** Making them uniform would mean either
following links that go nowhere, or dropping `follow` from every old page that has real ones.

### S7 - the demo's way out is the website and Docs, in the top bar and again in the footer

Someone who has just watched a box get packed needs a path to the documentation and to the product page, or they
leave through the back button. `sites/demo/_data/header.yml` ends with both, after the demo's own pages. The footer
carries both again, with GitHub and Docker Hub, because that is where someone who has finished looks.

### S8 - quotes are typed straight and the build curls them

`sites/docs/_config.yml` sets `smart_quotes : lsquo,rsquo,ldquo,rdquo` under `kramdown`. kramdown
rewrites a straight `'` or `"` into its curly form when the page is built.

**So type ASCII in the markdown.** `don't` in the source comes out as a curly apostrophe on the page. A curly
character typed into the source renders identically, which is why swapping one for the other changes nothing a
visitor sees, and why the source stops being a picture of the page as soon as anyone starts typing them.

**One setting is cheaper than checking every page by hand.** Every quote and apostrophe on the site comes out
in the same form whoever wrote the page, and a writer never has to think about it. **It applies to every
version folder, not just the current one**, so an older page is typed the same way as a new one.

### S9 - a term is separated from its meaning by a colon, on every version

`` `Enabled` (_boolean_): turns the feature on `` - the colon tight against the term, one space after. It is
the same list shape on every page of every version, so it gets one character.

**The site used an en dash on some pages and an em dash on others**, two characters for one job, and a reader
moving between versions saw both. Neither dash survives anywhere under `sites/docs/`: not in any version
folder, not in the outdated-version notice. **`lib/swagger-ui` is vendored and is not ours to punctuate.**

**A dash doing another job was not turned into a colon.** A pair around an aside became commas, a dash joining
two clauses became a full stop, and a dash inside a code block, a sample response or a config block is data and
was left alone.
