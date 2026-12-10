---
description: On a host whose default theme is not system, picking auto does not last past the next page load.
state: idea
waits-on: "nobody - it is an idea"
horizon: undecided
paths: ["packages/theme-switcher/**", "api/src/Binacle.Net.UIModule/UIModuleOptions.cs"]
---

# Auto theme does not stick

The theme switcher stores nothing when a visitor picks auto, so the next page load goes back to the host's
default. That only shows when the default is not `system`, and only the UI module's `DefaultTheme` can be set
that way.

The maintainer, 2026-11-04: *"for now we aceept that issue"*.
