using System.Text.Json;
using Binacle.Data.Files;

namespace Binacle.Lib.Data.Algorithms;

// Reads every embedded file under a prefix as a JSON array of rows. There is no key list: every file is read.
internal static class ScenarioFileReader
{
	public static List<TRow> ReadAll<TRow>(string prefix)
	{
		var files = EmbeddedResourceFileProvider.ByPrefix(typeof(ScenarioFileReader).Assembly, prefix);
		// A wrong LogicalName in the csproj would otherwise give an empty set and every test would pass.
		if (files.Count == 0)
		{
			throw new InvalidOperationException($"No embedded files start with '{prefix}'.");
		}

		var rows = new List<TRow>();
		foreach (var file in files)
		{
			using var stream = file.OpenRead();
			rows.AddRange(JsonSerializer.Deserialize<List<TRow>>(stream) ?? []);
		}

		return rows;
	}
}
