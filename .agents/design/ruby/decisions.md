---
id: ruby/decisions
description: Ruby gem decisions ledger — why one computation feeds every gem, the one key whose generator order is load-bearing, how a gem's config names are chosen, what the gem name says about portability, why a portable gem may not name the product, and what decides a tag against a generator. Also why the docs markup filter is in binacle-docs and not in a generic gem, a theme gem or the site's _plugins, and why the markup both site gems share is one gem of its own, binacle-sites-core.
verified: 2026-12-10
check: R1 against the one place each key in the table is written, where a second writer is a bug; R2 against `priority :high` in sites/ruby/binacle-docs/lib/binacle-docs/versions/version_generator.rb and `priority :low` in jekyll-page-meta/meta_generator.rb; R5 by grepping every `ruby/jekyll-*` for the product and for its subject matter; R8 against sites/ruby/binacle-docs/lib/binacle-docs/markup/, its only home, jekyll-filters having no nokogiri in its gemspec, no ruby/jekyll-* gem naming a docs class, and no _plugins folder in sites/docs; R9 against sites/ruby/binacle-sites-core, whose lib registers no Liquid filter, tag or generator and holds the Sections class that Converter in binacle-www subclasses, against the gemspecs of binacle-docs, binacle-www and binacle-demo, which must each depend on it, and against sites/docs/Gemfile, sites/www/Gemfile and sites/demo/Gemfile, which must list it by path outside `group :jekyll_plugins`
paths:
  - "ruby/**"
  - "sites/ruby/**"
---

# Ruby gems — decisions ledger

Why the gems under `ruby/` are shaped this way. `$ruby` says what each one *is*; this says why, so a later
pass does not undo a deliberate choice.

**This is what survives `site-gem-extraction.md`**, the plan that ran the extraction on 24 Aug 2026 and was
deleted when it finished. Its per-gem notes, its defect list and its plan roster all went; these
decisions are the part that outlives the job.

## Pending

Written 2026-08-24, before the session logs start, so no quote from the maintainer can cover them.

### R1 — one computation, read as a plain key

**Compute once into page data. Render from page data.** A value two gems both need is written onto the page
by one generator, and every other gem reads it as an ordinary key. **No gem requires another, and no gem
guards on another's constant being defined.**

| Written by | Key | Read by |
|---|---|---|
| `jekyll-page-meta` | `page.meta.title` `.description` `.canonical` `.image` | its own tag, and structured data |
| `jekyll-breadcrumb-trail` | `page.breadcrumb_trail` | its own tag, and `jekyll-structured-data` |
| `binacle-docs` | `page.title_suffix` | `jekyll-page-meta`'s resolver, into the title |
| `binacle-docs`, or the page | `page.robots` | `jekyll-page-meta`'s tag, and `jekyll-structured-data` |
| `jekyll-multi-sitemap` | `site.sitemaps.urls` | its own `{% sitemap_links %}` |
| `jekyll-webmanifest` | `site.webmanifest.url` | its own link tag |

**Why.** A search engine compares the visible page against the markup. Two pieces of code computing one
value are free to disagree, and the failure is invisible — the page stays right while the markup quietly
stops matching it. One computation is the only fix that holds.

**The contract rots silently.** Rename a key in one gem and the other stops finding it with no error. That
is why every key above is named in both READMEs and asserted in both spec suites.

### R2 — generator order is load-bearing for exactly one key

`title_suffix` is stamped at `priority :high` and resolved into the title at `:low`. Get it backwards and
nothing errors: 118 documentation titles quietly lose their version.

**`robots`, `breadcrumb_trail` and everything else are read at render time and survive any order.** Only a
key read inside another *generator* is at risk. An audit found the rule written in three places as if it
bound every key; it binds one.

**Two generators of equal priority have no defined order at all.** Jekyll sorts on priority and stops. That
is not a thing to work around — it is a thing to design away from, which is R6.

### R3 — a gem's defaults are the words the ecosystem already uses

`description`, `og_image`, `robots`, `canonical`, `twitter_card`, `exclude`, `crumbtitle`. **A site whose own
vocabulary differs says so in config.** That line is the difference between a gem someone else can drop in
and a gem shaped around this repository.

Where nothing exists to copy, say so rather than inventing quietly: excluding a path *segment* from a
breadcrumb had no precedent anywhere, so `exclude` was chosen by analogy with Jekyll's own `exclude:`.

**The cost:** a site whose value differs from the gem's default repeats it in the gem's config block, the way
`jekyll-webmanifest` takes `name` from `site.title` unless `webmanifest.name` says otherwise. That is the right
trade — a shared gem carrying one site's vocabulary is the thing this whole split exists to avoid.

### R4 — the prefix says whether the gem is portable

**`jekyll-` means another site could load it.** `binacle-` means it carries something only this organisation
wants — `binacle-docs` holds the docs site's version scheme, `binacle-robots` holds one publisher's content-signals policy,
`binacle-sites-core` holds the markup the site gems share, in the design system's class names.
A `jekyll-` prefix on any of them would advertise something nobody else has a use for. The `binacle-` gems sit in
`sites/ruby/`, not `ruby/` (`$sites/ruby`).

Avoid a name already on rubygems: `jekyll-sitemap`, `jekyll-seo-tag`, `jekyll-feed` and `jekyll-breadcrumbs`
are all taken, which is why the gems here are named after the job rather than the obvious noun. **The names
are not checked against rubygems.** As path gems a clash costs nothing, and the check happens before
anything is published.

### R5 — a portable gem may not refer to the product, and the name is the smaller half

Nothing in a `jekyll-*` gem names this product, in code, in a spec or in a README. Specs build a throwaway
site at `https://example.com`.

