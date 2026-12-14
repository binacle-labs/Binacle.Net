using Binacle.Lib.Abstractions.Algorithms;

namespace Binacle.Lib.Algorithms;

internal partial class EbAfit_v1<TBin, TItem> : IPackingAlgorithm
	where TBin : class, IWithID, IWithReadOnlyDimensions
	where TItem : class, IWithID, IWithReadOnlyDimensions, IWithQuantity
{
	// One stretch of a layer's front, seen from above: it runs from the step before it to Right, and is
	// filled up to Depth.
	private readonly struct Step
	{
		internal Step(int right, int depth)
		{
			this.Right = right;
			this.Depth = depth;
		}

		internal int Right { get; }
		internal int Depth { get; }
	}
}
