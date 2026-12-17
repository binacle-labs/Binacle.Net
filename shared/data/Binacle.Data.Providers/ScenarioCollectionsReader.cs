using System.Collections.ObjectModel;
using Binacle.Data.Files;

namespace Binacle.Data.Providers;

internal static class ScenarioCollectionsReader
{
	private const string ResourcePrefix = "Binacle.Data.Providers.";

	private static Dictionary<string, List<Scenario>> collections;

	public static ReadOnlyDictionary<string, List<Scenario>> Collections => collections.AsReadOnly();
	static ScenarioCollectionsReader()
	{
		collections = new Dictionary<string, List<Scenario>>(StringComparer.OrdinalIgnoreCase);

		var files = EmbeddedResourceFileProvider.ByPrefix(typeof(ScenarioCollectionsReader).Assembly, ResourcePrefix);

		foreach (var file in files)
		{
			var collectionKey = GetCollectionKey(file);
			using var stream = file.OpenRead();
			var scenarios = ScenarioReader.ReadScenarios(stream);
			collections.Add(collectionKey, scenarios);
		}
	}

	// "<Set>.<name>.json" -> "<Set>/<name>". The case is kept, so a tool can write the file back under its name.
	private static string GetCollectionKey(EmbeddedResourceFile file)
	{
		var parts = file.RelativeName.Split('.');
		if (parts.Length != 3)
		{
			throw new ArgumentException($"Resource '{file.ResourceName}' is not the expected <set>.<name>.<extension> shape.");
		}

		return $"{parts[0]}/{parts[1]}";
	}

	public static List<Scenario> GetScenarios(string collectionKey)
	{
		if (!collections.TryGetValue(collectionKey, out var scenarios))
			throw new ArgumentException($"Collection with key {collectionKey} not found.");

		return scenarios;
	}

	// Every embedded file of one set, so a new file is read with no other edit.
	public static string[] KeysOf(string set)
		=> [.. collections.Keys
			.Where(key => key.StartsWith($"{set}/", StringComparison.Ordinal))
			.Order(StringComparer.Ordinal)];
}
