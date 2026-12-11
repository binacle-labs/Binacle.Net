# Rules

Every standing rule, one file per rule. **This page is the whole set.** Match what you are about to do against
the trigger, open that one file, skip the rest.

A rule is a standing instruction that does not change per task. How something *works* is a doc; what is not
done yet is a plan.

## Read before you start - always

Getting one of these wrong is expensive or cannot be undone. `CLAUDE.md` states them in one line each; the
files hold the carve-outs.

| Rule | In one line |
|---|---|
| [never-commit](never-commit.md) | Never commit, stage or push. Leave changes in the working tree. |
| [never-edit-published-sites](never-edit-published-sites.md) | Never edit anything under `sites/`. Carve-outs: the READMEs, security fixes to sample files. |
| [never-run-long-commands](never-run-long-commands.md) | The maintainer runs every suite, bench and measure. An agent never does. |
| [who-references-whom](who-references-whom.md) | The one reference matrix. Every layer, the outward boundary, the four exceptions. |
| [talking-to-the-maintainer](talking-to-the-maintainer.md) | In chat: plain English, no flattery, say when he is wrong. A question gets an answer, not work. |
| [only-the-maintainer-decides](only-the-maintainer-decides.md) | A plan holds suggestions. "Decided" needs his words, quoted and dated. |
| [keep-a-session-small](keep-a-session-small.md) | One session, one step. Warn him to start fresh before the session gets big. |

## Read when the trigger fires

| About to... | Read |
|---|---|
| write or edit a **code comment** - in any language, Sass and HTML too | [comments-are-for-humans](comments-are-for-humans.md) - the reason for the line, short and plain; the long reasoning goes in `.agents/design/` |
| write **words on a site page**, or add a page, band or include to a site | [words-in-markdown-not-html](words-in-markdown-not-html.md) - markdown or a data file, never HTML; no HTML inside markdown |
| write **text a user will see** - exception, log line, OpenAPI description, UI string | [plain-ascii-for-user-text](plain-ascii-for-user-text.md) |
| write **any doc, comment or explanation** | [plain-language](plain-language.md) |
| write a **doc, README or results file** a human reads | [a-doc-is-not-a-report](a-doc-is-not-a-report.md) - state what is true, not what you did to find it |
| write a **number** into a doc, README, plan, comment or recipe | [numbers-only-where-they-are-the-point](numbers-only-where-they-are-the-point.md) - leave out any count the code already holds |
| write a **heading in a public markdown file** - README, samples, the Docker Hub page, the docs site | [icon-headings-in-public-docs](icon-headings-in-public-docs.md) |
| add a **folder**, or write or edit a **`README.md`** outside `.agents/` | [every-folder-has-a-readme](every-folder-has-a-readme.md) |
| pass **settings to a tool**, or write a table or list inside a script or recipe | [config-goes-in-the-tools-own-file](config-goes-in-the-tools-own-file.md) - use the tool's config file; do not invent one |
| add a **file under `tooling/`**, or a file a recipe reads | [just-recipes-at-the-tooling-root](just-recipes-at-the-tooling-root.md) - the root is `.just` files; supporting files go in a folder named after the module |
| write or edit a **plan** | [plans-do-not-schedule-themselves](plans-do-not-schedule-themselves.md) |
| write anything a human reads **outside `.agents/`** | [ref-codes-stay-in-the-agent-docs](ref-codes-stay-in-the-agent-docs.md) |
| add a **fact** to any file under `.agents/` | [one-fact-one-place](one-fact-one-place.md) |
| **name** something in code, or give a name, value or class a new use | [one-name-one-job](one-name-one-job.md) |
| choose a **key or id**, or match on text a page shows | [keep-ids-apart-from-shown-words](keep-ids-apart-from-shown-words.md) |
| **store** a value, add a class or flag, or copy a number the code already has | [compute-derived-state](compute-derived-state.md) |
| copy a value into a **system that cannot read it** | [things-that-must-agree-get-a-test](things-that-must-agree-get-a-test.md) |
| **edit a doc or design record** | [keep-verified-current](keep-verified-current.md) |
| add **any link or `$` reference**, anywhere | [who-references-whom](who-references-whom.md) |
| touch a **release file**, or pick what to work on next | [the-release-set](the-release-set.md) |

## The front matter is the fetch key

Every rule carries the same fields, so the decision to open it can be made without opening it:

```yaml
description: what the rule says, in one line
load: always | on-trigger
when: the plain-language trigger
paths: [optional globs where it bites]
```

`_index.md` lists all of them as yaml with these fields. To find the rules for a file you are about to edit,
match its path against `paths:`.

Every other layer under `.agents/` carries the same keys for the same reason - `description`, and `when` or
`paths` where the file only matters for certain work. The `_index.md` of each layer is the searchable manifest.

## Adding one

One rule, one file, named after the rule. Same front matter. State the rule, then a short **Why**. Add a row
above. If it applies to only one topic it is probably not a rule - put it in the doc or memory that owns it.

**No duplication.** If two rules would restate the same thing, they are one rule: merge them and keep the
table. That is why the whole reference matrix is a single file.
