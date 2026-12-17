using Binacle.Data;

namespace Binacle.Lib.Data.Algorithms;

// A scenario plus what each algorithm returned for it, at the one version the data generator runs.
public sealed class Scenario
{
	public required string Name { get; init; }
	public required ScenarioBin Bin { get; init; }
	public required ScenarioMetrics Metrics { get; init; }
	public required List<ScenarioItem> Items { get; init; }
	public required IReadOnlyDictionary<Algorithm, AlgorithmResult> Results { get; init; }

	public ExpectedResult ResultFor(Algorithm algorithm, AlgorithmOperation operation)
	{
		if (!this.Results.TryGetValue(algorithm, out var result))
		{
			throw new InvalidOperationException(
				$"No result for {algorithm} in scenario {this.Name}. It names {string.Join(", ", this.Results.Keys)}.");
		}

		return result.For(operation);
	}

	public override string ToString() => Name;
}
