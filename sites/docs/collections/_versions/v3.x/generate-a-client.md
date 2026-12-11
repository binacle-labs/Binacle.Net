---
title: Generate a client
description: >-
  Generate a typed API client from Binacle.Net's published OpenAPI documents. hey-api for TypeScript, Kiota for
  C#, two commands each.
nav:
  order: 5
  icon: 🧰
---

Every documented version publishes its OpenAPI documents. Point a generator at one and you get a typed client
in two commands.

There are no SDK packages to install. The published document is the deliverable, and the client is yours to
generate, read and keep in your own repository.

## 📡 Where the documents are

{{ page.version_label }} serves one document per API version:

- V3: [`{{ site.url }}{% vlink /swagger/v3.json %}`]({% vlink /swagger/v3.json %})
- V4: [`{{ site.url }}{% vlink /swagger/v4.json %}`]({% vlink /swagger/v4.json %})

The [API]({% vlink /api/index.md %}) pages describe the endpoints. Another version's documents are on its own
pages - pick the version in the sidebar.

> ⚠️ V4 is **experimental and can change at any time**. A client generated from `v4.json` will need
> regenerating, and your calling code will need editing, when the contracts move. Use V3 for anything you keep.
{: .block-warning}

## 🌐 Set the base URL yourself

The documents carry one `servers` entry and it is the relative URL `/`, because Binacle.Net is self-hosted
and the document cannot know your host. A generated client therefore does not know where your instance is.
Set the base URL in your own code. Both examples below do.

Kiota is the one to watch: with nothing to go on it falls back to the host it downloaded the document from,
which is the docs site and not your API. Assigning `BaseUrl` before you construct the client replaces it.

## 🟦 TypeScript with hey-api

```bash
mkdir binacle-client && cd binacle-client
npm init -y
npm pkg set type=module
npm install --save-dev @hey-api/openapi-ts typescript@5
npx @hey-api/openapi-ts -i {{ site.url }}{% vlink /swagger/v3.json %} -o src/client
```

That writes `src/client` with the request functions, the types and a fetch client.

> 💡 The `typescript@5` pin is deliberate. hey-api accepts a wider range, but npm resolves it to TypeScript 7,
> which the generator does not run on today.
{: .block-tip}

```typescript
import { client } from './src/client/client.gen';
import { packByPreset } from './src/client';

client.setConfig({ baseUrl: 'http://localhost:8080' });

const { data, error } = await packByPreset({
  path: { preset: 'rectangular-cuboids' },
  body: {
    parameters: { algorithm: 'FFD' },
    items: [{ id: 'box_3', quantity: 1, length: 12, width: 12, height: 12 }],
  },
});

if (error) throw error;
for (const result of data?.data ?? []) {
  console.log(result.bin.id, result.result);
}
```

## 🟪 C# with Kiota

There is no bin packing library for C# to install. Kiota writes a typed C# client for the API, and the packing
runs on your Binacle.Net instance.

```bash
dotnet tool install --global Microsoft.OpenApi.Kiota
dotnet new console -o binacle-client
cd binacle-client
dotnet add package Microsoft.Kiota.Bundle
kiota generate -l CSharp -d {{ site.url }}{% vlink /swagger/v3.json %} -c BinacleClient -n Binacle.Client -o ./Client
```

That writes `Client` with one request builder per path segment and the models under `Client/Models`.

```csharp
using Binacle.Client;
using Binacle.Client.Models;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Bundle;

var adapter = new DefaultRequestAdapter(new AnonymousAuthenticationProvider())
{
    BaseUrl = "http://localhost:8080"
};
var client = new BinacleClient(adapter);

var response = await client.Api.V3.Pack.ByPreset["rectangular-cuboids"].PostAsync(new PackByPresetRequest
{
    Parameters = new PackRequestParameters { Algorithm = Algorithm.FFD },
    Items = [new Box { Id = "box_3", Quantity = 1, Length = 12, Width = 12, Height = 12 }]
});

foreach (var result in response?.Data ?? [])
{
    Console.WriteLine($"{result.Bin?.Id} {result.Result}");
}
```

`AnonymousAuthenticationProvider` is right for a Binacle.Net instance with no authentication in front of it.
Put your own provider there if yours sits behind one.

## 🏷️ How the method names come out

The two generators name things differently, and neither is wrong.

- **hey-api names from `operationId`.** V3's ids come through as they are: `packByPreset()`, `fitByCustom()` and
  so on. V4's use dot notation, so `pack.customBin` becomes `packCustomBin()`.
- **Kiota names from the URL path** and ignores `operationId` entirely, so `POST /api/v3/pack/by-preset/{preset}`
  is `client.Api.V3.Pack.ByPreset["rectangular-cuboids"].PostAsync()`.

Both group the operations the same way, because the grouping comes from the tags in the document: `Pack`,
`Fit` and `Presets`.
