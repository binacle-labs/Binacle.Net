using Microsoft.Extensions.Logging;
using BischoffSuite = Binacle.Lib.Data.Algorithms.BischoffSuite.DataProvider;

namespace Binacle.Lib.PackingEfficiency;

// Packs every Bischoff suite scenario with every algorithm version, once.
internal sealed class PackingRunner : IRunner
{
	private readonly PackingBag bag;
	private readonly ILogger<PackingRunner> logger;

	public PackingRunner(PackingBag bag, ILogger<PackingRunner> logger)
	{
		this.bag = bag;
		this.logger = logger;
	}

	public void Run()
	{
		foreach (var collection in BischoffSuite.All.GroupBy(x => SetLabel(x.Name)))
		{
			var set = collection.Key;
			foreach (var scenario in collection)
			{
				var fills = new Dictionary<string, decimal>();
				foreach (var measured in Algorithms.All)
				{
					var algorithm = measured.Create(scenario.Bin, scenario.Items);
					var result = algorithm.Execute(new TestOperationParameters { Operation = AlgorithmOperation.Packing });
					fills[measured.Key] = result.PackedBinVolumePercentage;
				}

				var packed = new PackedScenario(
					Set: set,
					Types: scenario.Items.Count,
					Name: scenario.Name,
					Items: scenario.Metrics.ItemsCount,
					Ceiling: scenario.Metrics.Percentage,
					Fills: fills
				);
				this.bag.Scenarios.Add(packed);
			}

			this.logger.LogInformation("Packed {Set}", set);
		}
	}

	// "OrLibrary_thpack3_12" -> "BR3"
	private static string SetLabel(string scenarioName)
		=> $"BR{scenarioName[scenarioName.IndexOf("thpack", StringComparison.Ordinal) + "thpack".Length]}";
}
