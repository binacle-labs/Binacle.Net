using Binacle.Data;
using Binacle.Data.Helpers;

namespace Binacle.Lib.Data.Algorithms.KnownAnswers;

internal static class KnownAnswersReader
{
	private const string ResourcePrefix = "Algorithms.KnownAnswers.";

	private sealed class ReadScenario
	{
		public string? Name { get; set; }
		public string? Bin { get; set; }
		public string? Metrics { get; set; }
		public string? ExpectedResult { get; set; }
		public string[]? Items { get; set; }
	}

	public static List<KnownAnswerScenario> ReadAll()
		=> ScenarioFileReader.ReadAll<ReadScenario>(ResourcePrefix).Select(Create).ToList();

	private static KnownAnswerScenario Create(ReadScenario read)
	{
		if (string.IsNullOrWhiteSpace(read.Name))
		{
			throw new ArgumentNullException("No name found in scenario");
		}
		if (string.IsNullOrWhiteSpace(read.Bin)
			|| string.IsNullOrWhiteSpace(read.Metrics)
			|| string.IsNullOrWhiteSpace(read.ExpectedResult)
			|| read.Items is null || read.Items.Length < 1)
		{
			throw new ArgumentNullException($"Scenario {read.Name} needs a bin, metrics, ExpectedResult and items");
		}

		// "<PackingStatus> <fill>"
		var result = read.ExpectedResult.Split(' ');
		if (result.Length != 2)
		{
			throw new ArgumentException($"Invalid ExpectedResult in scenario {read.Name}. Value {read.ExpectedResult} should have format 'PackingStatus Fill'.");
		}

		return new KnownAnswerScenario
		{
			Name = read.Name,
			Bin = ScenarioBin.FromCompactString(read.Bin),
			Metrics = ScenarioMetricsHelper.ParseFromCompactString(read.Metrics),
			Items = read.Items.Select(ScenarioItem.FromCompactString).ToList(),
			ExpectedResult = ExpectedResult.Parse(result[0], result[1], read.Name)
		};
	}
}
