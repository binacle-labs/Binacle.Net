using Binacle.Net.Kernel.OpenApi.Helpers;
using Binacle.Net.Kernel.Serialization;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using OpenApiExamples.Abstractions;
using System.ComponentModel;

namespace Binacle.Net.v4.Contracts;

#pragma warning disable CS1591

public abstract class CustomBinsRequestBase : IWithOperationParameters, IWithBins<Bin>, IWithItems
{
	[JsonNotNull]
	[Description(SchemaDescriptions.Parameters)]
	public required OperationParameters Parameters { get; set; }
	
	[JsonNotNull]
	[Description(SchemaDescriptions.Bins)]
	public required List<Bin> Bins { get; set; }
	
	[JsonNotNull]
	[Description(SchemaDescriptions.Items)]
	public required List<Box> Items { get; set; }
}

internal class CustomBinsRequestBaseValidator : AbstractValidator<CustomBinsRequestBase>
{
	public CustomBinsRequestBaseValidator()
	{
		Include(new OperationParametersValidator());
		Include(new BinsValidator<Bin>());
		Include(new ItemsValidator());
	}
}



internal class CustomBinsValidationProblemResponseExamples : IMultipleOpenApiExamplesProvider<ProblemDetails>
{
	public IEnumerable<IOpenApiExample<ProblemDetails>> GetExamples()
	{
		yield return OpenApiValidationProblemExample.Create(
			"invalidAlgorithm",
			"Invalid Algorithm",
			"Example response when you provide invalid algorithm",
			new Dictionary<string, string[]>()
			{
				{ "Parameters.Algorithm", [ErrorMessage.RequiredEnumValues<Algorithm>(nameof(IWithAlgorithm.Algorithm))] }
			}
		);
		
		yield return OpenApiValidationProblemExample.Create(
			"invalidBinData",
			"Invalid Bin Data",
			"Example response when you provide invalid Bin data",
			new Dictionary<string, string[]>()
			{
				{ "Bins", ["IDs in `Bins` must be unique"] },
				{ "Bins[0].Length", ["'Length' must be greater than '0'."] }
			}
		);

		yield return OpenApiValidationProblemExample.Create(
			"invalidItemData",
			"Invalid Item Data",
			"Example response when you provide invalid Item data",
			new Dictionary<string, string[]>()
			{
				{ "Items[1].Length", ["'Length' must be less than or equal to '65535'."] }
			}
		);
	}
}
