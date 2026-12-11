---
title: Binacle.Net Demo
seo_title: Pack a box in your browser - Binacle.Net Demo
heading: Pick a box to start
description: Try Binacle.Net in your browser. Put in your own box sizes and a list of items and watch them packed in 3D, or decode a ViPaq string. No signup.
permalink: /
excerpt: |
  Try the 3D bin packing API in your browser. Put in your own bins and items and watch them packed, or
  decode a ViPaq string into a 3D view.
boxes:
  - name: Small
    size: 62 x 45 x 8 cm
  - name: Medium
    size: 62 x 45 x 17 cm
  - name: Large
    size: 62 x 45 x 36 cm
---

# {{ page.heading }}
{: .hero }

Binacle.Net answers which box an order goes in, in milliseconds. Pick one of three boxes, add some everyday things, and see where
each one goes.

{% include box-cards.html %}

[Pack a box]({{ '/items/' | relative_url }}){: .button .button--primary }
{: .actions }

{% include home-still.html %}

## More ways to try it
{: .band--tint }

- [Custom Sizes]({{ '/packing/' | relative_url }}) - Put in your own bins and items, pick an algorithm, and watch
  Binacle.Net pack them.
- [ViPaq Decoder]({{ '/vipaq/' | relative_url }}) - Paste a ViPaq string from a response and see the packing drawn in 3D.
{: .doors .doors--row }

## Run it yourself
{: .band--wide #run data-label="For developers" }

One command starts Binacle.Net on your machine. [Quick start](https://docs.binacle.net/quick-start/) in the docs has the rest.

{% include components/command.html id="run" class="band__command" %}
