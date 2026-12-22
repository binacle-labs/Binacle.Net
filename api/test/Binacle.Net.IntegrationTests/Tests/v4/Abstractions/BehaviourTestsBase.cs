using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Binacle.Net.v4.Contracts;
using Binacle.Net.v4.Contracts.Fit;
using Binacle.Net.v4.Contracts.Pack;

namespace Binacle.Net.IntegrationTests.v4.Abstractions;

public abstract partial class BehaviourTestsBase
{
	protected readonly BinacleApi Sut;

	protected BehaviourTestsBase(BinacleApi sut)
	{
		this.Sut = sut;
	}

	protected async Task Request_Returns_200Ok<TRequest>(string url, TRequest request)
	{
		var response = await this.Sut.Client.PostAsJsonAsync(
			url,
			request,
			this.Sut.JsonSerializerOptions,
			TestContext.Current.CancellationToken
		);
		response.StatusCode.ShouldBe(HttpStatusCode.OK);
	}

	protected async Task Request_Returns_422UnprocessableContent<TRequest>(string url, TRequest request)
	{
		var response = await this.Sut.Client.PostAsJsonAsync(
			url,
			request,
			this.Sut.JsonSerializerOptions,
			TestContext.Current.CancellationToken
		);
		response.StatusCode.ShouldBe(HttpStatusCode.UnprocessableContent);
	}

	protected async Task Request_Returns_404NotFound<TRequest>(string url, TRequest request)
	{
		var response = await this.Sut.Client.PostAsJsonAsync(
			url,
			request,
			this.Sut.JsonSerializerOptions,
			TestContext.Current.CancellationToken
		);
		response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
	}

	protected async Task FitRequest_Validate<TRequest>(
		string url,
		TRequest request,
		Action<FitBinResponse>? additionalValidation = null
	)
	{
		var response = await this.Sut.Client.PostAsJsonAsync(
			url,
			request,
			this.Sut.JsonSerializerOptions,
			TestContext.Current.CancellationToken
		);

		response.StatusCode.ShouldBe(HttpStatusCode.OK);

		var result = await response.Content.ReadFromJsonAsync<FitBinResponse>(
			this.Sut.JsonSerializerOptions,
			TestContext.Current.CancellationToken
		);

		result.ShouldNotBeNull();
		result!.Bin.ShouldNotBeNull();
		result.AlgorithmUsed.ShouldNotBeNullOrEmpty();
		result.PackedItems.ShouldNotBeNull();
		result.UnpackedItems.ShouldNotBeNull();

		additionalValidation?.Invoke(result);
	}

	protected async Task PackRequest_Validate<TRequest>(
		string url,
		TRequest request,
		Action<PackBinResponse>? additionalValidation = null
	)
	{
		var response = await this.Sut.Client.PostAsJsonAsync(
			url,
			request,
			this.Sut.JsonSerializerOptions,
			TestContext.Current.CancellationToken
		);

		response.StatusCode.ShouldBe(HttpStatusCode.OK);

		var result = await response.Content.ReadFromJsonAsync<PackBinResponse>(
			this.Sut.JsonSerializerOptions,
			TestContext.Current.CancellationToken
		);

		result.ShouldNotBeNull();
		result!.Bin.ShouldNotBeNull();
		result.AlgorithmUsed.ShouldNotBeNullOrEmpty();

		if (result.Status == BinPackResultStatus.FullyPacked)
		{
			result.PackedItems.ShouldNotBeEmpty();
			result.UnpackedItems.ShouldBeNullOrEmpty();
		}
		else
		{
			result.UnpackedItems.ShouldNotBeEmpty();
		}

		additionalValidation?.Invoke(result);
	}

