using Binacle.Lib.Abstractions.Algorithms;

namespace Binacle.Lib.Algorithms;

internal partial class ExtremePointFirstFitDecreasing_v1<TBin, TItem> : IPackingAlgorithm
	where TBin : class, IWithID, IWithReadOnlyDimensions
	where TItem : class, IWithID, IWithReadOnlyDimensions, IWithQuantity
{
	private sealed class Item : IWithID, IWithReadOnlyDimensions, IWithReadOnlyVolume, IWithReadOnlyCoordinates
	{
		internal const int TotalOrientations = 6;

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

		// The order decides which orientation wins a tie.
		internal void SetOrientation(int orientation)
		{
			switch (orientation)
			{
				case 0:
				default:
					this.Length = this.originalItem.Length;
					this.Width = this.originalItem.Width;
					this.Height = this.originalItem.Height;
					break;
				case 1:
					this.Length = this.originalItem.Width;
					this.Width = this.originalItem.Length;
					this.Height = this.originalItem.Height;
					break;
				case 2:
					this.Length = this.originalItem.Length;
					this.Width = this.originalItem.Height;
					this.Height = this.originalItem.Width;
					break;
				case 3:
					this.Length = this.originalItem.Height;
					this.Width = this.originalItem.Length;
					this.Height = this.originalItem.Width;
					break;
				case 4:
					this.Length = this.originalItem.Width;
					this.Width = this.originalItem.Height;
					this.Height = this.originalItem.Length;
					break;
				case 5:
					this.Length = this.originalItem.Height;
					this.Width = this.originalItem.Width;
					this.Height = this.originalItem.Length;
					break;
			}
		}

		internal void Pack(Coordinates coordinates)
		{
			this.IsPacked = true;
			this.coordinates = coordinates;
		}
	}
}
