namespace Binacle.Lib.Benchmarks.Algorithms;

[MemoryDiagnoser]
public class Full_EPBFD_Fitting : FullBase
{
	protected override AlgorithmOperation Operation
		=> AlgorithmOperation.Fitting;

	[Benchmark]
	[BenchmarkOrder(10)]
	public OperationResult v1()
		=> this.Run(AlgorithmFactories.EPBFD_v1);
}
