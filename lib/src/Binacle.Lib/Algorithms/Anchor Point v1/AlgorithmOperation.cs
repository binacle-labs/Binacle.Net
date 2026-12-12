using Binacle.Lib.ExtensionMethods;

namespace Binacle.Lib.Algorithms;

internal partial class AnchorPoint_v1<TBin, TItem>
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
		var found = false;
		spot = default;
		orientation = 0;
		var bestTop = 0;

		for (var p = 0; p < points.Count; p++)
		{
			var point = points[p];
			for (var o = 0; o < Item.TotalOrientations; o++)
			{
				item.SetOrientation(o);

				if (point.X + item.Length > this.bin.Length
					|| point.Y + item.Width > this.bin.Width
					|| point.Z + item.Height > this.bin.Height)
					continue;

				var top = point.Z + item.Height;

				// Only a strictly better spot can win, so a worse one skips the overlap and support checks.
				if (found && !IsBetter(top, point, bestTop, spot))
					continue;

				if (Overlaps(point, item, placed) || !this.IsSupported(point, item, placed))
					continue;

				found = true;
				spot = point;
				orientation = o;
				bestTop = top;
			}
		}

		return found;
	}

	private static bool IsBetter(int top, Coordinates point, int bestTop, Coordinates best)
	{
		if (top != bestTop)
			return top < bestTop;
		if (point.Y != best.Y)
			return point.Y < best.Y;
		return point.X < best.X;
	}

	private static bool Overlaps(Coordinates point, Item item, List<Item> placed)
	{
		for (var i = 0; i < placed.Count; i++)
		{
			var other = placed[i];
			if (point.X < other.X + other.Length && other.X < point.X + item.Length
				&& point.Y < other.Y + other.Width && other.Y < point.Y + item.Width
				&& point.Z < other.Z + other.Height && other.Z < point.Z + item.Height)
				return true;
		}

		return false;
	}

	private bool IsSupported(Coordinates point, Item item, List<Item> placed)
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

			var overlapLength = Math.Min(point.X + item.Length, other.X + other.Length) - Math.Max(point.X, other.X);
			if (overlapLength <= 0)
				continue;

			var overlapWidth = Math.Min(point.Y + item.Width, other.Y + other.Width) - Math.Max(point.Y, other.Y);
			if (overlapWidth <= 0)
				continue;

			supportedArea += (long)overlapLength * overlapWidth;
		}

		return supportedArea > 0
			&& supportedArea * 100 >= (long)this.minimumSupportPercent * item.Length * item.Width;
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
