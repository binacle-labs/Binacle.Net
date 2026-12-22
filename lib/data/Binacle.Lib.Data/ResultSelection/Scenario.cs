
namespace Binacle.Lib.Data.ResultSelection;

public record CollectionScenario(
    string CollectionKey,
    Scenario Scenario
);

public class Scenario
{
    public required string Name { get; init; }
    public required string ExpectedResult { get; init; }
    public required Dictionary<string, OperationResult> Results { get; init; }

    // The cost of each bin, by the same keys as Results. Only the CheapestBin set has them.
    public IReadOnlyDictionary<string, decimal>? Costs { get; init; }
    
    public override string ToString() => Name;

    public static Scenario Create(
        string name, 
        string expectedResult,
        Dictionary<string, string> results,
        Dictionary<string, decimal>? costs = null
        )
    {
        var parsedResults = Helpers.OperationResultHelper.ParseManyFromCompactStrings(results);
        return new Scenario()
        {
            Name = name,
            ExpectedResult = expectedResult,
            Results = parsedResults,
            Costs = costs
        };
    }
}

