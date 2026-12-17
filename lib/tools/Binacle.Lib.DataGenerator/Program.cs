using Binacle.Reporting;
using BischoffSuite = Binacle.Data.Providers.BischoffSuite.DataProvider;
using CustomProblems = Binacle.Data.Providers.CustomProblems.DataProvider;
using DemoSamples = Binacle.Data.Providers.DemoSamples.DataProvider;

namespace Binacle.Lib.DataGenerator;

// Runs the Bischoff suite, the custom problems and the demo samples with every algorithm and writes each problem
// whole, plus what each algorithm returned, as committed data under lib/data. Also copies the known-answers
// source there. Takes no arguments, and output is deterministic, so a no-change re-run is byte-identical.
internal class Program
{
	// The provider to read the problems from, and the lib/data subfolder to write into.
	private static readonly SourceFamily[] Families =
	[
		new(CustomProblems.Keys, CustomProblems.ByCollection, DestinationFolder: "custom-problems"),
		new(BischoffSuite.Keys, BischoffSuite.ByCollection, DestinationFolder: "bischoff-suite"),
		new(DemoSamples.Keys, DemoSamples.ByCollection, DestinationFolder: "demo-samples"),
	];

	static async Task Main(string[] args)
	{
		var locator = RepositoryRoot.Bind();
		var generator = new DataGenerator();

		foreach (var family in Families)
		{
			var total = await generator.GenerateAsync(family, locator);
			Console.WriteLine($"[{family.DestinationFolder}] {total} scenarios written.");
		}

		// Known answers carry their result in the source, worked out by hand, so they are copied, not run or read.
		var knownAnswersSource = locator.Find("shared", "data", "known-answers");
		var knownAnswersTarget = locator.Find("lib", "data", "known-answers");
		DataGenerator.ClearJsonFiles(knownAnswersTarget);
		var knownAnswerFiles = DataGenerator.JsonFileNames(knownAnswersSource);
		foreach (var file in knownAnswerFiles)
		{
			File.Copy(Path.Combine(knownAnswersSource, file), Path.Combine(knownAnswersTarget, file));
		}
		Console.WriteLine($"[known-answers] {knownAnswerFiles.Length} files copied.");
	}
}
