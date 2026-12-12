namespace Binacle.Lib.PackingEfficiency.Reporters;

// AP's fill at each support share in Algorithms.SupportShare, beside BFD: the mean per set, then every scenario.
internal sealed class SupportShareReporter : IReporter
{
	private readonly PackingBag bag;

	public SupportShareReporter(PackingBag bag)
	{
		this.bag = bag;
	}

	public ResultFile File => ResultFiles.SupportShare;

	public ReportSection[] Report()
	{
		var columns = Algorithms.SupportShare;

		var means = new TableResult(["Set", .. columns.Select(x => x.Header)]);
		foreach (var set in this.bag.Scenarios.GroupBy(x => x.Set))
			means.AddRow([set.Key, .. columns.Select(x => Format.Fixed(set.Average(s => s.Fill(x.Algorithm))))]);
		means.AddRow(["All", .. columns.Select(x => Format.Fixed(this.bag.Scenarios.Average(s => s.Fill(x.Algorithm))))]);

		var scenarios = new TableResult(["Scenario", .. columns.Select(x => x.Header)]);
		foreach (var scenario in this.bag.Scenarios)
			scenarios.AddRow([scenario.Name, .. columns.Select(x => Format.Fixed(scenario.Fill(x.Algorithm)))]);

		return
		[
			new ReportSection
			{
				Title = "Mean fill per set",
				Description = "Fill is the packed volume as a percentage of the bin. A share is how much of an item's base "
					+ "must rest on other items' tops; items on the floor always rest fully. BFD rests every item fully, "
					+ "so AP 100% is the like-for-like contest with it. AP is test-only; the API cannot run it.",
				Table = means
			},
			new ReportSection
			{
				Title = "Fill per scenario",
				Table = scenarios
			}
		];
	}
}
