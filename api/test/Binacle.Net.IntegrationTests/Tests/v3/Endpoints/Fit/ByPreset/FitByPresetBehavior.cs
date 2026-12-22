using System.Text.Json.Nodes;
using Binacle.Net;
using Binacle.Net.IntegrationTests.v3.Abstractions;
using Binacle.Net.v3.Contracts;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using FitRequestParameters = Binacle.Net.v3.Contracts.FitRequestParameters;

namespace Binacle.Net.IntegrationTests.v3.Endpoints.Fit.ByPreset;

[Trait("Behavioral Tests", "Ensures operations behave as expected")]
public class FitByPresetBehavior :  BehaviourTestsBase
{
	private readonly IOptions<BinPresetOptions> presetOptions;
	private readonly FitByPresetRequest sampleRequest = new()
	{
		Parameters = new()
		{
			Algorithm = Algorithm.FFD
		},
		Items = new()
		{
			new (){ ID = "box_1", Quantity = 2, Length = 2, Width = 5, Height = 10 },
			new (){ ID = "box_2", Quantity = 1, Length = 12, Width = 15, Height = 10 },
			new (){ ID = "box_3", Quantity = 1, Length = 12, Width = 10, Height = 15 },
		}
	};

	private const string routePath = "/api/v3/fit/by-preset/{preset}";

	public FitByPresetBehavior(BinacleApi sut) : base(sut)
	{
		this.presetOptions = this.Sut.Services.GetRequiredService<IOptions<BinPresetOptions>>();
	}

	#region Response Statuses
	
	[Fact(DisplayName = $"POST {routePath}. With Existing Preset And Valid Request, Returns 200 OK")]
	public async Task Post_WithExistingPresetAndValidRequest_Returns200Ok()
	{
		var urlPath = routePath.Replace("{preset}", PresetKeys.Sample);
		await base.Request_Returns_200Ok(urlPath, this.sampleRequest);
	}
	
	[Fact(DisplayName = $"POST {routePath}. With Non Existing Preset, Returns 404 NotFound")]
	public async Task Post_WithNonExistingPreset_Returns_404NotFound()
	{
		var urlPath = routePath.Replace("{preset}", "non-existing-preset");
		await base.Request_Returns_404NotFound(urlPath, this.sampleRequest);
	}

	[Fact(DisplayName = $"POST {routePath}. With Zero Dimensions, Returns 422 UnprocessableContent")]
	public async Task Post_WithZeroDimensions_Returns422UnprocessableContent()
	{
		this.sampleRequest!.Items!.FirstOrDefault(x => x.ID == "box_2")!.Length = 0;
		var urlPath = routePath.Replace("{preset}", PresetKeys.Sample);
		await base.Request_Returns_422UnprocessableContent(urlPath, this.sampleRequest);
	}

	[Fact(DisplayName = $"POST {routePath}. With Same Id On Items, Returns 422 UnprocessableContent")]
	public async Task Post_WithSameId_Returns422UnprocessableContent()
	{
		var urlPath = routePath.Replace("{preset}", PresetKeys.Sample);
		foreach (var bin in this.sampleRequest!.Items!)
		{
			bin.ID = "box_1";
		}
		await base.Request_Returns_422UnprocessableContent(urlPath, this.sampleRequest);
	}

	[Fact(DisplayName = $"POST {routePath}. Without Algorithm, Returns 422 UnprocessableContent")]
	public async Task Post_WithoutAlgorithm_Returns_422UnprocessableContent()
	{
		this.sampleRequest.Parameters!.Algorithm = null;
		var urlPath = routePath.Replace("{preset}", PresetKeys.Sample);
		await base.Request_Returns_422UnprocessableContent(urlPath, this.sampleRequest);
	}

	[Fact(DisplayName = $"POST {routePath}. With Unknown Algorithm, Returns 422 UnprocessableContent")]
	public async Task Post_WithUnknownAlgorithm_Returns_422UnprocessableContent()
	{
		var urlPath = routePath.Replace("{preset}", PresetKeys.Sample);
		await base.RequestWithFieldValue_Returns_422UnprocessableContent(
			urlPath,
			this.sampleRequest,
			JsonValue.Create("invalid"),
			nameof(FitByPresetRequest.Parameters),
			nameof(FitRequestParameters.Algorithm)
		);
	}

	[Fact(DisplayName = $"POST {routePath}. With Numeric Algorithm, Returns 422 UnprocessableContent")]
	public async Task Post_WithNumericAlgorithm_Returns_422UnprocessableContent()
	{
		var urlPath = routePath.Replace("{preset}", PresetKeys.Sample);
		await base.RequestWithFieldValue_Returns_422UnprocessableContent(
			urlPath,
			this.sampleRequest,
			JsonValue.Create(1),
			nameof(FitByPresetRequest.Parameters),
			nameof(FitRequestParameters.Algorithm)
		);
	}

