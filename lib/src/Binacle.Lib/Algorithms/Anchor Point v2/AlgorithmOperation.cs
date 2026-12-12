using Binacle.Lib.ExtensionMethods;

namespace Binacle.Lib.Algorithms;

internal partial class AnchorPoint_v2<TBin, TItem>
{
	public OperationResult Execute(IOperationParameters parameters)
	{
		var resultBuilder = this.CreateResultBuilder<Bin, Item>(
			this.bin,
			this.items.Length,
			this.totalItemsVolume,
			parameters
		);

		if (parameters.Operation == AlgorithmOperation.Fitting)
		{
			if (this.totalItemsVolume > this.bin.Volume)
			{
				return resultBuilder
					.WithUnpackedItems(this.items.Where(x => !x.IsPacked))
					.EarlyExit(EarlyExitReason.ContainerVolumeExceeded);
			}

			var itemsNotFittingDueToLongestDimension = this.items.Where(x => x.LongestDimension > this.bin.LongestDimension);
			if (itemsNotFittingDueToLongestDimension.Any())
			{
				return resultBuilder
					.WithUnpackedItems(this.items.Where(x => !x.IsPacked))
					.EarlyExit(EarlyExitReason.ContainerDimensionExceeded);
			}
		}

		var points = new List<Coordinates> { Coordinates.Zero };
		var placed = new List<Item>(this.items.Length);

		Array.Sort(this.items, (x, y) => y.Volume.CompareTo(x.Volume));

		for (var i = 0; i < this.items.Length; i++)
		{
			var item = this.items[i];

			if (this.TryFindSpot(item, points, placed, out var spot, out var orientation))
			{
				item.SetOrientation(orientation);
				item.Pack(spot);
				placed.Add(item);
				this.UpdatePoints(item, points, placed);
				continue;
			}

			// The search left it in its last orientation; report it as it came in.
			item.SetOrientation(0);

			if (parameters.Operation == AlgorithmOperation.Fitting)
			{
				break;
			}
		}

		return resultBuilder
			.WithPackedItems(this.items.Where(x => x.IsPacked))
			.WithUnpackedItems(this.items.Where(x => !x.IsPacked))
			.Complete();
	}

	// The best spot ends lowest at the top, then sits furthest back, then furthest left.
	private bool TryFindSpot(Item item, List<Coordinates> points, List<Item> placed, out Coordinates spot, out int orientation)
	{
		// A cube has one distinct turn, a box with two equal sides three. The first of equals is kept, so ties
		// go the same way as when all six were tried.
		Span<int> turns = stackalloc int[Item.TotalOrientations];
		Span<int> lengths = stackalloc int[Item.TotalOrientations];
		Span<int> widths = stackalloc int[Item.TotalOrientations];
		Span<int> heights = stackalloc int[Item.TotalOrientations];
		var turnCount = 0;
		var lowestHeight = int.MaxValue;
		for (var o = 0; o < Item.TotalOrientations; o++)
		{
			item.SetOrientation(o);
			if (IsSeen(item, lengths, widths, heights, turnCount))
				continue;

			turns[turnCount] = o;
			lengths[turnCount] = item.Length;
			widths[turnCount] = item.Width;
			heights[turnCount] = item.Height;
			lowestHeight = Math.Min(lowestHeight, item.Height);
			turnCount++;
		}

		var found = false;
		spot = default;
		orientation = 0;
		var bestTop = 0;

		for (var p = 0; p < points.Count; p++)
		{
			var point = points[p];

			// Points run from the lowest up, so once no turn here can tie the best top, no later point can either.
			if (found && point.Z + lowestHeight > bestTop)
				break;

			for (var t = 0; t < turnCount; t++)
			{
				var length = lengths[t];
				var width = widths[t];
				var height = heights[t];

				if (point.X + length > this.bin.Length
					|| point.Y + width > this.bin.Width
					|| point.Z + height > this.bin.Height)
					continue;

				var top = point.Z + height;

				// Only a strictly better spot can win, so a worse one skips the overlap and support checks.
				if (found && !IsBetter(top, point, bestTop, spot))
					continue;

				if (Overlaps(point, length, width, height, placed) || !this.IsSupported(point, length, width, placed))
					continue;

				found = true;
				spot = point;
				orientation = turns[t];
				bestTop = top;
			}
		}

		return found;
	}

