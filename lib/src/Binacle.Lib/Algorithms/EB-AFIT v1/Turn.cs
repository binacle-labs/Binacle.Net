using Binacle.Lib.Abstractions.Algorithms;

namespace Binacle.Lib.Algorithms;

internal partial class EbAfit_v1<TBin, TItem> : IPackingAlgorithm
	where TBin : class, IWithID, IWithReadOnlyDimensions
	where TItem : class, IWithID, IWithReadOnlyDimensions, IWithQuantity
{
	// The bin turned so that one of its sides points up. Layers stack along Up and fill along Depth.
	// Axes count the bin as given: 0 is Length, 1 is Width, 2 is Height.
	private readonly struct Turn
	{
		internal Turn(int axisX, int axisUp, int axisDepth, int sizeX, int sizeUp, int sizeDepth)
		{
			this.AxisX = axisX;
			this.AxisUp = axisUp;
			this.AxisDepth = axisDepth;
			this.SizeX = sizeX;
			this.SizeUp = sizeUp;
			this.SizeDepth = sizeDepth;
		}

		internal int AxisX { get; }
		internal int AxisUp { get; }
		internal int AxisDepth { get; }
		internal int SizeX { get; }
		internal int SizeUp { get; }
		internal int SizeDepth { get; }

		internal bool SameSizeAs(Turn other)
		{
			return this.SizeX == other.SizeX && this.SizeUp == other.SizeUp && this.SizeDepth == other.SizeDepth;
		}

		// Works for a position and for a size alike.
		internal Coordinates ToBin(int x, int up, int depth)
		{
			return new Coordinates(this.Pick(0, x, up, depth), this.Pick(1, x, up, depth), this.Pick(2, x, up, depth));
		}

		private int Pick(int binAxis, int x, int up, int depth)
		{
			if (this.AxisX == binAxis)
				return x;
			if (this.AxisUp == binAxis)
				return up;
			return depth;
		}
	}
}
