using System.Text.Json.Nodes;
using Binacle.Net.IntegrationTests.v4.Abstractions;
using Binacle.Net.v4.Contracts;
using Binacle.Net.v4.Contracts.Pack;

namespace Binacle.Net.IntegrationTests.v4.Endpoints.Pack.PresetSmallestBin;

[Trait("Behavioral Tests", "Ensures operations behave as expected")]
public class PackPresetSmallestBinBehavior : BehaviourTestsBase
{
	private const string routePath = "/api/v4/pack/smallest-bin/{preset}";

	private static string UrlFor(string preset) => routePath.Replace("{preset}", preset);

	private readonly PackPresetSmallestBinRequest sampleRequest = new()
	{
		Parameters = new() { Algorithm = Algorithm.Best },
		Items =
		[
			new() { ID = "box_1", Quantity = 2, Length = 2, Width = 5, Height = 10 },
			new() { ID = "box_2", Quantity = 1, Length = 12, Width = 15, Height = 10 },
			new() { ID = "box_3", Quantity = 1, Length = 12, Width = 10, Height = 15 },
		]
	};

	public PackPresetSmallestBinBehavior(BinacleApi sut) : base(sut)
	{
	}

	#region Response Statuses

	[Fact(DisplayName = $"POST {routePath}. With Existing Preset, Returns 200 OK")]
	public Task Post_WithExistingPreset_Returns_200Ok()
		=> base.Request_Returns_200Ok(UrlFor(PresetKeys.Sample), this.sampleRequest);

	[Fact(DisplayName = $"POST {routePath}. With Non-Existing Preset, Returns 404 NotFound")]
	public Task Post_WithNonExistingPreset_Returns_404NotFound()
		=> base.Request_Returns_404NotFound(UrlFor("non-existing-preset"), this.sampleRequest);

	[Fact(DisplayName = $"POST {routePath}. Without Algorithm, Returns 422 UnprocessableContent")]
	public async Task Post_WithoutAlgorithm_Returns_422UnprocessableContent()
	{
		this.sampleRequest.Parameters!.Algorithm = null;
		await base.Request_Returns_422UnprocessableContent(UrlFor(PresetKeys.Sample), this.sampleRequest);
	}

	[Fact(DisplayName = $"POST {routePath}. With Unknown Algorithm, Returns 422 UnprocessableContent")]
	public async Task Post_WithUnknownAlgorithm_Returns_422UnprocessableContent()
	{
		await base.RequestWithFieldValue_Returns_422UnprocessableContent(
			UrlFor(PresetKeys.Sample),
			this.sampleRequest,
			JsonValue.Create("invalid"),
			nameof(PackPresetSmallestBinRequest.Parameters),
			nameof(OperationParameters.Algorithm)
		);
	}

	[Fact(DisplayName = $"POST {routePath}. With Numeric Algorithm, Returns 422 UnprocessableContent")]
	public async Task Post_WithNumericAlgorithm_Returns_422UnprocessableContent()
	{
		await base.RequestWithFieldValue_Returns_422UnprocessableContent(
			UrlFor(PresetKeys.Sample),
			this.sampleRequest,
			JsonValue.Create(1),
			nameof(PackPresetSmallestBinRequest.Parameters),
			nameof(OperationParameters.Algorithm)
		);
	}

	[Theory(DisplayName = $"POST {routePath}. With Null Field, Returns 400 BadRequest")]
	[InlineData(nameof(PackPresetSmallestBinRequest.Items))]
	[InlineData($"{nameof(PackPresetSmallestBinRequest.Items)}[1]")]
	[InlineData(nameof(PackPresetSmallestBinRequest.Parameters))]
	[InlineData($"{nameof(PackPresetSmallestBinRequest.Items)}[1].{nameof(Box.ID)}")]
	public Task Post_WithNullField_Returns_400BadRequest(string field)
		=> base.RequestWithNullField_Returns_400BadRequest(
			routePath.Replace("{preset}", PresetKeys.Sample),
			this.sampleRequest,
			field
		);

	[Fact(DisplayName = $"POST {routePath}. Without Items, Returns 422 UnprocessableContent")]
	public async Task Post_WithoutItems_Returns_422UnprocessableContent()
	{
		this.sampleRequest.Items = [];
		await base.Request_Returns_422UnprocessableContent(UrlFor(PresetKeys.Sample), this.sampleRequest);
	}

