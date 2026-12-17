namespace Binacle.Lib.Data.Algorithms;

// One algorithm's expected results, for packing and for fitting.
public sealed record AlgorithmResult(ExpectedResult Packing, ExpectedResult Fitting)
{
	public ExpectedResult For(AlgorithmOperation operation) => operation switch
	{
		AlgorithmOperation.Packing => this.Packing,
		AlgorithmOperation.Fitting => this.Fitting,
		_ => throw new InvalidOperationException($"Unsupported algorithm operation: {operation}")
	};

	// "<packing status> <fill> <fitting status> <fill>", e.g. "PartiallyPacked 80.95 PartiallyPacked 80.95".
	internal static AlgorithmResult Parse(string compactString, string scenarioName)
	{
		var parts = compactString.Split(' ');
		if (parts.Length != 4)
		{
			throw new ArgumentException(
				$"Invalid result in scenario {scenarioName}. Value {compactString} should have format "
				+ "'PackingStatus Fill FittingStatus Fill'.");
		}

		return new AlgorithmResult(
			ExpectedResult.Parse(parts[0], parts[1], scenarioName),
			ExpectedResult.Parse(parts[2], parts[3], scenarioName)
		);
	}
}