	private static bool IsSeen(Item item, Span<int> lengths, Span<int> widths, Span<int> heights, int count)
	{
		for (var i = 0; i < count; i++)
		{
			if (lengths[i] == item.Length && widths[i] == item.Width && heights[i] == item.Height)
				return true;
		}

		return false;
	}

	private static bool IsBetter(int top, Coordinates point, int bestTop, Coordinates best)
	{
		if (top != bestTop)
			return top < bestTop;
		if (point.Y != best.Y)
			return point.Y < best.Y;
		return point.X < best.X;
	}

	private static bool Overlaps(Coordinates point, int length, int width, int height, List<Item> placed)
	{
		for (var i = 0; i < placed.Count; i++)
		{
			var other = placed[i];
			if (point.X < other.X + other.Length && other.X < point.X + length
				&& point.Y < other.Y + other.Width && other.Y < point.Y + width
				&& point.Z < other.Z + other.Height && other.Z < point.Z + height)
				return true;
		}

		return false;
	}

	private bool IsSupported(Coordinates point, int length, int width, List<Item> placed)
	{
		if (point.Z == 0)
			return true;

		// Items never overlap, so the areas under the base add up without counting twice.
		long supportedArea = 0;
		for (var i = 0; i < placed.Count; i++)
		{
			var other = placed[i];
			if (other.Z + other.Height != point.Z)
				continue;

			var overlapLength = Math.Min(point.X + length, other.X + other.Length) - Math.Max(point.X, other.X);
			if (overlapLength <= 0)
				continue;

			var overlapWidth = Math.Min(point.Y + width, other.Y + other.Width) - Math.Max(point.Y, other.Y);
			if (overlapWidth <= 0)
				continue;

			supportedArea += (long)overlapLength * overlapWidth;
		}

		return supportedArea > 0
			&& supportedArea * 100 >= (long)this.minimumSupportPercent * length * width;
	}

	// Adds the three corners of the item just packed, then drops points that can no longer take an item.
	private void UpdatePoints(Item packed, List<Coordinates> points, List<Item> placed)
	{
		var firstNew = points.Count;
		points.Add(new Coordinates(packed.X + packed.Length, packed.Y, packed.Z));
		points.Add(new Coordinates(packed.X, packed.Y + packed.Width, packed.Z));
		points.Add(new Coordinates(packed.X, packed.Y, packed.Z + packed.Height));

		var kept = 0;
		for (var i = 0; i < points.Count; i++)
		{
			var point = points[i];

			// No item fits at a point on the far wall.
			if (point.X >= this.bin.Length || point.Y >= this.bin.Width || point.Z >= this.bin.Height)
				continue;

			// Older points were already outside older items, so only the new item needs checking.
			if (IsInside(point, packed))
				continue;

			if (i >= firstNew && IsInsideAny(point, placed))
				continue;

			points[kept++] = point;
		}
		points.RemoveRange(kept, points.Count - kept);

		points.Sort(static (a, b) => a.Z != b.Z ? a.Z.CompareTo(b.Z) : a.Y != b.Y ? a.Y.CompareTo(b.Y) : a.X.CompareTo(b.X));

		// After the sort, equal points sit side by side.
		kept = 0;
		for (var i = 0; i < points.Count; i++)
		{
			if (kept > 0 && points[kept - 1].X == points[i].X && points[kept - 1].Y == points[i].Y && points[kept - 1].Z == points[i].Z)
				continue;

			points[kept++] = points[i];
		}
		points.RemoveRange(kept, points.Count - kept);
	}

	private static bool IsInside(Coordinates point, Item item)
	{
		return point.X >= item.X && point.X < item.X + item.Length
			&& point.Y >= item.Y && point.Y < item.Y + item.Width
			&& point.Z >= item.Z && point.Z < item.Z + item.Height;
	}

	private static bool IsInsideAny(Coordinates point, List<Item> placed)
	{
		for (var i = 0; i < placed.Count; i++)
		{
			if (IsInside(point, placed[i]))
				return true;
		}

		return false;
	}
}
