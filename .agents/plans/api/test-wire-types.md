---
description: Find a clean way to test what the API answers when a request field is missing, null or the wrong type on the wire
state: idea
waits-on: "a better way to write these tests (horizon chosen by an agent, strike it if wrong)"
horizon: undecided
paths:
  - "api/test/**"
---

# Test the wire types

**What the maintainer wants (2026-12-23):** to check the wire types in the future, but *"we need to comeu p with a way
btter"* than the tests that were dropped, below.

The wire type is what the JSON really carries. A typed C# request cannot be sent with a number left out, null, or as
text, so a normal route test cannot reach those cases. Each should answer 400. No route test checks it for a number,
such as `length` or `cost`: if `required` came off one, no route test would fail.

**What was tried and dropped:** on `pack/cheapest-bin`, four tests for `cost` - left out, null, text, and a number in
quotes, which is accepted. They needed a helper in the test class that turned the request into raw JSON and edited it
by hand. It was hard to read and did again what `NegativeRequest.cs` does. A new way must not be that, and must not be
one more hand-written set per route.

**Suggested (agent, 2026-12-23):** one unit test that finds every number on every request contract by reflection and
checks it is `required`, the way `RequestNotNullTests` finds every list. No JSON, and a new field is covered the day it
is added. It checks the declaration, not the answer.
