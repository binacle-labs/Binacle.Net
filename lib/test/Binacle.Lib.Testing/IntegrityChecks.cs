namespace Binacle.Lib.Testing;

// What the result must hold whatever the algorithm did: it cannot write its own answer.
public static class IntegrityChecks
{
	public static void EvaluateIntegrity(this OperationResult result, IReadOnlyList<ScenarioItem> input)
	{
		// An item with a quantity is one input entry; every copy of it carries the same ID.
		var expectedCounts = input
			.GroupBy(x => x.ID)
			.ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity));
		var actualCounts = new Dictionary<string, int>();

		foreach (var item in result.PackedItems)
		{
			var source = input.FirstOrDefault(x => x.ID == item.ID)
				?? throw new InvalidOperationException($"Packed item is not an input item. Item: {Describe(item)}");
			if (!IsRotation(item.Length, item.Width, item.Height, source))
			{
				throw new InvalidOperationException($"Packed item is not a rotation of its input. Item: {Describe(item)}, Input: {source.Length}x{source.Width}x{source.Height}");
			}
			Add(actualCounts, item.ID, 1);
		}

		// Unpacked items come grouped, with a quantity.
		foreach (var item in result.UnpackedItems)
		{
			if (!expectedCounts.ContainsKey(item.ID))
			{
				throw new InvalidOperationException($"Unpacked item is not an input item. Item: {Describe(item)}");
			}
			Add(actualCounts, item.ID, item.Quantity);
		}

		foreach (var (id, expected) in expectedCounts)
		{
			actualCounts.TryGetValue(id, out var actual);
			if (expected != actual)
			{
				throw new InvalidOperationException($"Item count mismatch. Item: {id}, Expected: {expected}, Actual: {actual}");
			}
		}

		// A fitting result that exits early has no packed items and reports 0.
		var expectedPercentage = Math.Round((decimal)result.TotalPackedItemsVolume() / result.Bin.Volume * 100, 2);
		if (new PercentageComparer().Compare(result.PackedBinVolumePercentage, expectedPercentage) != 0)
		{
			throw new InvalidOperationException($"Packed volume percentage does not match the packed items. Expected: {expectedPercentage}, Actual: {result.PackedBinVolumePercentage}");
		}
	}

	private static void Add(Dictionary<string, int> counts, string id, int quantity)
	{
		counts.TryGetValue(id, out var current);
		counts[id] = current + quantity;
	}

	private static bool IsRotation(int length, int width, int height, ScenarioItem source)
	{
		int[] actual = [length, width, height];
		int[] expected = [source.Length, source.Width, source.Height];
		Array.Sort(actual);
		Array.Sort(expected);
		return actual.SequenceEqual(expected);
	}

	private static string Describe(ResultItem item)
		=> $"{item.ID} {item.Length}x{item.Width}x{item.Height}";
}
