using Binacle.Lib.Abstractions.Algorithms;

namespace Binacle.Lib.Algorithms;

internal partial class AnchorPoint_v3<TBin, TItem> : IPackingAlgorithm
	where TBin : class, IWithID, IWithReadOnlyDimensions
	where TItem : class, IWithID, IWithReadOnlyDimensions, IWithQuantity
{
	// Splits the bin into cells and lists the packed items that reach into each, so a check reads only nearby items.
	private sealed class Grid
	{
		private const int MaxCellsPerSide = 16;

		private readonly int cellLength;
		private readonly int cellWidth;
		private readonly int cellHeight;
		private readonly int countX;
		private readonly int countY;
		private readonly List<Item>?[] cells;

		internal Grid(Bin bin, int cellSide)
		{
			this.cellLength = CellSize(bin.Length, cellSide, out this.countX);
			this.cellWidth = CellSize(bin.Width, cellSide, out this.countY);
			this.cellHeight = CellSize(bin.Height, cellSide, out var countZ);
			this.cells = new List<Item>?[this.countX * this.countY * countZ];
		}

		// Written as (n - 1) / d + 1 so a side near int.MaxValue cannot overflow.
		private static int CellSize(int binSide, int cellSide, out int count)
		{
			count = Math.Min((binSide - 1) / cellSide + 1, MaxCellsPerSide);
			return (binSide - 1) / count + 1;
		}

		internal void Add(Item item)
		{
			var x1 = (item.X + item.Length - 1) / this.cellLength;
			var y1 = (item.Y + item.Width - 1) / this.cellWidth;
			var z1 = (item.Z + item.Height - 1) / this.cellHeight;

			for (var z = item.Z / this.cellHeight; z <= z1; z++)
			for (var y = item.Y / this.cellWidth; y <= y1; y++)
			for (var x = item.X / this.cellLength; x <= x1; x++)
			{
				(this.cells[this.Index(x, y, z)] ??= new List<Item>()).Add(item);
			}
		}

		// The box must lie inside the bin.
		internal bool Overlaps(Coordinates point, int length, int width, int height)
		{
			var x1 = (point.X + length - 1) / this.cellLength;
			var y1 = (point.Y + width - 1) / this.cellWidth;
			var z1 = (point.Z + height - 1) / this.cellHeight;

			for (var z = point.Z / this.cellHeight; z <= z1; z++)
			for (var y = point.Y / this.cellWidth; y <= y1; y++)
			for (var x = point.X / this.cellLength; x <= x1; x++)
			{
				var cell = this.cells[this.Index(x, y, z)];
				if (cell is null)
					continue;

				for (var i = 0; i < cell.Count; i++)
				{
					var other = cell[i];
					if (point.X < other.X + other.Length && other.X < point.X + length
						&& point.Y < other.Y + other.Width && other.Y < point.Y + width
						&& point.Z < other.Z + other.Height && other.Z < point.Z + height)
						return true;
				}
			}

			return false;
		}

		// The point must lie inside the bin.
		internal bool IsInsideAny(Coordinates point)
		{
			var cell = this.cells[this.Index(point.X / this.cellLength, point.Y / this.cellWidth, point.Z / this.cellHeight)];
			if (cell is null)
				return false;

			for (var i = 0; i < cell.Count; i++)
			{
				if (IsInside(point, cell[i]))
					return true;
			}

			return false;
		}

		private int Index(int x, int y, int z) => (z * this.countY + y) * this.countX + x;
	}
}
