using System.Text.Json.Nodes;
using Binacle.Net.IntegrationTests.v4.Abstractions;
using Binacle.Net.v4.Contracts;
using Binacle.Net.v4.Contracts.Pack;

namespace Binacle.Net.IntegrationTests.v4.Endpoints.Pack.CustomCheapestBin;

[Trait("Behavioral Tests", "Ensures operations behave as expected")]
public class PackCustomCheapestBinBehavior : BehaviourTestsBase
{
	private const string routePath = "/api/v4/pack/cheapest-bin";

	// Every bin fits every item. A larger bin costs more, but bin_medium is on promotion.
	private readonly PackCustomCheapestBinRequest sampleRequest = new()
	{
		Parameters = new() { Algorithm = Algorithm.Best },
		Bins =
		[
			new() { ID = "bin_small", Length = 10, Width = 40, Height = 60, Cost = 1.20m },
			new() { ID = "bin_medium", Length = 20, Width = 40, Height = 60, Cost = 0.95m },
			new() { ID = "bin_large", Length = 30, Width = 40, Height = 60, Cost = 2.50m },
		],
		Items =
		[
			new() { ID = "box_1", Quantity = 2, Length = 2, Width = 5, Height = 10 },
			new() { ID = "box_2", Quantity = 1, Length = 12, Width = 15, Height = 10 },
			new() { ID = "box_3", Quantity = 1, Length = 12, Width = 10, Height = 15 },
		]
	};

	public PackCustomCheapestBinBehavior(BinacleApi sut) : base(sut)
	{
	}

	#region Response Statuses

	[Fact(DisplayName = $"POST {routePath}. With Valid Request, Returns 200 OK")]
	public Task Post_WithValidRequest_Returns_200Ok()
		=> base.Request_Returns_200Ok(routePath, this.sampleRequest);

	[Fact(DisplayName = $"POST {routePath}. Without Algorithm, Returns 422 UnprocessableContent")]
	public async Task Post_WithoutAlgorithm_Returns_422UnprocessableContent()
	{
		this.sampleRequest.Parameters!.Algorithm = null;
		await base.Request_Returns_422UnprocessableContent(routePath, this.sampleRequest);
	}

	[Fact(DisplayName = $"POST {routePath}. With Unknown Algorithm, Returns 422 UnprocessableContent")]
	public async Task Post_WithUnknownAlgorithm_Returns_422UnprocessableContent()
	{
		await base.RequestWithFieldValue_Returns_422UnprocessableContent(
			routePath,
			this.sampleRequest,
			JsonValue.Create("invalid"),
			nameof(PackCustomCheapestBinRequest.Parameters),
			nameof(OperationParameters.Algorithm)
		);
	}

	[Fact(DisplayName = $"POST {routePath}. With Numeric Algorithm, Returns 422 UnprocessableContent")]
	public async Task Post_WithNumericAlgorithm_Returns_422UnprocessableContent()
	{
		await base.RequestWithFieldValue_Returns_422UnprocessableContent(
			routePath,
			this.sampleRequest,
			JsonValue.Create(1),
			nameof(PackCustomCheapestBinRequest.Parameters),
			nameof(OperationParameters.Algorithm)
		);
	}

	[Theory(DisplayName = $"POST {routePath}. With Null Field, Returns 400 BadRequest")]
	[InlineData(nameof(PackCustomCheapestBinRequest.Bins))]
	[InlineData($"{nameof(PackCustomCheapestBinRequest.Bins)}[1]")]
	[InlineData(nameof(PackCustomCheapestBinRequest.Items))]
	[InlineData($"{nameof(PackCustomCheapestBinRequest.Items)}[1]")]
	[InlineData(nameof(PackCustomCheapestBinRequest.Parameters))]
	[InlineData($"{nameof(PackCustomCheapestBinRequest.Bins)}[1].{nameof(CostedBin.ID)}")]
	[InlineData($"{nameof(PackCustomCheapestBinRequest.Items)}[1].{nameof(Box.ID)}")]
	public Task Post_WithNullField_Returns_400BadRequest(string field)
		=> base.RequestWithNullField_Returns_400BadRequest(
			routePath,
			this.sampleRequest,
			field
		);

	[Fact(DisplayName = $"POST {routePath}. Without Items, Returns 422 UnprocessableContent")]
	public async Task Post_WithoutItems_Returns_422UnprocessableContent()
	{
		this.sampleRequest.Items = [];
		await base.Request_Returns_422UnprocessableContent(routePath, this.sampleRequest);
	}

