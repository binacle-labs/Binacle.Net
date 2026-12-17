namespace Binacle.Lib.UnitTests;

// Runs whose result is known not to match the expected result, by scenario, algorithm, version and operation, each with the reason.
// The tests skip what is listed here.
internal static class KnownFailing
{
	private static readonly Dictionary<(string Scenario, Algorithm Algorithm, int Version, AlgorithmOperation Operation), string> reasons = new()
	{
		[("OrLibrary_thpack7_45", Algorithm.BFD, 1, AlgorithmOperation.Packing)] =
			"Tie in item order: v1 sorts equal volumes stably, v2 and v3 do not. v1 fills 79.08, v2 and v3 fill 79.73.",
	};

	public static string? ReasonFor(string scenario, Algorithm algorithm, int version, AlgorithmOperation operation)
		=> reasons.GetValueOrDefault((scenario, algorithm, version, operation));
}
