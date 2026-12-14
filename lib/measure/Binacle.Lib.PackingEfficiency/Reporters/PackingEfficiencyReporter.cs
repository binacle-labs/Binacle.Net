namespace Binacle.Lib.PackingEfficiency.Reporters;

// One row per scenario: the fill of each algorithm in Algorithms.PackingEfficiency, which won, and by how much.
internal sealed class PackingEfficiencyReporter : IReporter
{
	private readonly PackingBag bag;

	public PackingEfficiencyReporter(PackingBag bag)
	{
		this.bag = bag;
	}

	public ResultFile File => ResultFiles.PackingEfficiency;

	public ReportSection[] Report()
	{
		var columns = Algorithms.PackingEfficiency;
		var table = new TableResult(
			["Scenario", "Types", "Items", "Ceiling %", .. columns.Select(x => x.Family), "Best", "Margin"]
		);
		foreach (var scenario in this.bag.Scenarios)
		{
			var win = Wins.Of(scenario);
			table.AddRow(
			[
				scenario.Name,
				scenario.Types.ToString(),
				scenario.Items.ToString(),
				Format.Fixed(scenario.Ceiling),
				.. columns.Select(x => Format.Fixed(scenario.Fill(x))),
				string.Join(", ", win.Best),
				Format.Fixed(win.Margin)
			]);
		}

		return
		[
			new ReportSection
			{
				Title = "Fill per scenario",
				Description = "Fill is the packed volume as a percentage of the bin. Best lists every algorithm that "
					+ "reached the top fill; Margin is how far the top fill is ahead of the next lower fill, in points, "
					+ "and 0 when all tie. AP, EPFFD, EPBFD and EBAFIT are test-only; the API cannot run them. "
					+ "EBAFIT lets an item stand over air; the others rest every item on something.",
				Table = table
			}
		];
	}
}
