namespace Binacle.Data;

public record CollectionScenario(
	string CollectionKey,
	Scenario Scenario
);

// A scenario as the source files hold it: the bin, the items, and the metrics worked out from them. No result:
// what an algorithm returns for it lives next to the slice that tests it.
public class Scenario
{
	public required string Name { get; init; }
	public required ScenarioBin Bin { get; init; }
	public required ScenarioMetrics Metrics { get; init; }
	public required List<ScenarioItem> Items { get; init; }

	public override string ToString() => Name;
}
