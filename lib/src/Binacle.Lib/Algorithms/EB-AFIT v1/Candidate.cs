using Binacle.Lib.Abstractions.Algorithms;

namespace Binacle.Lib.Algorithms;

internal partial class EbAfit_v1<TBin, TItem> : IPackingAlgorithm
	where TBin : class, IWithID, IWithReadOnlyDimensions
	where TItem : class, IWithID, IWithReadOnlyDimensions, IWithQuantity
{
	// A box type in one of its turns, with how far it falls short of the gap on each side.
	private readonly struct Candidate
	{
		internal Candidate(int type, int x, int up, int depth, int upGap, int xGap, int depthGap)
		{
			this.Type = type;
			this.X = x;
			this.Up = up;
			this.Depth = depth;
			this.UpGap = upGap;
			this.XGap = xGap;
			this.DepthGap = depthGap;
		}

		internal int Type { get; }
		internal int X { get; }
		internal int Up { get; }
		internal int Depth { get; }
		internal int UpGap { get; }
		internal int XGap { get; }
		internal int DepthGap { get; }

		// Sizes are never zero, so the default value is the empty one.
		internal bool Found => this.Up > 0;

		// Height first, then width, then depth. Only a strictly better one replaces the one kept.
		internal bool IsBetterThan(Candidate other)
		{
			if (this.UpGap != other.UpGap)
				return this.UpGap < other.UpGap;
			if (this.XGap != other.XGap)
				return this.XGap < other.XGap;
			return this.DepthGap < other.DepthGap;
		}
	}
}
