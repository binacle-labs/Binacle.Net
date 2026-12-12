namespace Binacle.Lib.PackingEfficiency.Reporters;

// Which algorithms reached the top fill on a scenario, and the gap to the next fill. When all tie there is no
// next fill, so the margin is zero.
internal sealed record Wins(string[] Best, decimal Margin)
{
	public static Wins Of(PackedScenario scenario)
	{
		var fills = Algorithms.PackingEfficiency
			.Select(x => (x.Family, Fill: scenario.Fill(x)))
			.ToArray();
		var top = fills.Max(x => x.Fill);
		var best = fills.Where(x => x.Fill == top).Select(x => x.Family).ToArray();
		var runnersUp = fills.Where(x => x.Fill < top).Select(x => x.Fill).ToArray();
		var margin = runnersUp.Length == 0 ? 0m : top - runnersUp.Max();
		return new Wins(best, margin);
	}
}
