using System.Net.Mime;
using Binacle.Net;
using Binacle.Net.Kernel.Endpoints;
using Binacle.Net.Services;
using Binacle.Net.v4.Contracts;
using Binacle.Net.v4.Contracts.Pack;
using OpenApiExamples.ExtensionMethods;
using Binacle.Net.Telemetry;

namespace Binacle.Net.v4.Endpoints.Pack;

internal class CustomSmallestBin : IGroupedEndpoint<ApiV4EndpointGroup>
{
	public void DefineEndpoint(RouteGroupBuilder group)
	{
		group.MapPost("pack/smallest-bin", HandleAsync)
			.WithOperationId("pack.customSmallestBin")
			.WithTags("Pack")
			.WithSummary("Pack the smallest custom bin")
			.WithDescription(
				"Pack every custom bin and return the result for the smallest bin that can fit the items. " +
				"When no bin fits them all, return the bin that packs the most of the items by volume, " +
				"and on a tie the smallest of those.")
			
			.Accepts<PackCustomSmallestBinRequest>(MediaTypeNames.Application.Json)
			.RequestExample<PackCustomSmallestBinRequestExample>(MediaTypeNames.Application.Json)
			
			.Produces<PackBinResponse>(StatusCodes.Status200OK, MediaTypeNames.Application.Json)
			.ResponseDescription(StatusCodes.Status200OK, 
				"Returns the result of the packing operation for the smallest custom bin that can fit the items, " +
				"or for the custom bin that packs the most of them when none fits them all.")
			.ResponseExamples<PackCustomSmallestBinResponseExamples>(StatusCodes.Status200OK, MediaTypeNames.Application.Json)
			
			.ProducesProblem(StatusCodes.Status400BadRequest)
			.ResponseDescription(StatusCodes.Status400BadRequest, ResponseDescription.For400BadRequest)
			.ResponseExamples<Status400ResponseExamples>(StatusCodes.Status400BadRequest, MediaTypeNames.Application.ProblemJson)
			
			.ProducesValidationProblem(StatusCodes.Status422UnprocessableEntity)
			.ResponseDescription(
				StatusCodes.Status422UnprocessableEntity,
				ResponseDescription.For400BadRequest
			)
			.ResponseExamples<CustomBinsValidationProblemResponseExamples>(
				StatusCodes.Status422UnprocessableEntity,
				MediaTypeNames.Application.ProblemJson
			)
			.RateLimited()
			.RequireCors(CorsPolicy.CoreApi);
	}

	internal static async Task<IResult> HandleAsync(
		BindingResult<PackCustomSmallestBinRequest> bindingResult,
		IBinacleService binacleService,
		CancellationToken cancellationToken = default
	)
	{
		return await bindingResult.ValidateAsync(async request =>
		{
			var result = await binacleService.SmallestBinAsync(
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

