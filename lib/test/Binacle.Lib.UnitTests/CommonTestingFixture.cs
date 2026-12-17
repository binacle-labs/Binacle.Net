using Binacle.Lib.Abstractions.Algorithms;
using Binacle.Data;
using Binacle.Lib.Data.Algorithms;
using Binacle.Lib.Data.Algorithms.KnownAnswers;
using All = Binacle.Lib.Data.Algorithms.All;
using Scenario = Binacle.Lib.Data.Algorithms.Scenario;
using KnownAnswers = Binacle.Lib.Data.Algorithms.KnownAnswers.DataProvider;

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

	// Arrange, for a known-answers scenario.
	public KnownAnswerScenario GetKnownAnswerByName(string name)
		=> KnownAnswers.GetByName(name);

	// Act. No checking, so a failure here is a broken run, not a failed expectation.
	public OperationResult Run(
		TestAlgorithmFactory<IPackingAlgorithm> algorithmFactory,
		Scenario scenario,
		AlgorithmOperation operation
	) => Run(algorithmFactory, scenario.Bin, scenario.Items, operation);

	// Act, for a known-answers scenario.
	public OperationResult Run(
		TestAlgorithmFactory<IPackingAlgorithm> algorithmFactory,
		KnownAnswerScenario scenario,
		AlgorithmOperation operation
	) => Run(algorithmFactory, scenario.Bin, scenario.Items, operation);

	private static OperationResult Run(
		TestAlgorithmFactory<IPackingAlgorithm> algorithmFactory,
		ScenarioBin bin,
		List<ScenarioItem> items,
		AlgorithmOperation operation
	)
	{
		var algorithmInstance = algorithmFactory(bin, items);
		var parameters = new TestOperationParameters
		{
			Operation = operation
		};

		return algorithmInstance.Execute(parameters);
	}

	// Assert. Metrics pins how the algorithm got there, geometry that every item is where it can be, integrity
	// that the result is built from the input, and the expected result where it landed. Every version of an
	// algorithm is held to that algorithm's one expected result.
	[AssertionMethod]
	public void AssertResult(Scenario scenario, OperationResult result)
	{
		var algorithm = result.AlgorithmInfo.Algorithm;
		scenario.Metrics.EvaluateResult(result);
		result.EvaluateGeometry(GeometryChecks.MinimumSupportPercent(algorithm));
		result.EvaluateIntegrity(scenario.Items);
		SkipIfKnownFailing(scenario.Name, result);
		AssertExpectedResult(scenario.ResultFor(algorithm, result.AlgorithmOperation), result);
	}

	// Assert, for a run with a support share of its own. No expected result exists for it, so only the checks
	// that hold for any run.
	[AssertionMethod]
	public void AssertGeometry(Scenario scenario, OperationResult result, int minimumSupportPercent)
	{
		scenario.Metrics.EvaluateResult(result);
		result.EvaluateGeometry(minimumSupportPercent);
		result.EvaluateIntegrity(scenario.Items);
	}

	// Assert. The expected result is known by arithmetic, so status and fill are compared to it, not to a recorded run.
	[AssertionMethod]
	public void AssertKnownAnswer(KnownAnswerScenario scenario, OperationResult result)
	{
		var algorithm = result.AlgorithmInfo.Algorithm;
		result.EvaluateGeometry(GeometryChecks.MinimumSupportPercent(algorithm));
		result.EvaluateIntegrity(scenario.Items);
		SkipIfKnownFailing(scenario.Name, result);
		AssertExpectedResult(scenario.ExpectedResult, result);
	}

	// After the other checks, so a listed run still has to be sound.
	private static void SkipIfKnownFailing(string scenarioName, OperationResult result)
	{
		var info = result.AlgorithmInfo;
		var reason = KnownFailing.ReasonFor(scenarioName, info.Algorithm, info.Version, result.AlgorithmOperation);
		if (reason is not null)
		{
			Assert.Skip(reason);
		}
	}

	private static void AssertExpectedResult(ExpectedResult expected, OperationResult result)
	{
		result.Status.ShouldBe(expected.Status);
		result.EarlyExitReason.ShouldBe(expected.EarlyExitReason);
		PercentageComparer.PercentagesMatch(expected.Fill, result.PackedBinVolumePercentage)
			.ShouldBeTrue($"Fill mismatch. Expected: {expected.Fill}, Actual: {result.PackedBinVolumePercentage}");
	}
}
