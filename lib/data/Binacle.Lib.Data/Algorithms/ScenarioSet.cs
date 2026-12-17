namespace Binacle.Lib.Data.Algorithms;

// One set's scenarios by name, read from the files under its prefix.
internal sealed class ScenarioSet
{
	private readonly Dictionary<string, Scenario> scenarios;

	public ScenarioSet(string prefix)
	{
		this.scenarios = new Dictionary<string, Scenario>();
		foreach (var scenario in ScenarioReader.ReadAll(prefix))
		{
			this.scenarios.Add(scenario.Name, scenario);
		}
	}

	public IEnumerable<string> Names
		=> this.scenarios.Keys;

	public IEnumerable<Scenario> All
		=> this.scenarios.Values;

	public Scenario GetByName(string name)
		=> this.scenarios[name];
}
