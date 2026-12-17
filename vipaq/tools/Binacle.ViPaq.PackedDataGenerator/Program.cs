using Binacle.Lib;
using Binacle.Reporting;
using BischoffSuite = Binacle.Data.Providers.BischoffSuite.DataProvider;
using CustomProblems = Binacle.Data.Providers.CustomProblems.DataProvider;
using DemoSamples = Binacle.Data.Providers.DemoSamples.DataProvider;

namespace Binacle.ViPaq.PackedDataGenerator;

// Packs the Bischoff suite, the custom problems and the demo samples with Binacle.Lib and freezes the placed
// results as committed data files under vipaq/data/packed. Takes no arguments on purpose: a run always
// regenerates every algorithm, so it cannot half-run and leave the data mixed. Output is deterministic, so a
// no-change re-run is byte-identical.
//
// The algorithm rides on the file name as a ".<algo>" suffix (orlib_thpack1.ffd.json), so the sets sit side by
// side without mixing.
internal class Program
{
	// The provider to read the problems from, and the subfolder to write placed results into.
	private static readonly SourceFamily[] Families =
	[
		new(CustomProblems.Keys, CustomProblems.ByCollection, DestinationFolder: "custom-problems"),
		new(BischoffSuite.Keys, BischoffSuite.ByCollection, DestinationFolder: "bischoff-suite"),
		new(DemoSamples.Keys, DemoSamples.ByCollection, DestinationFolder: "demo-samples"),
	];

	// Only the algorithms the API runs: AlgorithmFactory cannot create the test-only ones.
	// It maps each value to its v2 implementation, so the suffix names the family, not the version.
	private static readonly IReadOnlyList<PackedDataGenerator> Generators =
		[.. new[] { Algorithm.FFD, Algorithm.WFD, Algorithm.BFD }.Select(algorithm => new PackedDataGenerator(algorithm))];

	static async Task Main(string[] args)
	{
		var locator = RepositoryRoot.Bind();

		// Here and not per algorithm, or each algorithm would delete the files of the one before it.
		foreach (var family in Families)
		{
			PackedDataGenerator.ClearDestination(family, locator);
		}

		foreach (var generator in Generators)
		{
			var algorithm = generator.Algorithm;
			var suffix = algorithm.ToString().ToLowerInvariant();
			Console.WriteLine($"[{algorithm}] packing (.{suffix}.json)");

			var totalSamples = 0;
			var totalItems = 0;
			foreach (var family in Families)
			{
				var result = await generator.GenerateAsync(family, locator);
				totalSamples += result.Samples;
				totalItems += result.Items;
			}

			Console.WriteLine($"[{algorithm}] {totalSamples} samples, {totalItems} placed items.");
		}
	}
}
