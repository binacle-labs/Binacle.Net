using Binacle.Data;

namespace Binacle.Data.Providers.BischoffSuite;

public static class DataProvider
{
	// "BischoffSuite/<file name>", one per file in shared/data/bischoff-suite.
	public static readonly string[] Keys = ScenarioCollectionsReader.KeysOf("BischoffSuite");

	// One file's scenarios, in file order.
	public static IEnumerable<Scenario> ByCollection(string collectionKey)
		=> ScenarioCollectionsReader.GetScenarios(collectionKey);
}
