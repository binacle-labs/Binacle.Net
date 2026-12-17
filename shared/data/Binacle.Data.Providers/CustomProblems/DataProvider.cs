using Binacle.Data;

namespace Binacle.Data.Providers.CustomProblems;

public static class DataProvider
{
	// "CustomProblems/<file name>", one per file in shared/data/custom-problems.
	public static readonly string[] Keys = ScenarioCollectionsReader.KeysOf("CustomProblems");

	// One file's scenarios, in file order.
	public static IEnumerable<Scenario> ByCollection(string collectionKey)
		=> ScenarioCollectionsReader.GetScenarios(collectionKey);
}
