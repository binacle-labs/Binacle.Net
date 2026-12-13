namespace Binacle.Lib.Benchmarks.Algorithms;

[MemoryDiagnoser]
public class Sample_EPFFD_Packing : SampleBase
{
	protected override AlgorithmOperation Operation
		=> AlgorithmOperation.Packing;

	[Benchmark]
	[BenchmarkOrder(10)]
	public OperationResult v1()
		=> this.Run(AlgorithmFactories.EPFFD_v1);
}
