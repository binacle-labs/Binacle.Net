using Binacle.Data;
using BischoffSuite = Binacle.Data.BischoffSuite.DataProvider;

namespace Binacle.Lib.UnitTests;

[Trait("Scenario Tests", "Actual calculation for the algorithms.")]
public class PackingBischoffSuiteTests : IClassFixture<CommonTestingFixture>
{
	private CommonTestingFixture Fixture { get; }

	public PackingBischoffSuiteTests(CommonTestingFixture fixture)
	{
		this.Fixture = fixture;
	}

	[Theory]
	[MemberData(nameof(BischoffSuite.TheoryNames), MemberType = typeof(BischoffSuite))]
	public void OR_Library_Packing_FFD_v1(string scenario)
	{
		var testScenario = this.Fixture.GetScenarioByName(scenario);

		var result = this.Fixture.Run(AlgorithmFactories.FFD_v1, testScenario, AlgorithmOperation.Packing);

		this.Fixture.AssertResult(testScenario, result);
	}

	[Theory]
	[MemberData(nameof(BischoffSuite.TheoryNames), MemberType = typeof(BischoffSuite))]
	public void OR_Library_Packing_FFD_v2(string scenario)
	{
		var testScenario = this.Fixture.GetScenarioByName(scenario);

		var result = this.Fixture.Run(AlgorithmFactories.FFD_v2, testScenario, AlgorithmOperation.Packing);

		this.Fixture.AssertResult(testScenario, result);
	}

	[Theory]
	[MemberData(nameof(BischoffSuite.TheoryNames), MemberType = typeof(BischoffSuite))]
	public void OR_Library_Packing_WFD_v1(string scenario)
	{
		var testScenario = this.Fixture.GetScenarioByName(scenario);

		var result = this.Fixture.Run(AlgorithmFactories.WFD_v1, testScenario, AlgorithmOperation.Packing);

		this.Fixture.AssertResult(testScenario, result);
	}

	[Theory]
	[MemberData(nameof(BischoffSuite.TheoryNames), MemberType = typeof(BischoffSuite))]
	public void OR_Library_Packing_WFD_v2(string scenario)
	{
		var testScenario = this.Fixture.GetScenarioByName(scenario);

		var result = this.Fixture.Run(AlgorithmFactories.WFD_v2, testScenario, AlgorithmOperation.Packing);

		this.Fixture.AssertResult(testScenario, result);
	}

	[Theory]
	[MemberData(nameof(BischoffSuite.TheoryNames), MemberType = typeof(BischoffSuite))]
	public void OR_Library_Packing_WFD_v3(string scenario)
	{
		var testScenario = this.Fixture.GetScenarioByName(scenario);

		var result = this.Fixture.Run(AlgorithmFactories.WFD_v3, testScenario, AlgorithmOperation.Packing);

		this.Fixture.AssertResult(testScenario, result);
	}

	[Theory]
	[MemberData(nameof(BischoffSuite.TheoryNames), MemberType = typeof(BischoffSuite))]
	public void OR_Library_Packing_BFD_v1(string scenario)
	{
		var testScenario = this.Fixture.GetScenarioByName(scenario);

		var result = this.Fixture.Run(AlgorithmFactories.BFD_v1, testScenario, AlgorithmOperation.Packing);

		this.Fixture.AssertResult(testScenario, result);
	}

	[Theory]
	[MemberData(nameof(BischoffSuite.TheoryNames), MemberType = typeof(BischoffSuite))]
	public void OR_Library_Packing_BFD_v2(string scenario)
	{
		var testScenario = this.Fixture.GetScenarioByName(scenario);

		var result = this.Fixture.Run(AlgorithmFactories.BFD_v2, testScenario, AlgorithmOperation.Packing);

		this.Fixture.AssertResult(testScenario, result);
	}

	[Theory]
	[MemberData(nameof(BischoffSuite.TheoryNames), MemberType = typeof(BischoffSuite))]
	public void OR_Library_Packing_BFD_v3(string scenario)
	{
		var testScenario = this.Fixture.GetScenarioByName(scenario);

		var result = this.Fixture.Run(AlgorithmFactories.BFD_v3, testScenario, AlgorithmOperation.Packing);

		this.Fixture.AssertResult(testScenario, result);
	}

	[Theory]
	[MemberData(nameof(BischoffSuite.TheoryNames), MemberType = typeof(BischoffSuite))]
	public void OR_Library_Packing_AP_v1(string scenario)
	{
		var testScenario = this.Fixture.GetScenarioByName(scenario);

		var result = this.Fixture.Run(AlgorithmFactories.AP_v1, testScenario, AlgorithmOperation.Packing);

		this.Fixture.AssertResult(testScenario, result);
	}

	[Theory]
	[MemberData(nameof(BischoffSuite.TheoryNames), MemberType = typeof(BischoffSuite))]
	public void OR_Library_Packing_AP_v2(string scenario)
	{
		var testScenario = this.Fixture.GetScenarioByName(scenario);

		var result = this.Fixture.Run(AlgorithmFactories.AP_v2, testScenario, AlgorithmOperation.Packing);

		this.Fixture.AssertResult(testScenario, result);
	}

	[Theory]
	[MemberData(nameof(BischoffSuite.TheoryNames), MemberType = typeof(BischoffSuite))]
	public void OR_Library_Packing_AP_v3(string scenario)
	{
		var testScenario = this.Fixture.GetScenarioByName(scenario);

		var result = this.Fixture.Run(AlgorithmFactories.AP_v3, testScenario, AlgorithmOperation.Packing);

		this.Fixture.AssertResult(testScenario, result);
	}

	[Theory]
	[MemberData(nameof(BischoffSuite.TheoryNames), MemberType = typeof(BischoffSuite))]
	public void OR_Library_Packing_EPFFD_v1(string scenario)
	{
		var testScenario = this.Fixture.GetScenarioByName(scenario);

		var result = this.Fixture.Run(AlgorithmFactories.EPFFD_v1, testScenario, AlgorithmOperation.Packing);

		this.Fixture.AssertResult(testScenario, result);
	}

	[Theory]
	[MemberData(nameof(BischoffSuite.TheoryNames), MemberType = typeof(BischoffSuite))]
	public void OR_Library_Packing_EPBFD_v1(string scenario)
	{
		var testScenario = this.Fixture.GetScenarioByName(scenario);

		var result = this.Fixture.Run(AlgorithmFactories.EPBFD_v1, testScenario, AlgorithmOperation.Packing);

		this.Fixture.AssertResult(testScenario, result);
	}

	[Theory]
	[MemberData(nameof(BischoffSuite.TheoryNames), MemberType = typeof(BischoffSuite))]
	public void OR_Library_Packing_EBAFIT_v1(string scenario)
	{
		var testScenario = this.Fixture.GetScenarioByName(scenario);

		var result = this.Fixture.Run(AlgorithmFactories.EBAFIT_v1, testScenario, AlgorithmOperation.Packing);

		this.Fixture.AssertResult(testScenario, result);
	}
}
