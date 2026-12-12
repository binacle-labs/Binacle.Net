namespace Binacle.Lib.Benchmarks.Algorithms;

[MemoryDiagnoser]
public class Sample_BFD_Fitting : SampleBase
{
	protected override AlgorithmOperation Operation
		=> AlgorithmOperation.Fitting;

	// Deleted with v1.
	[Benchmark(Baseline = true)]
	[BenchmarkOrder(10)]
	public OperationResult v1()
		=> this.Run(AlgorithmFactories.BFD_v1);

	[Benchmark]
	[BenchmarkOrder(20)]
	public OperationResult v2()
		=> this.Run(AlgorithmFactories.BFD_v2);

	[Benchmark]
	[BenchmarkOrder(30)]
	public OperationResult v3()
		=> this.Run(AlgorithmFactories.BFD_v3);
}
