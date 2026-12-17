using Binacle.Data;
using Binacle.Data.Helpers;
using Binacle.Lib.Data.Algorithms.Helpers;

namespace Binacle.Lib.Data.Algorithms;

internal static class ScenarioReader
{
	private sealed class ReadScenario
	{
		public string? Name { get; set; }
		public string? Bin { get; set; }
		public string? Metrics { get; set; }
		public Dictionary<string, string>? Results { get; set; }
		public string[]? Items { get; set; }
	}

	public static List<Scenario> ReadAll(string prefix)
		=> ScenarioFileReader.ReadAll<ReadScenario>(prefix).Select(Create).ToList();

	private static Scenario Create(ReadScenario read)
	{
		if (string.IsNullOrWhiteSpace(read.Name))
		{
			throw new ArgumentNullException("No name found in scenario");
		}
		if (string.IsNullOrWhiteSpace(read.Bin)
			|| string.IsNullOrWhiteSpace(read.Metrics)
			|| read.Results is null
			|| read.Items is null || read.Items.Length < 1)
		{
			throw new ArgumentNullException($"Scenario {read.Name} needs a bin, metrics, results and items");
		}

		var name = read.Name;
		return new Scenario
		{
			Name = name,
			Bin = ScenarioBin.FromCompactString(read.Bin),
			Metrics = ScenarioMetricsHelper.ParseFromCompactString(read.Metrics),
			Items = read.Items.Select(ScenarioItem.FromCompactString).ToList(),
			Results = AlgorithmMapHelper.ParseFromMap(read.Results, x => AlgorithmResult.Parse(x, name))
		};
	}
}
