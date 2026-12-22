using Binacle.Lib.Data.ResultSelection;
using Binacle.Lib.ResultSelection;
using CheapestBinData = Binacle.Lib.Data.ResultSelection.CheapestBin.DataProvider;

namespace Binacle.Lib.Benchmarks.ResultSelection;

[MemoryDiagnoser]
public class CheapestBin
{
	private Scenario? scenario;
	private List<TestCostedBin>? bins;

	[ParamsSource(typeof(CheapestBinData), nameof(CheapestBinData.Names))]
	public string? ScenarioName { get; set; }

	// The bins are built here, so the runs time the selection alone.
	[GlobalSetup]
	public void GlobalSetup()
	{
		this.scenario = CheapestBinData.GetByName(this.ScenarioName!);
		this.bins = this.scenario.Costs!
			.Select(x => new TestCostedBin { ID = x.Key, Cost = x.Value })
			.ToList();
	}

	// Deleted with v1.
	[Benchmark(Baseline = true)]
	[BenchmarkOrder(10)]
	public OperationResult v1()
		=> new CheapestBin_v1().Select(this.scenario!.Results, this.bins!);

	[Benchmark]
	[BenchmarkOrder(20)]
	public OperationResult v2()
		=> new CheapestBin_v2().Select(this.scenario!.Results, this.bins!);
}
