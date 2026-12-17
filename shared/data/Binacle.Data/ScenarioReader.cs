using System.Text.Json;
using Binacle.Data.Helpers;

namespace Binacle.Data;

internal static class ScenarioReader
{
	private class ReadScenario
	{
		public string? Name { get; set; }
		public string? Bin { get; set; }
		public string? Metrics { get; set; }
		public string[]? Items { get; set; }
	}

	public static List<Scenario> ReadScenarios(Stream stream)
	{
		using var sr = new StreamReader(stream);
		var readScenarios = JsonSerializer.Deserialize<List<ReadScenario>>(sr.ReadToEnd()) ?? [];

		return readScenarios.Select(Create).ToList();
	}

	private static Scenario Create(ReadScenario read)
	{
		if (string.IsNullOrWhiteSpace(read.Name))
		{
			throw new ArgumentNullException("No name found in scenario");
		}
		if (string.IsNullOrWhiteSpace(read.Bin)
			|| string.IsNullOrWhiteSpace(read.Metrics)
			|| read.Items is null || read.Items.Length < 1)
		{
			throw new ArgumentNullException($"Scenario {read.Name} needs a bin, metrics and items");
		}

		return new Scenario
		{
			Name = read.Name,
			Bin = ScenarioBin.FromCompactString(read.Bin),
			Metrics = ScenarioMetricsHelper.ParseFromCompactString(read.Metrics),
			Items = read.Items.Select(ScenarioItem.FromCompactString).ToList()
		};
	}
}
