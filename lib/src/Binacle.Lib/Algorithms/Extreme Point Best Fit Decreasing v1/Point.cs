using Binacle.Lib.Abstractions.Algorithms;

namespace Binacle.Lib.Algorithms;

internal partial class ExtremePointBestFitDecreasing_v1<TBin, TItem> : IPackingAlgorithm
	where TBin : class, IWithID, IWithReadOnlyDimensions
	where TItem : class, IWithID, IWithReadOnlyDimensions, IWithQuantity
{
	// A point and its residual space: how far it is, along each axis, to the wall or the nearest item face in
	// front of it. An estimate; overlap is still checked.
	private struct Point
	{
		internal Point(Coordinates at, Bin bin)
		{
			this.At = at;
			this.SpaceX = bin.Length - at.X;
			this.SpaceY = bin.Width - at.Y;
			this.SpaceZ = bin.Height - at.Z;
		}

		public Coordinates At { get; }
		public int SpaceX { get; private set; }
		public int SpaceY { get; private set; }
		public int SpaceZ { get; private set; }

		// Shrinks the space toward an item whose face lies ahead of this point along an axis.
		internal void ShrinkFor(Item item)
		{
			var inX = this.At.X >= item.X && this.At.X < item.X + item.Length;
			var inY = this.At.Y >= item.Y && this.At.Y < item.Y + item.Width;
			var inZ = this.At.Z >= item.Z && this.At.Z < item.Z + item.Height;

			if (inY && inZ && this.At.X <= item.X)
				this.SpaceX = Math.Min(this.SpaceX, item.X - this.At.X);
			if (inX && inZ && this.At.Y <= item.Y)
				this.SpaceY = Math.Min(this.SpaceY, item.Y - this.At.Y);
			if (inX && inY && this.At.Z <= item.Z)
				this.SpaceZ = Math.Min(this.SpaceZ, item.Z - this.At.Z);
		}
	}
}