	[Fact(DisplayName = $"POST {routePath}. With Duplicate Item IDs, Returns 422 UnprocessableContent")]
	public async Task Post_WithDuplicateItemIds_Returns_422UnprocessableContent()
	{
		foreach (var item in this.sampleRequest.Items!)
			item.ID = "box_1";
		await base.Request_Returns_422UnprocessableContent(UrlFor(PresetKeys.Sample), this.sampleRequest);
	}

	#endregion

	#region Response Data

	[Fact(DisplayName = $"POST {routePath}. With Sample Scenario, Returns Every Item In The Same Bin")]
	public async Task Post_WithSampleScenario_ReturnsEveryItemInTheSameBin()
	{
		var request = new PackPresetSmallestBinRequest
		{
			Parameters = new() { Algorithm = Algorithm.FFD },
			Items = SampleScenarioItems()
		};

		await base.PackRequest_Validate(UrlFor(SampleScenario.PresetKey), request, result => SampleScenarioComesBackWhole(result));
	}

	[Fact(DisplayName = $"POST {routePath}. Returns A Single Bin From The Preset")]
	public Task Post_ReturnsSingleBinFromPreset()
		=> base.PackRequest_Validate(UrlFor(PresetKeys.Sample), this.sampleRequest,
			result => SamplePreset.BinIds.ShouldContain(result.Bin.ID));

	[Fact(DisplayName = $"POST {routePath}. With Algorithm FFD, Returns AlgorithmUsed FFD")]
	public async Task Post_WithAlgorithmFFD_ReturnsAlgorithmUsedFFD()
	{
		var request = new PackPresetSmallestBinRequest
		{
			Parameters = new() { Algorithm = Algorithm.FFD },
			Items = this.sampleRequest.Items
		};
		await base.PackRequest_Validate(UrlFor(PresetKeys.Sample), request,
			result => result.AlgorithmUsed.ShouldBe("FFD"));
	}

	// A 1x1x1 item packs into every bin in the preset, so the least roomy one has to win outright.
	[Fact(DisplayName = $"POST {routePath}. Returns The Smallest Bin That Packs All Items")]
	public async Task Post_ReturnsSmallestBinThatPacks()
	{
		var request = new PackPresetSmallestBinRequest
		{
			Parameters = new() { Algorithm = Algorithm.FFD },
			Items = [new() { ID = "tiny_box", Quantity = 1, Length = 1, Width = 1, Height = 1 }]
		};
		await base.PackRequest_Validate(UrlFor(PresetKeys.Sample), request, result =>
		{
			result.Bin.ID.ShouldBe(SamplePreset.SmallestBinId);
			result.Status.ShouldBe(BinPackResultStatus.FullyPacked);
		});
	}

	// The 100 cube only goes in the largest bin, and the 700 cube goes in none.
	[Fact(DisplayName = $"POST {routePath}. When Nothing Fully Packs, Returns The Bin That Packs The Most")]
	public async Task Post_WhenNothingFullyPacks_ReturnsBinThatPacksTheMost()
	{
		var request = new PackPresetSmallestBinRequest
		{
			Parameters = new() { Algorithm = Algorithm.FFD },
			Items =
			[
				new() { ID = "medium_cube", Quantity = 1, Length = 100, Width = 100, Height = 100 },
				new() { ID = "huge_cube", Quantity = 1, Length = 700, Width = 700, Height = 700 },
			]
		};
		await base.PackRequest_Validate(UrlFor(PresetKeys.Sample), request, result =>
		{
			result.Status.ShouldBe(BinPackResultStatus.PartiallyPacked);
			result.Bin.ID.ShouldBe("600x400x300");
		});
	}

	[Fact(DisplayName = $"POST {routePath}. Without IncludeViPaqData, Returns No ViPaqData")]
	public Task Post_WithoutIncludeViPaqData_Returns_NoViPaqData()
		=> base.PackRequest_Validate(UrlFor(PresetKeys.Sample), this.sampleRequest,
			result => result.ViPaqData.ShouldBeNull());

	#endregion
}
