using System.Diagnostics;

namespace Binacle.Net.DiagnosticsModule.IntegrationTests;

// Telemetry and packing logs arrive after the response.
internal static class Wait
{
	public static async Task Until(Func<bool> condition)
	{
		var timeout = TimeSpan.FromSeconds(10);
		var stopwatch = Stopwatch.StartNew();
		while (!condition())
		{
			stopwatch.Elapsed.ShouldBeLessThan(timeout, "What the test waits for never arrived.");
			await Task.Delay(50, TestContext.Current.CancellationToken);
		}
	}
}
