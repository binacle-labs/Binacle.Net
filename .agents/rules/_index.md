---
description: Manifest of every file under .agents/rules, grouped by area. Regenerate with just agents all.
---

# Agent Rules Index

Every standing rule, one file per rule. `load: always` must be known before you start; the rest
are fetched when their `when:` fires. See [README.md](README.md) for the trigger table.

## General

```yaml
- file: a-doc-is-not-a-report.md
  description: "A doc states what is true, not what was done to find it out. No session narrative in a file a human reads."
  when: "writing or editing any doc, README, results file or other public markdown"
  load: on-trigger
  paths: ["**/README.md", "lib/results/**", "vipaq/results/**", ".agents/docs/**", ".agents/design/**"]
- file: comments-are-for-humans.md
  description: "A comment gives the reason for the line below it, in one short plain line. The long reasoning goes in .agents/design/, never in both."
  when: "writing or editing a code comment"
  load: on-trigger
  paths: ["**/*.cs", "**/*.ts", "**/*.js", "**/*.csproj", "**/*.props", "**/*.just", "**/*.yml", "**/*.scss", "**/*.css", "**/*.html"]
- file: compute-derived-state.md
  description: "A value that follows from another is computed where it is used, never written down beside it."
  when: "storing a value, adding a class or flag, or copying a number that already exists elsewhere in the code"
  load: on-trigger
  paths: ["**/*.cs", "**/*.cshtml", "**/*.ts", "**/*.js", "**/*.scss", "**/*.html", "**/*.rb"]
- file: config-goes-in-the-tools-own-file.md
  description: "If a tool reads a config file, use it. Do not invent a config format the code has to parse itself."
  when: "passing settings to a tool, or writing a table or list inside a script, recipe or workflow"
  load: on-trigger
  paths: ["**/*.just", "**/*.sh", "**/*.yml"]
- file: every-folder-has-a-readme.md
  description: "Every root folder has a README.md; a deeper one has it when a reader arriving cold needs more than the parent's index row. Written for a human."
  when: "adding a folder, or writing or editing any README.md outside .agents/"
  load: on-trigger
  paths: ["**/README.md"]
- file: icon-headings-in-public-docs.md
  description: "Public markdown uses one emoji icon on each section heading, matching README.md. The docs site keeps them in its markdown but shows only the page's own icon."
  when: "writing or editing a heading in a public markdown file"
  load: on-trigger
  paths: ["README.md", "**/README.md", "SECURITY.md", "DEVELOPMENT.md", "CONTRIBUTING.md", ".github/dockerhub-overview.md", "samples/**", "sites/**"]
- file: just-recipes-at-the-tooling-root.md
  description: "tooling/ root holds the .just modules and single files named <module>.<name>.<ext>. Three or more files for one module means a folder, and every folder there has a README."
  when: "adding a file under tooling/, or a file a just recipe reads"
  load: on-trigger
  paths: ["tooling/**"]
- file: keep-a-session-small.md
  description: "One session, one step. Read only what the step needs, tell the maintainer to start fresh before the session gets big, and split big work into files one session can finish."
  when: "at the start of a session, when a task grows, and when planning work"
  load: always
- file: keep-ids-apart-from-shown-words.md
  description: "An id the code matches on is never the word a person reads. Give it a short fixed id and keep the shown word apart."
  when: "choosing a key, id or lookup value, or matching on text that is shown on a page"
  load: on-trigger
  paths: ["**/*.cs", "**/*.cshtml", "**/*.ts", "**/*.js", "**/*.scss", "**/*.html", "**/*.rb"]
- file: keep-verified-current.md
  description: "When you edit a doc, update its verified date and check its also_update list. One carve-out - a prose-only edit that checks nothing against code does not bump the date."
  when: "editing any doc or design record"
  load: on-trigger
  paths: [".agents/docs/**", ".agents/design/**"]
- file: never-commit.md
  description: "The human commits, stages and pushes. An agent never does."
  when: "before any git command, and before saying a task is finished"
  load: always
- file: never-edit-published-sites.md
  description: "Everything under sites/ publishes to the internet and is written in its own session. Two carve-outs - the four repo-facing READMEs, and security fixes to sample files."
  when: "before editing anything under sites/"
  load: always
  paths: ["sites/**"]
- file: never-run-long-commands.md
  description: "The maintainer runs every suite, bench, measure and anything that starts the host. An agent never does."
  when: "before running any command that is not a read, a single-project build or a dry run"
  load: always
- file: numbers-only-where-they-are-the-point.md
  description: "Write a number only where it is the point. A count the code already holds goes stale with the next change."
  when: "writing a number into a doc, README, plan, comment or recipe"
  load: on-trigger
- file: one-fact-one-place.md
  description: "Put a fact in exactly one place and cross-link. A fact written twice will disagree."
  when: "adding a fact to any file under .agents/"
  load: on-trigger
  paths: [".agents/**"]
- file: one-name-one-job.md
  description: "Each name, value or number in the code means one thing. When one starts doing two jobs, split it."
  when: "naming something in code, or giving an existing name, value or class a new use"
  load: on-trigger
  paths: ["**/*.cs", "**/*.cshtml", "**/*.ts", "**/*.js", "**/*.scss", "**/*.html", "**/*.rb"]
- file: only-the-maintainer-decides.md
  description: "A plan holds suggestions. Only the maintainer turns one into a decision, in his own words. A suggestion is never a reason to argue with him."
  when: "writing into any file under .agents/, writing anything for the next session, or acting on what a plan says"
  load: always
- file: plain-ascii-for-user-text.md
  description: "Text that reaches a user stays plain ASCII - no em dashes, curly quotes, ellipsis characters or arrows."
  when: "writing text a user will see - validation and exception messages, log lines, OpenAPI descriptions, UI strings"
  load: on-trigger
  paths: ["api/src/**", "packages/**", "**/Config_Files/**"]
- file: plain-language.md
  description: "Plain, simple language in docs, comments and explanations. Cut any word that does not change the meaning."
  when: "writing any doc, comment or explanation"
  load: on-trigger
- file: plans-do-not-schedule-themselves.md
  description: "A plan says what the work is, never when it happens. Readiness is a key; shipping is the release set."
  when: "writing or editing a plan"
  load: on-trigger
- file: ref-codes-stay-in-the-agent-docs.md
  description: "A label like D16 is an agent cross-reference. Never put a bare code in anything a human reads."
  when: "writing anything a human reads outside .agents/ - a comment, release notes, PR text, a chat reply"
  load: on-trigger
- file: talking-to-the-maintainer.md
  description: "In chat - plain English, no flattery, say where he is wrong, and answer a question before changing anything."
  when: "every reply you write to the maintainer"
  load: always
- file: the-release-set.md
  description: "The release set holds what must ship with a version. An agent maintains it and never decides priority."
  when: "touching a release file, or deciding what to work on next"
  load: on-trigger
  paths: [".agents/release-v*.md", ".agents/post-release-v*.md"]
- file: things-that-must-agree-get-a-test.md
  description: "When the same fact has to live in two places that cannot read each other, a unit test checks they agree."
  when: "copying a value from one system, language or file into another that cannot read it"
  load: on-trigger
  paths: ["**/*.cs", "**/*.cshtml", "**/*.ts", "**/*.js", "**/*.scss", "**/*.html", "**/*.rb"]
- file: who-references-whom.md
  description: "The one reference matrix - what every file type may point at, what it may never point at, and the four exceptions. Docs and design point at each other; nothing outside .agents/ points into it, ever."
  when: "adding any link, $ reference or pointer, anywhere in the repo"
  load: always
- file: words-in-markdown-not-html.md
  description: "On the sites, the words a reader reads go in markdown or a data file, never in HTML. And no raw HTML inside markdown."
  when: "writing or editing words on a site page, or adding a page, a band or an include to a site"
  load: on-trigger
  paths: ["sites/**/*.html", "sites/**/*.md", "sites/**/_data/**"]
```
