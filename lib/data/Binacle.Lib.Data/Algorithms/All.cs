namespace Binacle.Lib.Data.Algorithms;

// Every scenario of the three sets, by name.
public static class All
{
	private static readonly Dictionary<string, Scenario> scenarios;

	static All()
	{
		scenarios = new Dictionary<string, Scenario>();
		foreach (var scenario in BischoffSuite.DataProvider.All
			         .Concat(CustomProblems.DataProvider.All)
			         .Concat(DemoSamples.DataProvider.All))
		{
			scenarios.Add(scenario.Name, scenario);
		}
	}

	public static IEnumerable<string> Names
		=> scenarios.Keys;

	// xUnit's MemberData takes one row per case, so the names come wrapped.
	public static IEnumerable<object[]> TheoryNames
		=> Names.Select(name => new object[] { name });

	// Not `All`, which is this class.
	public static IEnumerable<Scenario> Scenarios
		=> scenarios.Values;

	public static Scenario GetByName(string name)
		=> scenarios[name];
}