	[Theory(DisplayName = $"POST {routePath}. With Null List Or Null In List, Returns 400 BadRequest")]
	[InlineData(nameof(FitByPresetRequest.Items))]
	[InlineData($"{nameof(FitByPresetRequest.Items)}[1]")]
	public Task Post_WithNullListOrNullInList_Returns_400BadRequest(string field)
		=> base.RequestWithNullField_Returns_400BadRequest(
			routePath.Replace("{preset}", PresetKeys.Sample),
			this.sampleRequest,
			field
		);

	[Theory(DisplayName = $"POST {routePath}. With Null Parameters Or ID, Returns 422 UnprocessableContent")]
	[InlineData(nameof(FitByPresetRequest.Parameters))]
	[InlineData($"{nameof(FitByPresetRequest.Items)}[1].{nameof(Box.ID)}")]
	public Task Post_WithNullParametersOrID_Returns_422UnprocessableContent(string field)
		=> base.RequestWithNullField_Returns_422UnprocessableContent(
			routePath.Replace("{preset}", PresetKeys.Sample),
			this.sampleRequest,
			field
		);

	[Fact(DisplayName = $"POST {routePath}. Without Items, Returns 422 UnprocessableContent")]
	public async Task Post_WithoutItems_Returns_422UnprocessableContent()
	{
		this.sampleRequest.Items = new();
		var urlPath = routePath.Replace("{preset}", PresetKeys.Sample);
		await base.Request_Returns_422UnprocessableContent(urlPath, this.sampleRequest);
	}

	#endregion Response Statuses
	
	#region Response Data

	[Fact(DisplayName = $"POST {routePath}. With Sample Scenario, Returns Every Item In The Same Bin")]
	public async Task Post_WithSampleScenario_ReturnsEveryItemInTheSameBin()
	{
		var urlPath = routePath.Replace("{preset}", SampleScenario.PresetKey);
		var request = new FitByPresetRequest
		{
			Parameters = new() { Algorithm = Algorithm.FFD },
			Items = SampleScenarioItems()
		};

		await base.FitRequest_ValidateBasedOnParameters(urlPath, request, result =>
		{
			foreach (var binResult in result.Data)
			{
				SampleScenarioComesBackWhole(binResult);
			}
		});
	}
	
	[Fact(DisplayName = $"POST {routePath}. With Large Volume, Returns With Early Fail Total Volume Exceeded")]
	public async Task Post_WithLargeVolume_ReturnsWithEarlyFail_TotalVolumeExceeded()
	{
		var request = CreateSpecialRequest();
		request.Items!.FirstOrDefault(x => x.ID == "special_box_1")!.Quantity = 3;

		var preset = presetOptions.Value.Presets[PresetKeys.SpecialSet];
		var urlPath = routePath.Replace("{preset}", PresetKeys.SpecialSet);
		
		await base.FitRequest_ValidateBasedOnParameters(
			urlPath,
			request,
			result =>
			{
				result.Data.ShouldHaveCount(preset.Bins!.Count);
				foreach (var binFitResult in result.Data)
				{
					binFitResult.Result.ShouldBe(BinFitResultStatus.EarlyFail_TotalVolumeExceeded);
				}
			}
		);
	}

	[Fact(DisplayName = $"POST {routePath}. With Large Dimension, Returns With Early Fail Item Dimension Exceeded")]
	public async Task Post_WithLargeDimension_ReturnsWithEarlyFail_ItemDimensionExceeded()
	{
		var request = CreateSpecialRequest();
		var specialBox = request.Items!.FirstOrDefault(x => x.ID == "special_box_1")!;
		specialBox.Length = 61;
		specialBox.Width = 5;
		specialBox.Height = 5;

		var preset = presetOptions.Value.Presets[PresetKeys.SpecialSet];
		var urlPath = routePath.Replace("{preset}", PresetKeys.SpecialSet);

		await base.FitRequest_ValidateBasedOnParameters(
			urlPath,
			request,
			result =>
			{
				result.Data.ShouldHaveCount(preset.Bins!.Count);
				foreach (var binFitResult in result.Data)
				{
					binFitResult.Result.ShouldBe(BinFitResultStatus.EarlyFail_ItemDimensionExceeded);
				}
			}
		);
	}
	
	private static FitByPresetRequest CreateSpecialRequest(
		Action<FitRequestParameters>? modifyParameters = null
	)
	{
		var request = new FitByPresetRequest
		{
			Parameters = new()
			{
				Algorithm = Algorithm.FFD
			},
			Items = new()
			{
				new() { ID = "special_box_1", Quantity = 1, Length = 8, Width = 40, Height = 60 },
				new() { ID = "box_1", Quantity = 1, Length = 5, Width = 5, Height = 5 },
			}
		};
		modifyParameters?.Invoke(request.Parameters!);
		return request;
	}
	
	#endregion Response Data
}
