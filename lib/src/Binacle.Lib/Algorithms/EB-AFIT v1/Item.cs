using Binacle.Lib.Abstractions.Algorithms;

namespace Binacle.Lib.Algorithms;

internal partial class EbAfit_v1<TBin, TItem> : IPackingAlgorithm
	where TBin : class, IWithID, IWithReadOnlyDimensions
	where TItem : class, IWithID, IWithReadOnlyDimensions, IWithQuantity
{
	private sealed class Item : IWithID, IWithReadOnlyDimensions, IWithReadOnlyVolume, IWithReadOnlyCoordinates
	{
		private readonly TItem originalItem;

		private Coordinates? coordinates;

		internal Item(TItem item, int volume, int longestDimension)
		{
			this.originalItem = item;
			this.Length = item.Length;
			this.Width = item.Width;
			this.Height = item.Height;
			this.Volume = volume;
			this.LongestDimension = longestDimension;
			this.IsPacked = false;
		}

		public string ID
		{
			get
			{
				return this.originalItem.ID;
			}
			set
			{
				this.originalItem.ID = value;
			}
		}
		public int Volume { get; }
		public int Length { get; private set; }
		public int Width { get; private set; }
		public int Height { get; private set; }

		public int X => this.coordinates!.Value.X;
		public int Y => this.coordinates!.Value.Y;
		public int Z => this.coordinates!.Value.Z;

		public int LongestDimension { get; }
		public bool IsPacked { get; private set; }

		internal void Pack(Coordinates coordinates, int length, int width, int height)
		{
			this.IsPacked = true;
			this.coordinates = coordinates;
			this.Length = length;
			this.Width = width;
			this.Height = height;
		}
	}
}
