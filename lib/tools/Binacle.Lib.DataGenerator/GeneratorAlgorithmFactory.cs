using Binacle.Geometry;
using Binacle.Lib.Abstractions;
using Binacle.Lib.Abstractions.Algorithms;

namespace Binacle.Lib.DataGenerator;

// The lib's public factory builds only FFD, WFD and BFD; this one also builds the experimental algorithms.
internal sealed class GeneratorAlgorithmFactory : IAlgorithmFactory
{
	public IPackingAlgorithm Create<TBin, TItem>(Algorithm algorithm, TBin bin, IList<TItem> items)
		where TBin : class, IWithID, IWithReadOnlyDimensions
		where TItem : class, IWithID, IWithReadOnlyDimensions, IWithQuantity
	{
		return (IPackingAlgorithm)(algorithm switch
		{
			Algorithm.FFD => new Algorithms.FirstFitDecreasing_v2<TBin, TItem>(bin, items),
			Algorithm.WFD => new Algorithms.WorstFitDecreasing_v2<TBin, TItem>(bin, items),
			Algorithm.BFD => new Algorithms.BestFitDecreasing_v2<TBin, TItem>(bin, items),
			Algorithm.AP => new Algorithms.AnchorPoint_v2<TBin, TItem>(bin, items),
			Algorithm.EPFFD => new Algorithms.ExtremePointFirstFitDecreasing_v1<TBin, TItem>(bin, items),
			Algorithm.EPBFD => new Algorithms.ExtremePointBestFitDecreasing_v1<TBin, TItem>(bin, items),
			Algorithm.EBAFIT => new Algorithms.EbAfit_v1<TBin, TItem>(bin, items),
			_ => throw new NotSupportedException($"No Packing Algorithm exists for {algorithm}")
		});
	}
}
