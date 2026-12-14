namespace Binacle.Lib.Benchmarks.Algorithms;

[MemoryDiagnoser]
public class Full_EBAFIT_Packing : FullBase
{
	protected override AlgorithmOperation Operation
		=> AlgorithmOperation.Packing;

	[Benchmark]
	[BenchmarkOrder(10)]
	public OperationResult v1()
		=> this.Run(AlgorithmFactories.EBAFIT_v1);
}
