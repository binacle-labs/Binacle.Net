using Binacle.Lib.ExtensionMethods;

namespace Binacle.Lib.Algorithms;

internal partial class ExtremePointBestFitDecreasing_v1<TBin, TItem>
{
	// Each band of the sort is this share of the bin's floor, in percent.
	private const int BandPercent = 10;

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

		var points = new List<Point> { new Point(Coordinates.Zero, this.bin) };
		var placed = new List<Item>(this.items.Length);

		this.SortByAreaThenHeight();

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

	// Clustered area-height: items in bands by the area of their base as given, the largest band first,
	// the tallest first inside a band. Crainic, Perboli and Tadei, 2008.
	private void SortByAreaThenHeight()
	{
		var bandArea = (long)this.bin.Length * this.bin.Width * BandPercent;
		Array.Sort(this.items, (x, y) =>
		{
			var xBand = (long)x.Length * x.Width * 100 / bandArea;
			var yBand = (long)y.Length * y.Width * 100 / bandArea;
			if (xBand != yBand)
				return yBand.CompareTo(xBand);
			return y.Height.CompareTo(x.Height);
		});
	}

	// Residual space: the spot that leaves the least free space around the item along the three axes wins.
	// The first of equal spots is kept, in the points' order, then the turns'. Crainic, Perboli and Tadei, 2008.
	private bool TryFindSpot(Item item, List<Point> points, List<Item> placed, out Coordinates spot, out int orientation)
	{
		var found = false;
		spot = default;
		orientation = 0;
		var bestScore = 0L;

		for (var p = 0; p < points.Count; p++)
		{
			var point = points[p];
			var at = point.At;
			for (var o = 0; o < Item.TotalOrientations; o++)
			{
				item.SetOrientation(o);

				if (at.X + item.Length > this.bin.Length
					|| at.Y + item.Width > this.bin.Width
					|| at.Z + item.Height > this.bin.Height)
					continue;

				var score = (long)point.SpaceX - item.Length + point.SpaceY - item.Width + point.SpaceZ - item.Height;

				// Only a strictly better spot can win, so a worse one skips the overlap and support checks.
				if (found && score >= bestScore)
					continue;

				if (Overlaps(at, item, placed) || !this.IsSupported(at, item, placed))
					continue;

				found = true;
				spot = at;
				orientation = o;
				bestScore = score;
			}
		}

		return found;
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

	// Pushes each of the three corners of the item just packed along the two other axes, toward the walls,
	// then drops points that can no longer take an item. Crainic, Perboli and Tadei, 2008.
	private void UpdatePoints(Item packed, List<Point> points, List<Item> placed)
	{
		for (var i = 0; i < points.Count; i++)
		{
			var point = points[i];
			point.ShrinkFor(packed);
			points[i] = point;
		}

		var firstNew = points.Count;

		var right = packed.X + packed.Length;
		this.AddPoint(points, placed, new Coordinates(right, PushY(right, packed.Y, packed.Z, placed), packed.Z));
		this.AddPoint(points, placed, new Coordinates(right, packed.Y, PushZ(right, packed.Y, packed.Z, placed)));

		var behind = packed.Y + packed.Width;
		this.AddPoint(points, placed, new Coordinates(PushX(packed.X, behind, packed.Z, placed), behind, packed.Z));
		this.AddPoint(points, placed, new Coordinates(packed.X, behind, PushZ(packed.X, behind, packed.Z, placed)));

		var top = packed.Z + packed.Height;
		this.AddPoint(points, placed, new Coordinates(PushX(packed.X, packed.Y, top, placed), packed.Y, top));
		this.AddPoint(points, placed, new Coordinates(packed.X, PushY(packed.X, packed.Y, top, placed), top));

		var kept = 0;
		for (var i = 0; i < points.Count; i++)
		{
			var point = points[i].At;

			// No item fits at a point on the far wall.
			if (point.X >= this.bin.Length || point.Y >= this.bin.Width || point.Z >= this.bin.Height)
				continue;

			// Older points were already outside older items, so only the new item needs checking.
			if (IsInside(point, packed))
				continue;

			if (i >= firstNew && IsInsideAny(point, placed))
				continue;

			points[kept++] = points[i];
		}
		points.RemoveRange(kept, points.Count - kept);

		points.Sort(static (a, b) => a.At.Z != b.At.Z ? a.At.Z.CompareTo(b.At.Z) : a.At.Y != b.At.Y ? a.At.Y.CompareTo(b.At.Y) : a.At.X.CompareTo(b.At.X));

		// After the sort, equal points sit side by side.
		kept = 0;
		for (var i = 0; i < points.Count; i++)
		{
			if (kept > 0 && points[kept - 1].At.X == points[i].At.X && points[kept - 1].At.Y == points[i].At.Y && points[kept - 1].At.Z == points[i].At.Z)
				continue;

			points[kept++] = points[i];
		}
		points.RemoveRange(kept, points.Count - kept);
	}

	// A new point's space starts at the walls and shrinks for every item already packed.
	private void AddPoint(List<Point> points, List<Item> placed, Coordinates at)
	{
		var point = new Point(at, this.bin);
		for (var i = 0; i < placed.Count; i++)
			point.ShrinkFor(placed[i]);

		points.Add(point);
	}

	// Each push stops at the wall or at the nearest item face it meets on the way.
	private static int PushX(int x, int y, int z, List<Item> placed)
	{
		var stop = 0;
		for (var i = 0; i < placed.Count; i++)
		{
			var other = placed[i];
			var face = other.X + other.Length;
			if (face <= x && face > stop
				&& y >= other.Y && y < other.Y + other.Width
				&& z >= other.Z && z < other.Z + other.Height)
				stop = face;
		}

		return stop;
	}

	private static int PushY(int x, int y, int z, List<Item> placed)
	{
		var stop = 0;
		for (var i = 0; i < placed.Count; i++)
		{
			var other = placed[i];
			var face = other.Y + other.Width;
			if (face <= y && face > stop
				&& x >= other.X && x < other.X + other.Length
				&& z >= other.Z && z < other.Z + other.Height)
				stop = face;
		}

		return stop;
	}

	private static int PushZ(int x, int y, int z, List<Item> placed)
	{
		var stop = 0;
		for (var i = 0; i < placed.Count; i++)
		{
			var other = placed[i];
			var face = other.Z + other.Height;
			if (face <= z && face > stop
				&& x >= other.X && x < other.X + other.Length
				&& y >= other.Y && y < other.Y + other.Width)
				stop = face;
		}

		return stop;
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