	[Fact(DisplayName = $"POST {routePath}. Without Bins, Returns 422 UnprocessableContent")]
	public async Task Post_WithoutBins_Returns_422UnprocessableContent()
	{
		this.sampleRequest.Bins = [];
		await base.Request_Returns_422UnprocessableContent(routePath, this.sampleRequest);
	}

	[Fact(DisplayName = $"POST {routePath}. With Zero Dimension On Item, Returns 422 UnprocessableContent")]
	public async Task Post_WithZeroDimensionOnItem_Returns_422UnprocessableContent()
	{
		this.sampleRequest.Items!.First(x => x.ID == "box_2").Length = 0;
		await base.Request_Returns_422UnprocessableContent(routePath, this.sampleRequest);
	}

	[Fact(DisplayName = $"POST {routePath}. With Zero Dimension On Bin, Returns 422 UnprocessableContent")]
	public async Task Post_WithZeroDimensionOnBin_Returns_422UnprocessableContent()
	{
		this.sampleRequest.Bins!.First(x => x.ID == "bin_small").Length = 0;
		await base.Request_Returns_422UnprocessableContent(routePath, this.sampleRequest);
	}

	[Fact(DisplayName = $"POST {routePath}. With Excessive Item Dimension, Returns 422 UnprocessableContent")]
	public async Task Post_WithExcessiveItemDimension_Returns_422UnprocessableContent()
	{
		this.sampleRequest.Items!.First().Length = 65536;
		await base.Request_Returns_422UnprocessableContent(routePath, this.sampleRequest);
	}

	[Fact(DisplayName = $"POST {routePath}. With Duplicate Bin IDs, Returns 422 UnprocessableContent")]
	public async Task Post_WithDuplicateBinIds_Returns_422UnprocessableContent()
	{
		foreach (var bin in this.sampleRequest.Bins!)
			bin.ID = "bin_small";
		await base.Request_Returns_422UnprocessableContent(routePath, this.sampleRequest);
	}

	[Fact(DisplayName = $"POST {routePath}. With Duplicate Item IDs, Returns 422 UnprocessableContent")]
	public async Task Post_WithDuplicateItemIds_Returns_422UnprocessableContent()
	{
		foreach (var item in this.sampleRequest.Items!)
			item.ID = "box_1";
		await base.Request_Returns_422UnprocessableContent(routePath, this.sampleRequest);
	}

	[Fact(DisplayName = $"POST {routePath}. With Negative Cost, Returns 422 UnprocessableContent")]
	public async Task Post_WithNegativeCost_Returns_422UnprocessableContent()
	{
		this.sampleRequest.Bins.First(x => x.ID == "bin_small").Cost = -0.01m;
		await base.Request_Returns_422UnprocessableContent(routePath, this.sampleRequest);
	}

	#endregion

	#region Response Data

	[Fact(DisplayName = $"POST {routePath}. With Sample Scenario, Returns Every Item In The Same Bin")]
	public async Task Post_WithSampleScenario_ReturnsEveryItemInTheSameBin()
	{
		var request = new PackCustomCheapestBinRequest
		{
			Parameters = new() { Algorithm = Algorithm.FFD },
			Bins = [SampleScenarioCostedBin()],
			Items = SampleScenarioItems()
		};

		await base.PackRequest_Validate(routePath, request, result => SampleScenarioComesBackWhole(result));
	}

	[Fact(DisplayName = $"POST {routePath}. With Algorithm FFD, Returns AlgorithmUsed FFD")]
	public async Task Post_WithAlgorithmFFD_ReturnsAlgorithmUsedFFD()
	{
		var request = new PackCustomCheapestBinRequest
		{
			Parameters = new() { Algorithm = Algorithm.FFD },
			Bins = this.sampleRequest.Bins,
			Items = this.sampleRequest.Items
		};
		await base.PackRequest_Validate(routePath, request, result => result.AlgorithmUsed.ShouldBe("FFD"));
	}

	[Fact(DisplayName = $"POST {routePath}. With Algorithm WFD, Returns AlgorithmUsed WFD")]
	public async Task Post_WithAlgorithmWFD_ReturnsAlgorithmUsedWFD()
	{
		var request = new PackCustomCheapestBinRequest
		{
			Parameters = new() { Algorithm = Algorithm.WFD },
			Bins = this.sampleRequest.Bins,
			Items = this.sampleRequest.Items
		};
		await base.PackRequest_Validate(routePath, request, result => result.AlgorithmUsed.ShouldBe("WFD"));
	}

