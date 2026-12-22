using Binacle.Lib.Abstractions;

namespace Binacle.Lib.ResultSelection;

public class CheapestBin_v1 : ICostedResultSelectionStrategy
{
    public OperationResult Select<TBin>(IDictionary<string, OperationResult> results, IReadOnlyList<TBin> bins)
        where TBin : class, IWithReadOnlyID, IWithReadOnlyCost
    {
        var costs = bins.ToDictionary(b => b.ID, b => b.Cost);

        // Prefer a fully packed result, and among those the cheapest bin, ties go to the smallest.
        var fullyPacked = results.Values
            .Where(r => r.Status == OperationResultStatus.FullyPacked)
            .OrderBy(r => costs[r.Bin.ID])
            .ThenBy(r => r.Bin.Volume)
            .FirstOrDefault();

        if (fullyPacked != null)
            return fullyPacked;

        // Nothing packed fully - take the bin that got the most of the order in, ties go to the cheapest.
        return results.Values
            .OrderByDescending(r => r.PackedItemsVolumePercentage)
            .ThenBy(r => costs[r.Bin.ID])
            .ThenBy(r => r.Bin.Volume)
            .First();
    }
}
