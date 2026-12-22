namespace Binacle.Lib.Abstractions;

// A result does not carry its bin's cost, so the bins come beside the results, matched by ID.
public interface ICostedResultSelectionStrategy
{
    public OperationResult Select<TBin>(IDictionary<string, OperationResult> results, IReadOnlyList<TBin> bins)
        where TBin : class, IWithReadOnlyID, IWithReadOnlyCost;
}
