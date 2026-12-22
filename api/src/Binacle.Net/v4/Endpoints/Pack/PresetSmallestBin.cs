using System.ComponentModel;
using System.Net.Mime;
using Binacle.Net;
using Binacle.Net.Kernel.Endpoints;
using Binacle.Net.Services;
using Binacle.Net.v4.Contracts;
using Binacle.Net.v4.Contracts.Pack;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using OpenApiExamples.ExtensionMethods;
using Binacle.Net.Telemetry;

namespace Binacle.Net.v4.Endpoints.Pack;

internal class PresetSmallestBin : IGroupedEndpoint<ApiV4EndpointGroup>
{
	public void DefineEndpoint(RouteGroupBuilder group)
	{
		group.MapPost("pack/smallest-bin/{preset}", HandleAsync)
			.WithOperationId("pack.presetSmallestBin")
			.WithTags("Pack")
			.WithSummary("Pack the smallest bin in a preset")
			.WithDescription(
				"Pack every bin in a preset and return the result for the smallest bin that can fit the items. " +
				"When no bin fits them all, return the bin that packs the most of the items by volume, " +
				"and on a tie the smallest of those.")

			.Accepts<PackPresetSmallestBinRequest>(MediaTypeNames.Application.Json)
			.RequestExample<PackPresetSmallestBinRequestExample>(MediaTypeNames.Application.Json)

			.Produces<PackBinResponse>(StatusCodes.Status200OK, MediaTypeNames.Application.Json)
			.ResponseDescription(StatusCodes.Status200OK,
				"Returns the result of the packing operation for the smallest bin in the preset that can fit the items, " +
				"or for the bin in the preset that packs the most of them when none fits them all.")
			.ResponseExamples<PackPresetSmallestBinResponseExamples>(StatusCodes.Status200OK, MediaTypeNames.Application.Json)

			.ProducesProblem(StatusCodes.Status400BadRequest)
			.ResponseDescription(StatusCodes.Status400BadRequest, ResponseDescription.For400BadRequest)
			.ResponseExamples<Status400ResponseExamples>(StatusCodes.Status400BadRequest, MediaTypeNames.Application.ProblemJson)

			.Produces(StatusCodes.Status404NotFound)
			.ResponseDescription(StatusCodes.Status404NotFound, "If the preset does not exist.")

			.ProducesValidationProblem(StatusCodes.Status422UnprocessableEntity)
			.ResponseDescription(
				StatusCodes.Status422UnprocessableEntity,
				ResponseDescription.For400BadRequest
			)
			.ResponseExamples<PresetBinsValidationProblemResponseExamples>(
				StatusCodes.Status422UnprocessableEntity,
				MediaTypeNames.Application.ProblemJson
			)
			.RateLimited()
			.RequireCors(CorsPolicy.CoreApi);
	}

	internal static async Task<IResult> HandleAsync(
		[FromRoute][Description(SchemaDescriptions.PresetParam)] string preset,
		BindingResult<PackPresetSmallestBinRequest> bindingResult,
		IOptions<BinPresetOptions> presetOptions,
		IBinacleService binacleService,
		CancellationToken cancellationToken = default
	)
	{
		return await bindingResult.ValidateAsync(async request =>
		{
			if (!presetOptions.Value.TryGetPreset(preset, out var presetOption))
			{
				return Results.NotFound(null);
			}

			var result = await binacleService.SmallestBinAsync(
				request.Parameters.GetAlgorithm(),
				presetOption.Bins,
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