**Grepping the name is not the check.** A page meta fixture described bin packing and a structured data
fixture was called "Packing Demo" while `grep -i binacle` came back clean through all of it. Grep the
subject matter too, and read the fixture copy by eye. A gem carrying the product in its own name is exempt —
that is what the name is for.

### R6 — a tag when it needs another gem's output, a generator when it does not

Both write into a site. What decides between them is R2's second paragraph.

**`binacle-robots` is a tag.** A generator would own the whole `robots.txt` and the sites would keep nothing
— but it needs the `Sitemap:` urls, which exist only after `jekyll-multi-sitemap`'s generator has run at
`:lowest`. Two generators at `:lowest` would appear in either order, so the lines would come and go at
random, and a `robots.txt` without them still looks valid. Tags render after every generator, so the two
sit in one file with no ordering rule and neither gem requiring the other.

**`jekyll-webmanifest` is a generator.** Every value is config, `site.title` or `site.description`, so it
waits on nothing and owns the file outright — which is what lets a site delete its manifest page rather than
shorten it. It is the better end state, and it is only available when nothing else is in the way.

### R7 — three config names moved while the gems were built

Recorded because each was sketched one way and shipped another, and the sketch reads more obvious than the
answer.

**The breadcrumb config took the ecosystem's words**, not the ones first drafted: `hide` became `exclude`,
`label_from` became `title_from` defaulting to `[crumbtitle, title]`, `home_label`/`home_html` nested under
`home:` to match `page_meta`'s `description.from`, `nav_class` became `class`. **`separator` was dropped
outright** — the standard breadcrumb markup draws the separator in CSS, and both the ARIA pattern and
Bootstrap agree, so a separator setting would only enable markup nobody should emit.

**A page declares its structured data type as `structured_data: type:`, not `schema:` or `seo:`**, because a
key is named after what it produces and `seo:` produces nothing. `sites/docs` sets `default_type: WebPage`;
without it, 118 pages get no node at all.

## Decided

### R8 — the docs markup filter is a gem of the docs site, not generic, not in a theme gem, not in `_plugins`

The maintainer, 2026-11-06: "i dont like that we pout site specific classes into ruby gems that are generic".
`doc_body` and `doc_sections` write the docs' own classes and phrases, and had been in `jekyll-filters`, which every
site loads, so every site carried Nokogiri. They are in `binacle-docs`. `binacle-www` does not depend on
`binacle-docs`: it has its own filter, and the two gems share only `binacle-sites-core` (R9).

**A theme gem cannot hold them.** Jekyll loads plugins only from the gems a theme names as dependencies, so the
filter cannot live in the design system's gem. **The site's `_plugins/` folder is Jekyll's place for one site's own
code, and was not chosen:** it has no specs and no coverage, which every gem here has.

**`doc_body`'s class list must match the design system's Sass.** That is level 4 using level 3 names, which the
levels rule allows. A class renamed in the Sass breaks a docs style with no error.

### R9 — the markup both site gems repeat is one gem of its own, `binacle-sites-core`

`binacle-docs` and `binacle-www` wrote the same markup jobs twice: link tiles, code blocks, tables, labelled lists
and `add_class`. They are now in `sites/ruby/binacle-sites-core`, two plain Ruby modules, `Binacle::SitesCore::Markup` and
`CodeBlocks`, that work on a Nokogiri fragment. The section builder is there too, as a class, `Binacle::SitesCore::Sections`,
which a site gem subclasses for its own looks and parts. The three site gems, `binacle-docs`, `binacle-www` and `binacle-demo`, depend on it in their gemspec, and each site's `Gemfile` lists it
by path outside `group :jekyll_plugins`, as it has no plugin to load.

**Decided (the maintainer, 2026-11-28):** one shared gem plus a small gem per site, over one gem with a folder per
site. His answer: "A".

**Decided (the maintainer, 2026-11-28):** the name `binacle-sites-core`, after Ruby's `-core` convention for the base
gem of a family, as `rspec-core`. His answer: "sites-core".

**Decided (the maintainer, 2026-11-28):** link tiles become a `nav` with a name: "nav". Code blocks share a base:
"base". Tables share a base: "base".

**Decided (the maintainer, 2026-11-28):** the section builder moves into the shared gem. He was offered two ways: move
it into `binacle-sites-core`, shared by `binacle-www` and the demo gem, or copy about 140 lines of it into the demo
gem. His answer: "move". A class to subclass was picked over a module with hooks, as a site overrides a few methods and
keeps the rest.

**What stays in each site gem.** Which `pre` and which tables a site takes is passed in as a selector. The code-only
table cell is each site's own. Docs keeps the language head, JSON colours, wrap, tabs, folds, `table--reference` and the
scroll box. Www keeps the hero, the statement, columns, the row of steps and the verdicts, as a subclass of the shared builder, and its own list of looks. Demo adds one look, the hero at the top of its home page, which its subclass draws; it also names the tile lists.

**Decided (the maintainer, 2026-11-28):** the demo home gets a gem of its own, `binacle-demo`. His answer: "its own".

**Decided (the maintainer, 2026-11-28):** the demo home's top is a look of `binacle-demo`'s own, `hero`, as `www` has
one, over keeping it as an HTML include. His answer: "look".

**It registers no Liquid filter, tag or generator.** The site gems call it from their own filters, so it needs no
`plugins:` line.

**The list of looks a heading may carry is per site.** The shared class knows the band, split and body looks; a site
adds its own, and a mark in neither list stops the build.

**A class set there changes on every site.** The design system's Sass has to know it, as R8 says of `doc_body`.
