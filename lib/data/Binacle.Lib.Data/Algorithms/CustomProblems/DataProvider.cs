namespace Binacle.Lib.Data.Algorithms.CustomProblems;

public static class DataProvider
{
	private static readonly ScenarioSet set = new("Algorithms.CustomProblems.");

	public static IEnumerable<string> Names
		=> set.Names;

	// xUnit's MemberData takes one row per case, so the names come wrapped.
	public static IEnumerable<object[]> TheoryNames
		=> Names.Select(name => new object[] { name });

	public static IEnumerable<Scenario> All
		=> set.All;

	public static Scenario GetByName(string name)
		=> set.GetByName(name);
}
