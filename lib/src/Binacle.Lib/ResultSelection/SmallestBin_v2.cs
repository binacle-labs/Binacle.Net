using Binacle.Lib.Abstractions;

namespace Binacle.Lib.ResultSelection;

public class SmallestBin_v2 : IResultSelectionStrategy
{
    public OperationResult Select(IDictionary<string, OperationResult> results)
    {
        if (results.Count == 0)
            throw new ArgumentException("No results provided for selection.");

        if (results.Count == 1)
            return results.Values.First();
        
        OperationResult? best = null;
        double bestPackedPercentage = -1;
        int bestVolume = -1;
        
        foreach(var (_, result) in results)
        {
            bool isFullyPacked = result.Status == OperationResultStatus.FullyPacked;
            bool bestIsFullyPacked = best?.Status == OperationResultStatus.FullyPacked;
            double packedPercentage = (double)result.PackedItemsVolumePercentage;
            int volume = result.Bin.Volume;

            // The percentage is rounded, so a bin that left a tiny item out can read 100. The status is checked first.
            var isBetter =
                best == null
                || (!bestIsFullyPacked && isFullyPacked)
                || (
                    isFullyPacked == bestIsFullyPacked && (
                        packedPercentage > bestPackedPercentage ||
                        (packedPercentage == bestPackedPercentage && volume < bestVolume)
                    )
                );
            
            if (isBetter)
            {
                best = result;
                bestPackedPercentage = packedPercentage;
                bestVolume = volume;
            }
        }

        return best!;
    }
}