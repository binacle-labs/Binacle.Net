using Binacle.Lib.Abstractions;
using Binacle.Lib.Data.ResultSelection;

namespace Binacle.Lib.UnitTests;

public sealed class ResultSelectionTestingFixture : IDisposable
{

	public ResultSelectionTestingFixture()
	{

	}

	public void Dispose()
	{
	}

	// Act. Selects, then projects to the string the test compares. No assertion here - the test makes its
	// own Shouldly call, which Sonar already recognises, so this side needs no [AssertionMethod] hint.
	public string Select(
		Scenario scenario,
		IResultSelectionStrategy selectionStrategy,
		Func<OperationResult, string> resultSelector
		)
	{
		var selected = selectionStrategy.Select(scenario.Results);

		return resultSelector(selected);
	}

	public string Select(
		Scenario scenario,
		ICostedResultSelectionStrategy selectionStrategy,
		Func<OperationResult, string> resultSelector
		)
	{
		var bins = scenario.Costs!
			.Select(x => new TestCostedBin { ID = x.Key, Cost = x.Value })
			.ToList();

		var selected = selectionStrategy.Select(scenario.Results, bins);

		return resultSelector(selected);
	}
}
