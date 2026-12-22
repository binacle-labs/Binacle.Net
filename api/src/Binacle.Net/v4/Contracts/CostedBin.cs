using System.ComponentModel;
using Binacle.Lib.Abstractions;
using Binacle.Net.Kernel.OpenApi.Attributes;
using Binacle.Net.Kernel.Serialization;

namespace Binacle.Net.v4.Contracts;

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

[Description("A bin (container) to pack items into, with what it costs to use.")]
public class CostedBin :
	IWithID,
	IWithDimensions,
	IIdentifiableBin,
	IWithReadOnlyCost
{
	[JsonNotNull]
	[Description(SchemaDescriptions.Id)]
	public required string ID { get; set; }

	[Description(SchemaDescriptions.Length)]
	[OpenApiSchemaRange(Minimum = 1)]
	public required int Length { get; set; }

	[Description(SchemaDescriptions.Width)]
	[OpenApiSchemaRange(Minimum = 1)]
	public required int Width { get; set; }

	[Description(SchemaDescriptions.Height)]
	[OpenApiSchemaRange(Minimum = 1)]
	public required int Height { get; set; }

	[Description(SchemaDescriptions.Cost)]
	[OpenApiSchemaRange(Minimum = 0)]
	public required decimal Cost { get; set; }

	internal static CostedBin From(string id, int length, int width, int height, decimal cost)
	{
		return new CostedBin()
		{
			ID = id,
			Length = length,
			Width = width,
			Height = height,
			Cost = cost
		};
	}
}
