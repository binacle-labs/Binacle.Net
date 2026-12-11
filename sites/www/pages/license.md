---
permalink: /license/
title: The AGPL-3.0 license, for companies
heading: Can your company use it?
description: >-
  Binacle.Net's code is under AGPL-3.0. Run the image as it ships and there is nothing to do. What counts as
  changing it, and what you publish if you do.
---

# {{ page.heading }}
{: .band--split }

Yes. The code is under AGPL-3.0, and running the image as it ships asks nothing of you: no fee, no signup,
nothing to publish.

The license asks for something only when you change the code and run your changed copy for other people.
{: .muted }

## Your code stays yours
{: .band--tint data-label="Your code" }

Your shop, warehouse system or checkout calls the API over HTTP. That makes it a separate program, and it stays
under whatever license you choose. The AGPL covers Binacle.Net, not the programs that talk to it.

## Configuring it is not changing it
{: data-label="Changing it" }

None of these change the code, and none of them leave you anything to publish:

- Environment variables
- Your own `Presets.json`
- Configuration files you mount into the container
- A reverse proxy in front of it
- The Docker and Kubernetes samples, as they are or edited

Changing it means editing the source and building your own image.
{: .verdict }

## If you change it
{: .band--tint data-label="If you change it" }

Fork it and change what you need. If you then run your changed copy as a service for other people, publish what
you changed, under AGPL-3.0.

Versions up to and including `3.0.0-beta.6` were released under GPL-3.0, and that license still applies to them.

## The parts that are not under AGPL
{: data-label="Other licenses" }

Some parts exist to be copied or built on, so they carry a permissive license instead:

- **The samples and the build tooling** - MIT. Copy them into your own project and nothing follows them.
- **ViPaq and the compact notation**, with their specification and test vectors - Apache-2.0. ViPaq is a
  packing result as one short string, and the compact notation is a short way to write bins and items as text. Write
  a reader in any language.
- **The TypeScript API client** - Apache-2.0. It goes inside your application.
- **The documentation** - CC BY 4.0.

[NOTICE](https://github.com/binacle-labs/Binacle.Net/blob/main/NOTICE) is the full map of which license covers
which part.

## This page is not legal advice.
{: .statement }

It is how the project reads its own license. The [license text](https://github.com/binacle-labs/Binacle.Net/blob/main/LICENSE.AGPL-3.0)
is what binds, and if your case is not on this page, it is the one to read - or to hand to your lawyer.
{: .muted }
