using Binacle.Lib.Abstractions;

namespace Binacle.Lib.ResultSelection;

public class SmallestBin_v1 : IResultSelectionStrategy
{
    public OperationResult Select(IDictionary<string, OperationResult> results)
    {
        // Prefer a fully packed result, and among those the smallest bin.
        var fullyPacked = results.Values
            .Where(r => r.Status == OperationResultStatus.FullyPacked)
            .OrderBy(r => r.Bin.Volume)
            .FirstOrDefault();

        if (fullyPacked != null)
            return fullyPacked;

        // Nothing packed fully - take the bin that got the most of the order in, ties go to the smallest.
        return results.Values
            .OrderByDescending(r => r.PackedItemsVolumePercentage)
            .ThenBy(r => r.Bin.Volume)
            .First();
    }
}
