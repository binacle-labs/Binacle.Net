---
id: api/v4/add-endpoint
description: Step-by-step guide for adding a new v4 endpoint
verified: 2026-09-29
check: Code template matches a real v4 endpoint file and compiles
also_update:
  - api/v4
  - api/v4/contracts
paths:
  - "api/src/Binacle.Net/v4/**"

---

# How to Add an Endpoint

No manual registration needed — the app finds endpoints automatically.

New endpoints go in **v4 only**. Nothing a v3 client can see may change.

## Steps

### 1. Create contract types (if new)

Add request/response types under `api/src/Binacle.Net/v4/Contracts/`.

Request types should use the relevant `IWith*` interfaces (`IWithBin`, `IWithBins`, `IWithItems`, `IWithOperationParameters`).
See `$api/v4/contracts` for the full interface table and a concrete example request class.
Put `[JsonNotNull]` on every list, class and ID the request declares.
Add a FluentValidation validator in the same file.
Add OpenAPI examples next to the contract types — see `$api/v4/contracts` for the pattern.
Example classes use `RequestExample<T>`, `ResponseExamples<T>` from `OpenApiExamples.ExtensionMethods`.

### 2. Create the endpoint class

Create a file under `api/src/Binacle.Net/v4/Endpoints/<Tag>/`.

```csharp
internal class MyEndpoint : IGroupedEndpoint<ApiV4EndpointGroup>
{
    public void DefineEndpoint(RouteGroupBuilder group)
    {
        group.MapPost("my-route", HandleAsync)
            .WithOperationId("myTag.myRoute")   // every v3 and v4 endpoint has one; <tag>.<camelCaseRoute>
            .WithTags("MyTag")
            .WithSummary("...")
            .WithDescription("...")

            .Accepts<MyRequest>("application/json")
            .RequestExample<MyRequestExample>("application/json")

            .Produces<MyResponse>(StatusCodes.Status200OK, "application/json")
            .ResponseDescription(StatusCodes.Status200OK, "...")
            .ResponseExamples<MyResponseExamples>(StatusCodes.Status200OK, "application/json")

            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ResponseDescription(StatusCodes.Status400BadRequest, ResponseDescription.For400BadRequest)
            .ResponseExamples<Status400ResponseExamples>(StatusCodes.Status400BadRequest, "application/problem+json")

            .ProducesValidationProblem(StatusCodes.Status422UnprocessableEntity)
            .ResponseDescription(StatusCodes.Status422UnprocessableEntity, ResponseDescription.For400BadRequest)
            .ResponseExamples<MyValidationProblemResponseExamples>(StatusCodes.Status422UnprocessableEntity, "application/problem+json")

            .RateLimited()   // on user-request (fit/pack) endpoints — the ServiceModule supplies the policy
            .RequireCors(CorsPolicy.CoreApi);   // the CoreApi policy comes from the core, not a module
            // do NOT add .ProducesProblem(500) — ApiV4EndpointGroup sets it for all endpoints (`$api/openapi`)
    }

    internal static async Task<IResult> HandleAsync(
        BindingResult<MyRequest> bindingResult,
        IBinacleService binacleService,
        CancellationToken cancellationToken = default
    )
    {
        using var activity = Diagnostics.ActivitySource.StartActivity("My Operation: v4");

        return await bindingResult.ValidateAsync(async request =>
        {
            // call binacleService here
            return Results.Ok(...);
        });
    }
}
```

> **Rate limiting:** add `.RateLimited()` to endpoints that handle user compute requests (all `fit` and `pack`
> routes, including their preset variants). Read-only list endpoints do **not** get it — e.g. the live
> `GET /api/v4/presets` is not rate-limited. It says *this is user compute*, not which policy applies: the
> ServiceModule turns the marker into `ApiUsage` when it is loaded, and nothing does when it is not. The `429`
> follows the same marker, so a document generated without the module carries no `429` at all.

> **CORS:** add `.RequireCors(CorsPolicy.CoreApi)` where CORS protection is needed. Every v3 and v4 endpoint
> calls it today. The policy is registered by `Program.cs`, so it holds with every module off.

### 3. Create the response type (if new)

Subclass `BinResponseBase` and add a static `From()` factory:

```csharp
public class MyResponse : BinResponseBase
{
    public MyStatus Status { get; set; }

    internal static MyResponse From(OperationParameters parameters, OperationResult result)
    {
        var response = From<MyResponse>(parameters, result);
        response.Status = ...; // map from result
        return response;
    }
}
```

`BinResponseBase.From<T>()` populates the common fields (Bin, AlgorithmUsed, PackedItems, UnpackedItems,
volume percentages, ViPaqData). Your subclass only needs to set what's specific to the operation.

Response types live in `api/src/Binacle.Net/v4/Contracts/`. See `$api/v4/contracts` for existing types.

### 4. Done

The endpoint is auto-registered. No changes to `Program.cs` or any registration file needed.

## Preset Endpoints — 404 Case

If your endpoint takes `{preset}` or `{bin}` route params, you must handle the not-found case.
The preset or bin may not exist. Return `Results.NotFound()` and declare it in `DefineEndpoint`:

```csharp
.Produces(StatusCodes.Status404NotFound)
.ResponseDescription(StatusCodes.Status404NotFound, "Preset or bin not found.")
```

See `PresetBin.cs` in the existing v4 endpoints for a working example.

## Choosing the Service Method

See `$api/service` for the full method reference and call pattern.
Quick reference: single bin → `SingleBinAsync`, multiple bins → `MultipleBinsAsync`, smallest bin → `SmallestBinAsync`,
fullest bin → `BestBinAsync`, cheapest bin → `CheapestBinAsync`.
Each takes an `Algorithm?`: pass `request.Parameters.GetAlgorithm()`. `null` runs every algorithm and keeps the best.

To understand how the service runs algorithms and picks results, see `$lib/processors`
and `$lib/result-selection`.
