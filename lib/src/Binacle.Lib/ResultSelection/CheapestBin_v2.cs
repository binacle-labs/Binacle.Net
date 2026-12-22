using Binacle.Lib.Abstractions;

namespace Binacle.Lib.ResultSelection;

public class CheapestBin_v2 : ICostedResultSelectionStrategy
{
    public OperationResult Select<TBin>(IDictionary<string, OperationResult> results, IReadOnlyList<TBin> bins)
        where TBin : class, IWithReadOnlyID, IWithReadOnlyCost
    {
        if (results.Count == 0)
            throw new ArgumentException("No results provided for selection.");

        if (results.Count == 1)
            return results.Values.First();

        OperationResult? best = null;
        decimal bestCost = 0;

        foreach (var bin in bins)
        {
            var result = results[bin.ID];

            if (best == null || IsBetter(result, bin.Cost, best, bestCost))
            {
                best = result;
                bestCost = bin.Cost;
            }
        }

        return best!;
    }

    private static bool IsBetter(OperationResult result, decimal cost, OperationResult best, decimal bestCost)
    {
        // The percentage is rounded, so a bin that left a tiny item out can read 100. The status is checked first.
        bool isFullyPacked = result.Status == OperationResultStatus.FullyPacked;
        bool bestIsFullyPacked = best.Status == OperationResultStatus.FullyPacked;
        if (isFullyPacked != bestIsFullyPacked)
            return isFullyPacked;

        if (result.PackedItemsVolumePercentage != best.PackedItemsVolumePercentage)
            return result.PackedItemsVolumePercentage > best.PackedItemsVolumePercentage;

        if (cost != bestCost)
            return cost < bestCost;

        return result.Bin.Volume < best.Bin.Volume;
    }
}
