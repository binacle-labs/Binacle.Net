using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using Binacle.Data;
using Binacle.Lib.Abstractions.Algorithms;
using Binacle.Reporting;
using LibModels = Binacle.Lib.Models;

namespace Binacle.Lib.DataGenerator;

// Runs one source family with every algorithm, packing and fitting, and writes each problem whole plus its
// Results into a subfolder of lib/data, under the source file's name.
//
// Each algorithm runs at the one version GeneratorAlgorithmFactory builds.
internal sealed class DataGenerator
{
	// The source files' own settings, so a written problem reads exactly like its source.
	private static readonly JsonSerializerOptions WriteOptions = new()
	{
		WriteIndented = true,
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
	};

	private static readonly string[] OutputRoot = ["lib", "data"];

	private readonly GeneratorAlgorithmFactory factory = new();

	public async Task<int> GenerateAsync(SourceFamily family, RepositoryRootLocator locator)
	{
		var destinationDir = locator.Find([.. OutputRoot, family.DestinationFolder]);
		ClearJsonFiles(destinationDir);

		var total = 0;
		foreach (var key in family.Keys)
		{
			// "<Set>/<file name>" -> "<file name>.json"
			var file = $"{key[(key.IndexOf('/') + 1)..]}.json";
			var dataScenarios = family.Read(key).Select(this.ToDataScenario).ToList();

			await File.WriteAllTextAsync(
				Path.Combine(destinationDir, file), JsonSerializer.Serialize(dataScenarios, WriteOptions) + "\n");

			total += dataScenarios.Count;
			Console.WriteLine($"  {family.DestinationFolder}/{file}: {dataScenarios.Count} scenarios");
		}

		return total;
	}

	// Ordinal, so the order is the same on every OS.
	internal static string[] JsonFileNames(string directory)
		=> [.. Directory.GetFiles(directory, "*.json")
			.Select(path => Path.GetFileName(path))
			.Order(StringComparer.Ordinal)];

	// Only the .json: the folder keeps its README. A deleted source leaves no output behind.
	internal static void ClearJsonFiles(string directory)
	{
		Directory.CreateDirectory(directory);
		foreach (var path in Directory.GetFiles(directory, "*.json"))
		{
			File.Delete(path);
		}
	}

	private DataScenario ToDataScenario(Scenario scenario)
	{
		var bin = new LibModels.Bin("bin", scenario.Bin.Length, scenario.Bin.Width, scenario.Bin.Height);

		var items = new List<LibModels.Item>();
		var index = 0;
		foreach (var itemType in scenario.Items)
		{
			items.Add(
				new LibModels.Item(
					$"item-{index++}",
					itemType.Length,
					itemType.Width,
					itemType.Height,
					itemType.Quantity
				)
			);
		}

		// Every enum value; the factory throws for one it cannot build, so the run stops.
		var results = Enum.GetValues<Algorithm>().ToDictionary(
			algorithm => algorithm.ToString(),
			algorithm => $"{this.Run(algorithm, bin, items, AlgorithmOperation.Packing)} " +
				$"{this.Run(algorithm, bin, items, AlgorithmOperation.Fitting)}");

		// The reader keeps each compact string as the ID, so the problem is written as its source reads.
		return new DataScenario
		{
			Name = scenario.Name,
			Bin = scenario.Bin.ID,
			Metrics = FormatMetrics(scenario.Metrics),
			Results = results,
			Items = [.. scenario.Items.Select(x => x.ID)],
		};
	}

	// decimal keeps its scale, so "5" and "80.95" come back as written.
	private static string FormatMetrics(ScenarioMetrics metrics)
		=> string.Create(CultureInfo.InvariantCulture,
			$"{metrics.ItemsVolume} {metrics.BinVolume} {metrics.ItemsCount} {metrics.Percentage}");

	// "<Status>[-<EarlyExitReason>] <fill>", the status spelling the scenario files use.
	private string Run(Algorithm algorithm, LibModels.Bin bin, List<LibModels.Item> items, AlgorithmOperation operation)
	{
		var result = this.factory.Create(algorithm, bin, items).Execute(new OperationParameters(operation));
		var status = result.EarlyExitReason == EarlyExitReason.None
			? result.Status.ToString()
			: $"{result.Status}-{result.EarlyExitReason}";
		var fill = result.PackedBinVolumePercentage.ToString("F2", CultureInfo.InvariantCulture);
		return $"{status} {fill}";
	}
}
