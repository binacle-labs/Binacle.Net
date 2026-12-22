using System.Net.Mime;
using Binacle.Net;
using Binacle.Net.Kernel.Endpoints;
using Binacle.Net.Services;
using Binacle.Net.v4.Contracts;
using Binacle.Net.v4.Contracts.Pack;
using OpenApiExamples.ExtensionMethods;
using Binacle.Net.Telemetry;

namespace Binacle.Net.v4.Endpoints.Pack;

internal class CustomCheapestBin : IGroupedEndpoint<ApiV4EndpointGroup>
{
	public void DefineEndpoint(RouteGroupBuilder group)
	{
		group.MapPost("pack/cheapest-bin", HandleAsync)
			.WithOperationId("pack.customCheapestBin")
			.WithTags("Pack")
			.WithSummary("Pack the cheapest custom bin")
			.WithDescription(
				"Pack every custom bin and return the result for the cheapest bin that can fit the items. " +
				"Each bin carries its own cost, and on a tie the smallest of the cheapest bins is returned. " +
				"When no bin fits them all, return the bin that packs the most of the items by volume, " +
				"even if it costs the most. Cost then decides only between bins that pack the same amount.")

			.Accepts<PackCustomCheapestBinRequest>(MediaTypeNames.Application.Json)
			.RequestExample<PackCustomCheapestBinRequestExample>(MediaTypeNames.Application.Json)

			.Produces<PackBinResponse>(StatusCodes.Status200OK, MediaTypeNames.Application.Json)
			.ResponseDescription(StatusCodes.Status200OK,
				"Returns the result of the packing operation for the cheapest custom bin that can fit the items, " +
				"or for the custom bin that packs the most of them when none fits them all. " +
				"The bin comes back without its cost, so match it by its ID.")
			.ResponseExamples<PackCustomCheapestBinResponseExamples>(StatusCodes.Status200OK, MediaTypeNames.Application.Json)

			.ProducesProblem(StatusCodes.Status400BadRequest)
			.ResponseDescription(StatusCodes.Status400BadRequest, ResponseDescription.For400BadRequest)
			.ResponseExamples<Status400ResponseExamples>(StatusCodes.Status400BadRequest, MediaTypeNames.Application.ProblemJson)

			.ProducesValidationProblem(StatusCodes.Status422UnprocessableEntity)
			.ResponseDescription(
				StatusCodes.Status422UnprocessableEntity,
				ResponseDescription.For400BadRequest
			)
			.ResponseExamples<PackCustomCheapestBinValidationProblemResponseExamples>(
				StatusCodes.Status422UnprocessableEntity,
				MediaTypeNames.Application.ProblemJson
			)
			.RateLimited()
			.RequireCors(CorsPolicy.CoreApi);
	}

	internal static async Task<IResult> HandleAsync(
		BindingResult<PackCustomCheapestBinRequest> bindingResult,
		IBinacleService binacleService,
		CancellationToken cancellationToken = default
	)
	{
		return await bindingResult.ValidateAsync(async request =>
		{
			var result = await binacleService.CheapestBinAsync(
				request.Parameters.GetAlgorithm(),
				request.Bins,
				request.Items,
				request.Parameters.ForPackingOperation(),
				cancellationToken
			);

			using (var responseActivity = Diagnostics.ActivitySource.StartActivity("create response"))
			{
				return Results.Ok(
					PackBinResponse.From(
						request.Parameters,
						result
					)
				);
			}
		});
	}
}
