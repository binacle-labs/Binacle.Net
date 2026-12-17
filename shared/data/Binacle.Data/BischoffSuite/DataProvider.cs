namespace Binacle.Data.BischoffSuite;

public static class DataProvider
{
	// "BischoffSuite/<file name>", one per file in shared/data/bischoff-suite.
	public static readonly string[] Keys = ScenarioCollectionsReader.KeysOf("BischoffSuite");

	private static readonly Dictionary<string, Scenario> scenarios;
	private static readonly List<ScenarioBin> distinctBins;

	static DataProvider()
	{
		var collections = new MultipleScenarioCollectionsReader(Keys);
		scenarios = new Dictionary<string, Scenario>();
		foreach (var collectionScenario in collections)
		{
			var scenario = collectionScenario.Scenario;
			scenarios.Add(scenario.Name, scenario);
		}

		distinctBins = scenarios.Values
			.Select(x => x.Bin)
			.DistinctBy(x => x.ID)
			.ToList();
	}

	public static IEnumerable<string> Names
		=> scenarios.Keys;

	// xUnit's MemberData takes one row per case, so the names come wrapped.
	public static IEnumerable<object[]> TheoryNames
		=> Names.Select(name => new object[] { name });

	public static IEnumerable<Scenario> All
		=> scenarios.Values;

	public static Scenario GetByName(string name)
		=> scenarios[name];

	// One file's scenarios, in file order.
	public static IEnumerable<Scenario> ByCollection(string collectionKey)
		=> ScenarioCollectionsReader.GetScenarios(collectionKey);

	// The bins these scenarios run against, one entry per ID. The API test host registers exactly this set as the
	// `biscoff-suite` preset. See the note on CustomProblems.DataProvider.GetDistinctBins.
	public static IReadOnlyList<ScenarioBin> GetDistinctBins()
		=> distinctBins;
}
