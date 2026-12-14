using Binacle.Lib.Abstractions.Algorithms;
using Binacle.Data;

namespace Binacle.Lib.UnitTests;

public sealed class CommonTestingFixture : IDisposable
{
	public TestAlgorithmFactory<IPackingAlgorithm>[] AlgorithmsUnderTest { get; }

	public CommonTestingFixture()
	{
		this.AlgorithmsUnderTest = new TestAlgorithmFactory<IPackingAlgorithm>[]
		{
			AlgorithmFactories.FFD_v1,
			AlgorithmFactories.FFD_v2,
			AlgorithmFactories.WFD_v1,
			AlgorithmFactories.WFD_v2,
			AlgorithmFactories.WFD_v3,
			AlgorithmFactories.BFD_v1,
			AlgorithmFactories.BFD_v2,
			AlgorithmFactories.BFD_v3,
			AlgorithmFactories.AP_v1,
			AlgorithmFactories.AP_v2,
			AlgorithmFactories.AP_v3,
			AlgorithmFactories.EPFFD_v1,
			AlgorithmFactories.EPBFD_v1,
			AlgorithmFactories.EBAFIT_v1
		};
	}


	public void Dispose()
	{
	}

	// Arrange. The scenario carries both the input and what the result is measured against.
	public Scenario GetScenarioByName(string scenarioName)
		=> All.GetByName(scenarioName);

	// Act. No checking, so a failure here is a broken run, not a failed expectation.
	public OperationResult Run(
		TestAlgorithmFactory<IPackingAlgorithm> algorithmFactory,
		Scenario scenario,
		AlgorithmOperation operation
	)
	{
		var algorithmInstance = algorithmFactory(scenario.Bin, scenario.Items);
		var parameters = new TestOperationParameters
		{
			Operation = operation
		};

		return algorithmInstance.Execute(parameters);
	}

	// Assert. All three checks have to run: Metrics pins how the algorithm got there, Result pins where it landed,
	// geometry that every item is where it can be.
	[AssertionMethod]
	public void AssertResult(Scenario scenario, OperationResult result)
	{
		var algorithm = result.AlgorithmInfo.Algorithm;
		scenario.Metrics.EvaluateResult(result);
		scenario.Result.For(algorithm).EvaluateResult(result);
		result.EvaluateGeometry(GeometryChecks.MinimumSupportPercent(algorithm));
	}

	// Assert, for a run with a support share of its own. No expected status exists for it, so Result is not checked.
	[AssertionMethod]
	public void AssertGeometry(Scenario scenario, OperationResult result, int minimumSupportPercent)
	{
		scenario.Metrics.EvaluateResult(result);
		result.EvaluateGeometry(minimumSupportPercent);
	}
}
