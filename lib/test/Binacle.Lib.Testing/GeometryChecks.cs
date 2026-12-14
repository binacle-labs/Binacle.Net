using Binacle.Lib.Algorithms;

namespace Binacle.Lib.Testing;

// Where the packer put each item, checked against the bin and the other items.
public static class GeometryChecks
{
	// Null means no support check.
	public static int? MinimumSupportPercent(Algorithm algorithm) => algorithm switch
	{
		// Their spaces sit on the floor or on one item's top, so every item rests fully.
		Algorithm.FFD or Algorithm.WFD or Algorithm.BFD => 100,
		Algorithm.AP => AnchorPoint_v1<ScenarioBin, ScenarioItem>.DefaultMinimumSupportPercent,
		Algorithm.EPFFD => ExtremePointFirstFitDecreasing_v1<ScenarioBin, ScenarioItem>.DefaultMinimumSupportPercent,
		Algorithm.EPBFD => ExtremePointBestFitDecreasing_v1<ScenarioBin, ScenarioItem>.DefaultMinimumSupportPercent,
		// As the paper: a box stands on its layer's floor, which may be air.
		Algorithm.EBAFIT => null,
		_ => throw new InvalidOperationException($"No support share for algorithm: {algorithm}")
	};

	public static void EvaluateGeometry(this OperationResult result, int? minimumSupportPercent)
	{
		var items = result.PackedItems;
		for (var i = 0; i < items.Count; i++)
		{
			var item = items[i];
			CheckInsideBin(item, result.Bin);

			for (var j = i + 1; j < items.Count; j++)
			{
				CheckNoOverlap(item, items[j]);
			}

			if (minimumSupportPercent is int share)
				CheckSupport(item, items, share);
		}
	}

	private static void CheckInsideBin(PackedItem item, PackedBin bin)
	{
		if (item.X < 0 || item.Y < 0 || item.Z < 0
			|| item.X + item.Length > bin.Length
			|| item.Y + item.Width > bin.Width
			|| item.Z + item.Height > bin.Height)
		{
			throw new InvalidOperationException($"Item outside the bin. Item: {Describe(item)}, Bin: {bin.Length}x{bin.Width}x{bin.Height}");
		}
	}

	private static void CheckNoOverlap(PackedItem a, PackedItem b)
	{
		if (a.X < b.X + b.Length && b.X < a.X + a.Length
			&& a.Y < b.Y + b.Width && b.Y < a.Y + a.Width
			&& a.Z < b.Z + b.Height && b.Z < a.Z + a.Height)
		{
			throw new InvalidOperationException($"Items overlap. First: {Describe(a)}, Second: {Describe(b)}");
		}
	}

	private static void CheckSupport(PackedItem item, IReadOnlyList<PackedItem> items, int minimumSupportPercent)
	{
		if (item.Z == 0)
			return;

		// Items do not overlap, so the areas under the base add up without counting twice.
		long supportedArea = 0;
		foreach (var other in items)
		{
			if (other.Z + other.Height != item.Z)
				continue;

			var overlapLength = Math.Min(item.X + item.Length, other.X + other.Length) - Math.Max(item.X, other.X);
			var overlapWidth = Math.Min(item.Y + item.Width, other.Y + other.Width) - Math.Max(item.Y, other.Y);
			if (overlapLength <= 0 || overlapWidth <= 0)
				continue;

			supportedArea += (long)overlapLength * overlapWidth;
		}

		var baseArea = (long)item.Length * item.Width;
		if (supportedArea == 0 || supportedArea * 100 < (long)minimumSupportPercent * baseArea)
		{
			throw new InvalidOperationException($"Item not supported. Item: {Describe(item)}, Supported: {supportedArea} of {baseArea}, Expected at least: {minimumSupportPercent}%");
		}
	}

	private static string Describe(PackedItem item)
		=> $"{item.ID} {item.Length}x{item.Width}x{item.Height} ({item.X},{item.Y},{item.Z})";
}
