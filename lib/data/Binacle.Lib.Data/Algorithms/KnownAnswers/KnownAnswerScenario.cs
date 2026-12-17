using Binacle.Data;

namespace Binacle.Lib.Data.Algorithms.KnownAnswers;

// A scenario plus its expected result, worked out by hand. Every algorithm must reach it.
public class KnownAnswerScenario
{
	public required string Name { get; init; }
	public required ScenarioBin Bin { get; init; }
	public required ScenarioMetrics Metrics { get; init; }
	public required List<ScenarioItem> Items { get; init; }
	public required ExpectedResult ExpectedResult { get; init; }

	public override string ToString() => Name;
}
