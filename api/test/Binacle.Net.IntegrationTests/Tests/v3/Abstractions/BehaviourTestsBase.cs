using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Binacle.Net.v3.Contracts;

namespace Binacle.Net.IntegrationTests.v3.Abstractions;

public abstract partial class BehaviourTestsBase
{
	protected readonly BinacleApi Sut;

	public BehaviourTestsBase(BinacleApi sut)
	{
		this.Sut = sut;
	}

	protected async Task Request_Returns_200Ok<TRequest>(
		string url,
		TRequest request
	)
	{
		var response = await this.Sut.Client.PostAsJsonAsync(
			url,
			request,
			this.Sut.JsonSerializerOptions,
			TestContext.Current.CancellationToken
		);

		response.StatusCode.ShouldBe(System.Net.HttpStatusCode.OK);
	}

	protected async Task Request_Returns_422UnprocessableContent<TRequest>(
		string url,
		TRequest request)
	{
		var response = await this.Sut.Client.PostAsJsonAsync(
			url,
			request,
			this.Sut.JsonSerializerOptions,
			TestContext.Current.CancellationToken
		);

		response.StatusCode.ShouldBe(System.Net.HttpStatusCode.UnprocessableContent);
	}

	protected async Task Request_Returns_404NotFound<TRequest>(
		string url,
		TRequest request
	)
	{
		var response = await this.Sut.Client.PostAsJsonAsync(
			url,
			request,
			this.Sut.JsonSerializerOptions,
			TestContext.Current.CancellationToken
		);

		response.StatusCode.ShouldBe(System.Net.HttpStatusCode.NotFound);
	}
	
	protected async Task FitRequest_ValidateBasedOnParameters<TRequest>(
		string url,
		TRequest request,
		Action<FitResponse>? additionalValidation = null
	)
		where TRequest : class, IWithFittingParameters
	{
		var response = await this.Sut.Client.PostAsJsonAsync(
			url,
			request,
			this.Sut.JsonSerializerOptions,
			TestContext.Current.CancellationToken
		);

		response.StatusCode.ShouldBe(HttpStatusCode.OK);

		var result = await response.Content
			.ReadFromJsonAsync<FitResponse>(this.Sut.JsonSerializerOptions, TestContext.Current.CancellationToken);

		result.ShouldNotBeNull();
		result!.Data.ShouldNotBeEmpty();
		

		foreach (var binFitResult in result.Data)
		{
			binFitResult.Bin.ShouldNotBeNull();
		}

		if (additionalValidation is not null)
		{
			additionalValidation.Invoke(result);
		}
	}
	
	protected async Task PackRequest_ValidateBasedOnParameters<TRequest>(
		string url,
		TRequest request,
		Action<Binacle.Net.v3.Contracts.PackResponse>? additionalValidation = null
	) 
		where TRequest : class, IWithPackingParameters
	{
		var response = await this.Sut.Client.PostAsJsonAsync(
			url,
			request,
			this.Sut.JsonSerializerOptions,
			TestContext.Current.CancellationToken
		);

		response.StatusCode.ShouldBe(System.Net.HttpStatusCode.OK);

		var result = await response.Content.ReadFromJsonAsync<Binacle.Net.v3.Contracts.PackResponse>(
			this.Sut.JsonSerializerOptions,
			TestContext.Current.CancellationToken
		);

		result.ShouldNotBeNull();
		result!.Data.ShouldNotBeEmpty();
		foreach (var binPackResult in result.Data)
		{
			binPackResult.Bin.ShouldNotBeNull();
			if (binPackResult.Result == Binacle.Net.v3.Contracts.BinPackResultStatus.FullyPacked)
			{
				binPackResult.PackedItems.ShouldNotBeEmpty();
				binPackResult.UnpackedItems.ShouldBeNullOrEmpty();
			}
			else
			{
				binPackResult.UnpackedItems.ShouldNotBeEmpty();
			}
		}

		if (additionalValidation is not null)
		{
			additionalValidation.Invoke(result);
		}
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

	protected Task RequestWithNullField_Returns_422UnprocessableContent<TRequest>(string url, TRequest request, string field)
		=> NegativeRequest.Post_WithNullField_Returns_422UnprocessableContent(this.Sut, url, request, field);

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

	// Every item fits, in the problem's bin, and fills it. v3 fit returns no positions.
	protected static void SampleScenarioComesBackWhole(BinFitResult result)
	{
		result.Result.ShouldBe(BinFitResultStatus.AllItemsFit);
		SampleScenarioBinComesBack(result.Bin);
		(result.FittedItems?.Count ?? 0).ShouldBe(SampleScenario.ItemsCount);
		result.UnfittedItems.ShouldBeNullOrEmpty();
		result.FittedBinVolumePercentage.ShouldBe(100m);
	}

	// Every item is packed, in the problem's bin, and fills it, stacked from the floor.
	protected static void SampleScenarioComesBackWhole(BinPackResult result)
	{
		result.Result.ShouldBe(BinPackResultStatus.FullyPacked);
		SampleScenarioBinComesBack(result.Bin);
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

	private static void SampleScenarioBinComesBack(Bin bin)
	{
		bin.ID.ShouldBe(SampleScenario.BinId);
		bin.Length.ShouldBe(SampleScenario.Length);
		bin.Width.ShouldBe(SampleScenario.Width);
		bin.Height.ShouldBe(SampleScenario.Height);
	}
}
