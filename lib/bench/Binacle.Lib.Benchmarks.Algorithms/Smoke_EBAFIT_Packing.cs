namespace Binacle.Lib.Benchmarks.Algorithms;

[MemoryDiagnoser]
public class Smoke_EBAFIT_Packing : SmokeBase
{
	protected override AlgorithmOperation Operation
		=> AlgorithmOperation.Packing;

	[Benchmark]
	[BenchmarkOrder(10)]
	public OperationResult v1()
		=> this.Run(AlgorithmFactories.EBAFIT_v1);
}
