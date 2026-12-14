using Binacle.Lib.Abstractions.Algorithms;

namespace Binacle.Lib.Testing;

public static class AlgorithmFactories
{
	public static TestAlgorithmFactory<IPackingAlgorithm> FFD_v1 = (bin, items)
		=> new Binacle.Lib.Algorithms.FirstFitDecreasing_v1<ScenarioBin, ScenarioItem>(bin, items);

	public static TestAlgorithmFactory<IPackingAlgorithm> FFD_v2 = (bin, items)
		=> new Binacle.Lib.Algorithms.FirstFitDecreasing_v2<ScenarioBin, ScenarioItem>(bin, items);

	public static TestAlgorithmFactory<IPackingAlgorithm> WFD_v1 = (bin, items)
		=> new Binacle.Lib.Algorithms.WorstFitDecreasing_v1<ScenarioBin, ScenarioItem>(bin, items);
	
	public static TestAlgorithmFactory<IPackingAlgorithm> WFD_v2 = (bin, items)
		=> new Binacle.Lib.Algorithms.WorstFitDecreasing_v2<ScenarioBin, ScenarioItem>(bin, items);

	public static TestAlgorithmFactory<IPackingAlgorithm> WFD_v3 = (bin, items)
		=> new Binacle.Lib.Algorithms.WorstFitDecreasing_v3<ScenarioBin, ScenarioItem>(bin, items);

	public static TestAlgorithmFactory<IPackingAlgorithm> BFD_v1 = (bin, items)
		=> new Binacle.Lib.Algorithms.BestFitDecreasing_v1<ScenarioBin, ScenarioItem>(bin, items);
	
	public static TestAlgorithmFactory<IPackingAlgorithm> BFD_v2 = (bin, items)
		=> new Binacle.Lib.Algorithms.BestFitDecreasing_v2<ScenarioBin, ScenarioItem>(bin, items);

	public static TestAlgorithmFactory<IPackingAlgorithm> BFD_v3 = (bin, items)
		=> new Binacle.Lib.Algorithms.BestFitDecreasing_v3<ScenarioBin, ScenarioItem>(bin, items);

	public static TestAlgorithmFactory<IPackingAlgorithm> AP_v1 = (bin, items)
		=> new Binacle.Lib.Algorithms.AnchorPoint_v1<ScenarioBin, ScenarioItem>(bin, items);

	public static TestAlgorithmFactory<IPackingAlgorithm> AP_v2 = (bin, items)
		=> new Binacle.Lib.Algorithms.AnchorPoint_v2<ScenarioBin, ScenarioItem>(bin, items);

	public static TestAlgorithmFactory<IPackingAlgorithm> AP_v3 = (bin, items)
		=> new Binacle.Lib.Algorithms.AnchorPoint_v3<ScenarioBin, ScenarioItem>(bin, items);

	public static TestAlgorithmFactory<IPackingAlgorithm> EPFFD_v1 = (bin, items)
		=> new Binacle.Lib.Algorithms.ExtremePointFirstFitDecreasing_v1<ScenarioBin, ScenarioItem>(bin, items);

	public static TestAlgorithmFactory<IPackingAlgorithm> EPBFD_v1 = (bin, items)
		=> new Binacle.Lib.Algorithms.ExtremePointBestFitDecreasing_v1<ScenarioBin, ScenarioItem>(bin, items);

	public static TestAlgorithmFactory<IPackingAlgorithm> EBAFIT_v1 = (bin, items)
		=> new Binacle.Lib.Algorithms.EbAfit_v1<ScenarioBin, ScenarioItem>(bin, items);

	// AP with a stricter support share than its default.
	public static TestAlgorithmFactory<IPackingAlgorithm> AP_v1_WithSupport(int minimumSupportPercent) => (bin, items)
		=> new Binacle.Lib.Algorithms.AnchorPoint_v1<ScenarioBin, ScenarioItem>(bin, items, minimumSupportPercent);

	public static TestAlgorithmFactory<IPackingAlgorithm> AP_v2_WithSupport(int minimumSupportPercent) => (bin, items)
		=> new Binacle.Lib.Algorithms.AnchorPoint_v2<ScenarioBin, ScenarioItem>(bin, items, minimumSupportPercent);

	public static TestAlgorithmFactory<IPackingAlgorithm> AP_v3_WithSupport(int minimumSupportPercent) => (bin, items)
		=> new Binacle.Lib.Algorithms.AnchorPoint_v3<ScenarioBin, ScenarioItem>(bin, items, minimumSupportPercent);
}
