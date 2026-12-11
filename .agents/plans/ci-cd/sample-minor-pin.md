---
description: The Service sample pins the image to a minor version, and nothing moves it when a new minor ships.
state: idea
waits-on: "nobody - it is an idea"
horizon: undecided
paths: ["samples/docker/service/**"]
---

# The Service sample's minor pin

Every Docker sample pins `binacle/binacle-net:3` except `samples/docker/service/`, which pins a minor, today
`3.2`. Nothing reminds anyone to move it: it stayed on `3.1` after 3.2.0 shipped and was only caught on
2026-12-08.

Two ways to close it: a line in the release steps, or a check that fails when the pin is behind the latest
minor.