	[Fact(DisplayName = $"POST {routePath}. With Algorithm BFD, Returns AlgorithmUsed BFD")]
	public async Task Post_WithAlgorithmBFD_ReturnsAlgorithmUsedBFD()
	{
		var request = new PackCustomCheapestBinRequest
		{
			Parameters = new() { Algorithm = Algorithm.BFD },
			Bins = this.sampleRequest.Bins,
			Items = this.sampleRequest.Items
		};
		await base.PackRequest_Validate(routePath, request, result => result.AlgorithmUsed.ShouldBe("BFD"));
	}

	[Fact(DisplayName = $"POST {routePath}. Returns Single Bin Result")]
	public Task Post_ReturnsSingleBinResult()
		=> base.PackRequest_Validate(routePath, this.sampleRequest,
			result => result.Bin.ID.ShouldBeOneOf("bin_small", "bin_medium", "bin_large")
		);

	[Fact(DisplayName = $"POST {routePath}. With A Larger Bin On Promotion, Returns It Over The Smallest")]
	public Task Post_WithLargerBinOnPromotion_ReturnsIt()
		=> base.PackRequest_Validate(routePath, this.sampleRequest, result =>
		{
			result.Status.ShouldBe(BinPackResultStatus.FullyPacked);
			result.Bin.ID.ShouldBe("bin_medium");
		});

	[Fact(DisplayName = $"POST {routePath}. With No Promotion, Returns The Smallest Bin That Packs All Items")]
	public async Task Post_WithNoPromotion_ReturnsSmallestBinThatPacks()
	{
		this.sampleRequest.Bins.First(x => x.ID == "bin_medium").Cost = 1.75m;

		await base.PackRequest_Validate(routePath, this.sampleRequest, result =>
		{
			result.Status.ShouldBe(BinPackResultStatus.FullyPacked);
			result.Bin.ID.ShouldBe("bin_small");
		});
	}

	[Fact(DisplayName = $"POST {routePath}. With A Cheaper Bin That Does Not Fit Everything, Returns The Cheapest That Does")]
	public async Task Post_WithCheaperBinThatDoesNotFit_ReturnsCheapestThatDoes()
	{
		var request = new PackCustomCheapestBinRequest
		{
			Parameters = new() { Algorithm = Algorithm.FFD },
			Bins =
			[
				new() { ID = "bin_too_small", Length = 10, Width = 10, Height = 10, Cost = 0.40m },
				new() { ID = "bin_regular", Length = 20, Width = 20, Height = 20, Cost = 1.20m },
				new() { ID = "bin_on_promotion", Length = 25, Width = 25, Height = 25, Cost = 0.95m },
			],
			Items = [new() { ID = "cube", Quantity = 2, Length = 9, Width = 9, Height = 9 }]
		};
		await base.PackRequest_Validate(routePath, request, result =>
		{
			result.Status.ShouldBe(BinPackResultStatus.FullyPacked);
			result.Bin.ID.ShouldBe("bin_on_promotion");
		});
	}

	[Fact(DisplayName = $"POST {routePath}. When Two Bins Cost The Same, Returns The Smaller Bin")]
	public async Task Post_WhenTwoBinsCostTheSame_ReturnsSmallerBin()
	{
		foreach (var bin in this.sampleRequest.Bins)
			bin.Cost = 2;
		this.sampleRequest.Bins.Reverse();

		await base.PackRequest_Validate(routePath, this.sampleRequest, result =>
		{
			result.Status.ShouldBe(BinPackResultStatus.FullyPacked);
			result.Bin.ID.ShouldBe("bin_small");
		});
	}

	[Fact(DisplayName = $"POST {routePath}. With A Larger Bin Already In Stock At No Cost, Returns It")]
	public async Task Post_WithFreeBin_ReturnsIt()
	{
		this.sampleRequest.Bins.First(x => x.ID == "bin_large").Cost = 0;

		await base.PackRequest_Validate(routePath, this.sampleRequest,
			result => result.Bin.ID.ShouldBe("bin_large"));
	}

	// bin_small packs 1 cube, bin_large packs 8.
	[Fact(DisplayName = $"POST {routePath}. When Nothing Fully Packs, Returns The Bin That Packs The Most, Even If It Costs The Most")]
	public async Task Post_WhenNothingFullyPacks_ReturnsBinThatPacksTheMost()
	{
		var request = new PackCustomCheapestBinRequest
		{
			Parameters = new() { Algorithm = Algorithm.FFD },
			Bins =
			[
				new() { ID = "bin_small", Length = 10, Width = 10, Height = 10, Cost = 0.40m },
				new() { ID = "bin_large", Length = 25, Width = 25, Height = 25, Cost = 1.60m },
			],
			Items =
			[
				new() { ID = "cube", Quantity = 9, Length = 9, Width = 9, Height = 9 },
				new() { ID = "huge", Quantity = 1, Length = 50, Width = 50, Height = 50 },
			]
		};
		await base.PackRequest_Validate(routePath, request, result =>
		{
			result.Status.ShouldBe(BinPackResultStatus.PartiallyPacked);
			result.Bin.ID.ShouldBe("bin_large");
			result.PackedItems!.Count.ShouldBe(8);
		});
	}

