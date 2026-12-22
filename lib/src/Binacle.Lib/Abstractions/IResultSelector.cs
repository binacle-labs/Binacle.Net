namespace Binacle.Lib.Abstractions;

public interface IResultSelector
{
    public OperationResult BestBin(IDictionary<string, OperationResult> results);
    public OperationResult SmallestBin(IDictionary<string, OperationResult> results);
    public OperationResult BestAlgorithm(IDictionary<string, OperationResult> results);

    public OperationResult CheapestBin<TBin>(IDictionary<string, OperationResult> results, IReadOnlyList<TBin> bins)
        where TBin : class, IWithReadOnlyID, IWithReadOnlyCost;
}
