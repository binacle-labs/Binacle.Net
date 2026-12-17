using All = Binacle.Lib.Data.Algorithms.All;

namespace Binacle.Lib.UnitTests;

[Trait("Scenario Tests", "AP's stricter support shares, checked for geometry only.")]
public class SupportShareTests : IClassFixture<CommonTestingFixture>
{
	private CommonTestingFixture Fixture { get; }
	public SupportShareTests(CommonTestingFixture fixture)
	{
		this.Fixture = fixture;
	}

	// The shares the measure runs besides the default.
	private static readonly int[] shares = [50, 75, 100];

	public static IEnumerable<object[]> Cases
		=> All.Names.SelectMany(name => shares.Select(share => new object[] { name, share }));

	[Theory]
	[MemberData(nameof(Cases))]
	public void Packing_AP_v1_WithSupport(string scenario, int minimumSupportPercent)
	{
		var testScenario = this.Fixture.GetScenarioByName(scenario);

		var result = this.Fixture.Run(AlgorithmFactories.AP_v1_WithSupport(minimumSupportPercent), testScenario, AlgorithmOperation.Packing);

		this.Fixture.AssertGeometry(testScenario, result, minimumSupportPercent);
	}

	[Theory]
	[MemberData(nameof(Cases))]
	public void Packing_AP_v2_WithSupport(string scenario, int minimumSupportPercent)
	{
		var testScenario = this.Fixture.GetScenarioByName(scenario);

		var result = this.Fixture.Run(AlgorithmFactories.AP_v2_WithSupport(minimumSupportPercent), testScenario, AlgorithmOperation.Packing);

		this.Fixture.AssertGeometry(testScenario, result, minimumSupportPercent);
	}

	[Theory]
	[MemberData(nameof(Cases))]
	public void Packing_AP_v3_WithSupport(string scenario, int minimumSupportPercent)
	{
		var testScenario = this.Fixture.GetScenarioByName(scenario);

		var result = this.Fixture.Run(AlgorithmFactories.AP_v3_WithSupport(minimumSupportPercent), testScenario, AlgorithmOperation.Packing);

		this.Fixture.AssertGeometry(testScenario, result, minimumSupportPercent);
	}
}
