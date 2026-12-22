using Binacle.Net.Kernel.OpenApi.Helpers;
using Binacle.Net.Kernel.Serialization;
using Binacle.Net.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using OpenApiExamples;
using OpenApiExamples.Abstractions;
using System.ComponentModel;

namespace Binacle.Net.v4.Contracts.Pack;

#pragma warning disable CS1591

[Description("A request to pack items into the cheapest fitting custom bin.")]
public class PackCustomCheapestBinRequest : IWithOperationParameters, IWithBins<CostedBin>, IWithItems
{
	[JsonNotNull]
	[Description(SchemaDescriptions.Parameters)]
	public required OperationParameters Parameters { get; set; }

	[JsonNotNull]
	[Description(SchemaDescriptions.CostedBins)]
	public required List<CostedBin> Bins { get; set; }

	[JsonNotNull]
	[Description(SchemaDescriptions.Items)]
	public required List<Box> Items { get; set; }
}

internal class PackCustomCheapestBinRequestValidator : AbstractValidator<PackCustomCheapestBinRequest>
{
	public PackCustomCheapestBinRequestValidator()
	{
		Include(new OperationParametersValidator());
		Include(new BinsValidator<CostedBin>());
		Include(new ItemsValidator());

		RuleForEach(x => x.Bins).ChildRules(binValidator =>
		{
			binValidator.Include(new CostValidator());
		});
	}
}

internal class PackCustomCheapestBinRequestExample : ISingleOpenApiExamplesProvider<PackCustomCheapestBinRequest>
{
	public IOpenApiExample<PackCustomCheapestBinRequest> GetExample()
	{
		return OpenApiExample.Create(
			"packCustomCheapestBinRequest",
			"Pack Custom Cheapest Bin Request",
			"Example request where a larger bin costs more, except custom_bin_2, which is on promotion.",
			new PackCustomCheapestBinRequest()
			{
				Parameters = new OperationParameters()
				{
					Algorithm = Algorithm.Best,
					IncludeViPaqData = true,
				},
				Bins = ExampleData.CostedBins("custom_bin"),
				Items = ExampleData.Items()
			});
	}
}

internal class PackCustomCheapestBinResponseExamples : IMultipleOpenApiExamplesProvider<PackBinResponse>
{
	public IEnumerable<IOpenApiExample<PackBinResponse>> GetExamples()
	{
		// The second bin is the cheapest, and the third is the largest.
		var bins = ExampleData.Bins("custom_bin");

		yield return OpenApiExample.Create(
			"fullyPackedResponse",
			"Fully Packed Response",
			"Example response for the cheapest bin that fits every item. It is on promotion, so it is not the smallest.",
			PackExampleResponses.FullyPacked(bins[1], ExampleData.AllItemsPackedInSecondBin()));

		yield return OpenApiExample.Create(
			"partiallyPackedResponse",
			"Partially Packed Response",
			"Example response when no bin fits every item, so the one that packs the most of them is returned, " +
			"whatever it costs.",
			PackExampleResponses.PartiallyPacked(bins[2]));

		yield return OpenApiExample.Create(
			"unpackedResponse",
			"Unpacked Response",
			"Example response when none of the bins can fit any item.",
			PackExampleResponses.NotPacked(bins[1]));
	}
}

internal class PackCustomCheapestBinValidationProblemResponseExamples : IMultipleOpenApiExamplesProvider<ProblemDetails>
{
	public IEnumerable<IOpenApiExample<ProblemDetails>> GetExamples()
	{
		foreach (var example in new CustomBinsValidationProblemResponseExamples().GetExamples())
		{
			yield return example;
		}

		yield return OpenApiValidationProblemExample.Create(
			"invalidBinCost",
			"Invalid Bin Cost",
			"Example response when a bin has a cost below 0",
			new Dictionary<string, string[]>()
			{
				{ "Bins[0].Cost", ["'Cost' must be greater than or equal to '0'."] }
			}
		);
	}
}
