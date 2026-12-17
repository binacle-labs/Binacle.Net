namespace Binacle.Lib.Benchmarks.Algorithms;

public abstract class FullBase : BenchmarkBase
{
	[ParamsSource(typeof(BischoffSet), nameof(BischoffSet.Names))]
	public string? ScenarioName { get; set; }

	protected override Scenario Load()
		=> BischoffSet.GetByName(this.ScenarioName!);
}
