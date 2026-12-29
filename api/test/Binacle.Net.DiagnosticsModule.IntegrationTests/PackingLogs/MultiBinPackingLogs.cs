using System.Net;
using System.Net.Http.Json;
using Binacle.Net.DiagnosticsModule.Logs.Models;

namespace Binacle.Net.DiagnosticsModule.IntegrationTests.PackingLogs;

// A request still answers 200 when its log entry is lost, so only the file shows it.
[Trait("Behavioral Tests", "Ensures every multi-bin route logs its request")]
public class MultiBinPackingLogs
{
	private readonly BinacleApi sut;

	public MultiBinPackingLogs(BinacleApi sut)
	{
		this.sut = sut;
	}

	// Every bin holds the items. bin_small is the smallest, bin_medium the cheapest.
	private static object SampleRequest(string itemId) => new
	{
		Parameters = new { Algorithm = "Best" },
		Bins = new[]
		{
			new { ID = "bin_small", Length = 10, Width = 40, Height = 60, Cost = 1.20m },
			new { ID = "bin_medium", Length = 20, Width = 40, Height = 60, Cost = 0.95m },
			new { ID = "bin_large", Length = 30, Width = 40, Height = 60, Cost = 2.50m },
		},
		Items = new[]
		{
			new { ID = itemId, Quantity = 2, Length = 2, Width = 5, Height = 10 },
		}
	};

	[Theory]
	[InlineData("/api/v4/fit/compare-bins", new[] { "bin_small", "bin_medium", "bin_large" })]
	[InlineData("/api/v4/fit/smallest-bin", new[] { "bin_small" })]
	[InlineData("/api/v4/pack/compare-bins", new[] { "bin_small", "bin_medium", "bin_large" })]
	[InlineData("/api/v4/pack/smallest-bin", new[] { "bin_small" })]
	[InlineData("/api/v4/pack/best-bin", new[] { "bin_small" })]
	[InlineData("/api/v4/pack/cheapest-bin", new[] { "bin_medium" })]
	public async Task A_multi_bin_request_is_logged(string route, string[] expectedResults)
	{
		// Every test writes to the same file, so the id finds this request's entry.
		var itemId = $"box_{Guid.NewGuid():N}";

		var response = await this.sut.Client.PostAsJsonAsync(
			route,
			SampleRequest(itemId),
			TestContext.Current.CancellationToken
		);
		response.StatusCode.ShouldBe(HttpStatusCode.OK);

		var entry = await this.WaitForEntry(itemId);

		entry.Bins.Keys.ShouldBe(["bin_small", "bin_medium", "bin_large"], ignoreOrder: true);
		entry.Items.Keys.ShouldBe([itemId]);
		entry.Results.Keys.ShouldBe(expectedResults, ignoreOrder: true);
	}

	private async Task<PackingLogEntry> WaitForEntry(string itemId)
	{
		PackingLogEntry? entry = null;
		await Wait.Until(() =>
		{
			entry = this.sut.PackingLogs.Snapshot().FirstOrDefault(log => log.Items.ContainsKey(itemId));
			return entry is not null;
		});
		return entry!;
	}
}