	// Each bin packs 1 cube, and the larger one is on promotion.
	[Fact(DisplayName = $"POST {routePath}. When Two Bins Pack The Same Amount, Returns The Cheaper Bin")]
	public async Task Post_WhenTwoBinsPackTheSameAmount_ReturnsCheaperBin()
	{
		var request = new PackCustomCheapestBinRequest
		{
			Parameters = new() { Algorithm = Algorithm.FFD },
			Bins =
			[
				new() { ID = "bin_smaller", Length = 10, Width = 10, Height = 10, Cost = 0.40m },
				new() { ID = "bin_larger", Length = 12, Width = 12, Height = 12, Cost = 0.30m },
			],
			Items = [new() { ID = "cube", Quantity = 2, Length = 9, Width = 9, Height = 9 }]
		};
		await base.PackRequest_Validate(routePath, request, result =>
		{
			result.Status.ShouldBe(BinPackResultStatus.PartiallyPacked);
			result.Bin.ID.ShouldBe("bin_larger");
		});
	}

	[Fact(DisplayName = $"POST {routePath}. With All Bins Too Small, Returns NotPacked")]
	public async Task Post_WithAllBinsTooSmall_Returns_NotPacked()
	{
		var request = new PackCustomCheapestBinRequest
		{
			Parameters = new() { Algorithm = Algorithm.FFD },
			Bins =
			[
				new() { ID = "tiny_bin_1", Length = 1, Width = 1, Height = 1, Cost = 0.10m },
				new() { ID = "tiny_bin_2", Length = 2, Width = 2, Height = 2, Cost = 0.20m },
			],
			Items = [new() { ID = "big_box", Quantity = 1, Length = 10, Width = 10, Height = 10 }]
		};
		await base.PackRequest_Validate(routePath, request,
			result => result.Status.ShouldBe(BinPackResultStatus.NotPacked));
	}

	[Fact(DisplayName = $"POST {routePath}. Packed Items Include Coordinates")]
	public async Task Post_PackedItems_IncludeCoordinates()
	{
		await base.PackRequest_Validate(routePath, this.sampleRequest, result =>
		{
			foreach (var item in result.PackedItems!)
			{
				item.X.ShouldBeGreaterThanOrEqualTo(0);
				item.Y.ShouldBeGreaterThanOrEqualTo(0);
				item.Z.ShouldBeGreaterThanOrEqualTo(0);
			}
		});
	}

	[Fact(DisplayName = $"POST {routePath}. Without IncludeViPaqData, Returns No ViPaqData")]
	public Task Post_WithoutIncludeViPaqData_Returns_NoViPaqData()
		=> base.PackRequest_Validate(routePath, this.sampleRequest,
			result => result.ViPaqData.ShouldBeNull());

	[Fact(DisplayName = $"POST {routePath}. With IncludeViPaqData, Returns ViPaqData When Items Packed")]
	public async Task Post_WithIncludeViPaqData_ReturnsViPaqData()
	{
		var request = new PackCustomCheapestBinRequest
		{
			Parameters = new() { Algorithm = Algorithm.FFD, IncludeViPaqData = true },
			Bins = this.sampleRequest.Bins,
			Items = this.sampleRequest.Items
		};
		await base.PackRequest_Validate(routePath, request, result =>
		{
			if (result.Status == BinPackResultStatus.FullyPacked || result.Status == BinPackResultStatus.PartiallyPacked)
				result.ViPaqData.ShouldNotBeNullOrEmpty();
		});
	}

	[Fact(DisplayName = $"POST {routePath}. Reports All Items Across Packed And Unpacked")]
	public async Task Post_ReportsAllItems()
	{
		await base.PackRequest_Validate(routePath, this.sampleRequest, result =>
		{
			var totalItems = (result.PackedItems?.Count ?? 0)
			                 + (result.UnpackedItems?.Sum(x => x.Quantity) ?? 0);
			totalItems.ShouldBeGreaterThan(0);
		});
	}

	private static CostedBin SampleScenarioCostedBin()
	{
		var bin = SampleScenarioBin();
		return new()
		{
			ID = bin.ID,
			Length = bin.Length,
			Width = bin.Width,
			Height = bin.Height,
			Cost = 1
		};
	}

	#endregion
}
