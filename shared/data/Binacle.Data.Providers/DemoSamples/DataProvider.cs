using Binacle.Data;

namespace Binacle.Data.Providers.DemoSamples;

public static class DataProvider
{
	// "DemoSamples/<file name>", one per file in shared/data/demo-samples.
	public static readonly string[] Keys = ScenarioCollectionsReader.KeysOf("DemoSamples");

	// One file's scenarios, in file order.
	public static IEnumerable<Scenario> ByCollection(string collectionKey)
		=> ScenarioCollectionsReader.GetScenarios(collectionKey);
}
