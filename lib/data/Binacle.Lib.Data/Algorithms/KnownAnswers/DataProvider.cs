namespace Binacle.Lib.Data.Algorithms.KnownAnswers;

public static class DataProvider
{
	private static readonly Dictionary<string, KnownAnswerScenario> scenarios;

	static DataProvider()
	{
		scenarios = new Dictionary<string, KnownAnswerScenario>();
		foreach (var scenario in KnownAnswersReader.ReadAll())
		{
			scenarios.Add(scenario.Name, scenario);
		}
	}

	public static IEnumerable<string> Names
		=> scenarios.Keys;

	// xUnit's MemberData takes one row per case, so the names come wrapped.
	public static IEnumerable<object[]> TheoryNames
		=> Names.Select(name => new object[] { name });

	public static IEnumerable<KnownAnswerScenario> All
		=> scenarios.Values;

	public static KnownAnswerScenario GetByName(string name)
		=> scenarios[name];
}
