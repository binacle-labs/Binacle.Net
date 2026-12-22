using Binacle.Lib.Abstractions;

namespace Binacle.Lib.ResultSelection;

public class ResultSelector : IResultSelector
{
    private readonly IResultSelectionStrategy bestBin;
    private readonly IResultSelectionStrategy smallestBin;
    private readonly IResultSelectionStrategy bestAlgorithm;
    private readonly ICostedResultSelectionStrategy cheapestBin;

    public ResultSelector(
        IResultSelectionStrategy bestBin,
        IResultSelectionStrategy smallestBin,
        IResultSelectionStrategy bestAlgorithm,
        ICostedResultSelectionStrategy cheapestBin
        )
    {
        this.bestBin = bestBin;
        this.smallestBin = smallestBin;
        this.bestAlgorithm = bestAlgorithm;
        this.cheapestBin = cheapestBin;
    }
    
    
    public OperationResult BestBin(IDictionary<string, OperationResult> results)
    {
        return this.bestBin.Select(results);
    }

    public OperationResult SmallestBin(IDictionary<string, OperationResult> results)
    {
        return this.smallestBin.Select(results);
    }

    public OperationResult BestAlgorithm(IDictionary<string, OperationResult> results)
    {
        return this.bestAlgorithm.Select(results);
    }

    public OperationResult CheapestBin<TBin>(IDictionary<string, OperationResult> results, IReadOnlyList<TBin> bins)
        where TBin : class, IWithReadOnlyID, IWithReadOnlyCost
    {
        return this.cheapestBin.Select(results, bins);
    }
}
