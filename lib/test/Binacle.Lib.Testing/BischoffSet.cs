using BischoffSuite = Binacle.Lib.Data.Algorithms.BischoffSuite.DataProvider;

namespace Binacle.Lib.Testing;

// The Bischoff suite from lib/data, as plain problems so it mixes with the generated ones.
public static class BischoffSet
{
	public static IEnumerable<string> Names
		=> BischoffSuite.Names;

	public static Scenario GetByName(string name)
	{
		var scenario = BischoffSuite.GetByName(name);
		return new Scenario
		{
			Name = scenario.Name,
			Bin = scenario.Bin,
			Metrics = scenario.Metrics,
			Items = scenario.Items,
		};
	}
}