	protected async Task FitCompareRequest_Validate<TRequest>(
		string url,
		TRequest request,
		Action<FitCompareResponse>? additionalValidation = null
	)
	{
		var response = await this.Sut.Client.PostAsJsonAsync(
			url,
			request,
			this.Sut.JsonSerializerOptions,
			TestContext.Current.CancellationToken
		);

		response.StatusCode.ShouldBe(HttpStatusCode.OK);

		var result = await response.Content.ReadFromJsonAsync<FitCompareResponse>(
			this.Sut.JsonSerializerOptions,
			TestContext.Current.CancellationToken
		);

		result.ShouldNotBeNull();
		result!.Results.ShouldNotBeEmpty();

		foreach (var binResult in result.Results)
		{
			binResult.Bin.ShouldNotBeNull();
			binResult.AlgorithmUsed.ShouldNotBeNullOrEmpty();
			binResult.PackedItems.ShouldNotBeNull();
			binResult.UnpackedItems.ShouldNotBeNull();
		}

		additionalValidation?.Invoke(result);
	}

	protected async Task PackCompareRequest_Validate<TRequest>(
		string url,
		TRequest request,
		Action<PackCompareResponse>? additionalValidation = null
	)
	{
		var response = await this.Sut.Client.PostAsJsonAsync(
			url,
			request,
			this.Sut.JsonSerializerOptions,
			TestContext.Current.CancellationToken
		);

		response.StatusCode.ShouldBe(HttpStatusCode.OK);

		var result = await response.Content.ReadFromJsonAsync<PackCompareResponse>(
			this.Sut.JsonSerializerOptions,
			TestContext.Current.CancellationToken
		);

		result.ShouldNotBeNull();
		result!.Results.ShouldNotBeEmpty();

		foreach (var binResult in result.Results)
		{
			binResult.Bin.ShouldNotBeNull();
			binResult.AlgorithmUsed.ShouldNotBeNullOrEmpty();
		}

		additionalValidation?.Invoke(result);
	}
	protected Task RequestWithFieldValue_Returns_422UnprocessableContent<TRequest>(
		string url,
		TRequest request,
		JsonNode? value,
		params string[] propertyPath
	)
	{
		return NegativeRequest.Post_WithFieldValue_Returns_422UnprocessableContent(
			this.Sut,
			url,
			request,
			value,
			propertyPath
		);
	}

	protected Task RequestWithNullField_Returns_400BadRequest<TRequest>(string url, TRequest request, string field)
		=> NegativeRequest.Post_WithNullField_Returns_400BadRequest(this.Sut, url, request, field);

	protected static Bin SampleScenarioBin()
		=> new()
		{
			ID = SampleScenario.BinId,
			Length = SampleScenario.Length,
			Width = SampleScenario.Width,
			Height = SampleScenario.Height
		};

	protected static List<Box> SampleScenarioItems()
		=> SampleScenario.Slabs.Select(x => new Box
		{
			ID = x.ID,
			Quantity = x.Quantity,
			Length = SampleScenario.Length,
			Width = SampleScenario.Width,
			Height = x.Height
		}).ToList();

	protected static void SampleScenarioComesBackWhole(FitBinResponse result)
	{
		result.Status.ShouldBe(BinFitResultStatus.Fits);
		SampleScenarioComesBackWhole((BinResponseBase)result);
	}

	protected static void SampleScenarioComesBackWhole(PackBinResponse result)
	{
		result.Status.ShouldBe(BinPackResultStatus.FullyPacked);
		SampleScenarioComesBackWhole((BinResponseBase)result);
	}

	// Every item is placed, in the problem's bin, and fills it, stacked from the floor.
	private static void SampleScenarioComesBackWhole(BinResponseBase result)
	{
		result.Bin.ID.ShouldBe(SampleScenario.BinId);
		result.Bin.Length.ShouldBe(SampleScenario.Length);
		result.Bin.Width.ShouldBe(SampleScenario.Width);
		result.Bin.Height.ShouldBe(SampleScenario.Height);

		result.PackedItems.ShouldNotBeNull();
		result.PackedItems.Count.ShouldBe(SampleScenario.ItemsCount);
		result.UnpackedItems.ShouldBeNullOrEmpty();
		result.PackedBinVolumePercentage.ShouldBe(100m);

		var top = 0;
		foreach (var item in result.PackedItems.OrderBy(x => x.Z))
		{
			item.X.ShouldBe(0);
			item.Y.ShouldBe(0);
			item.Z.ShouldBe(top);
			top += item.Height;
		}
		top.ShouldBe(SampleScenario.Height);
	}
}
