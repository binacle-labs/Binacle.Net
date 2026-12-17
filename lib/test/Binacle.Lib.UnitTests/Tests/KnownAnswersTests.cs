using KnownAnswers = Binacle.Lib.Data.Algorithms.KnownAnswers.DataProvider;

namespace Binacle.Lib.UnitTests;

[Trait("Scenario Tests", "Packing results that are known by arithmetic.")]
public class KnownAnswersTests : IClassFixture<CommonTestingFixture>
{
	private CommonTestingFixture Fixture { get; }
	public KnownAnswersTests(CommonTestingFixture fixture)
	{
		this.Fixture = fixture;
	}

	[Theory]
	[MemberData(nameof(KnownAnswers.TheoryNames), MemberType = typeof(KnownAnswers))]
	public void KnownAnswers_Packing_FFD_v1(string scenario)
	{
		var testScenario = this.Fixture.GetKnownAnswerByName(scenario);

		var result = this.Fixture.Run(AlgorithmFactories.FFD_v1, testScenario, AlgorithmOperation.Packing);

		this.Fixture.AssertKnownAnswer(testScenario, result);
	}

	[Theory]
	[MemberData(nameof(KnownAnswers.TheoryNames), MemberType = typeof(KnownAnswers))]
	public void KnownAnswers_Packing_FFD_v2(string scenario)
	{
		var testScenario = this.Fixture.GetKnownAnswerByName(scenario);

		var result = this.Fixture.Run(AlgorithmFactories.FFD_v2, testScenario, AlgorithmOperation.Packing);

		this.Fixture.AssertKnownAnswer(testScenario, result);
	}

	[Theory]
	[MemberData(nameof(KnownAnswers.TheoryNames), MemberType = typeof(KnownAnswers))]
	public void KnownAnswers_Packing_WFD_v1(string scenario)
	{
		var testScenario = this.Fixture.GetKnownAnswerByName(scenario);

		var result = this.Fixture.Run(AlgorithmFactories.WFD_v1, testScenario, AlgorithmOperation.Packing);

		this.Fixture.AssertKnownAnswer(testScenario, result);
	}

	[Theory]
	[MemberData(nameof(KnownAnswers.TheoryNames), MemberType = typeof(KnownAnswers))]
	public void KnownAnswers_Packing_WFD_v2(string scenario)
	{
		var testScenario = this.Fixture.GetKnownAnswerByName(scenario);

		var result = this.Fixture.Run(AlgorithmFactories.WFD_v2, testScenario, AlgorithmOperation.Packing);

		this.Fixture.AssertKnownAnswer(testScenario, result);
	}

	[Theory]
	[MemberData(nameof(KnownAnswers.TheoryNames), MemberType = typeof(KnownAnswers))]
	public void KnownAnswers_Packing_WFD_v3(string scenario)
	{
		var testScenario = this.Fixture.GetKnownAnswerByName(scenario);

		var result = this.Fixture.Run(AlgorithmFactories.WFD_v3, testScenario, AlgorithmOperation.Packing);

		this.Fixture.AssertKnownAnswer(testScenario, result);
	}

	[Theory]
	[MemberData(nameof(KnownAnswers.TheoryNames), MemberType = typeof(KnownAnswers))]
	public void KnownAnswers_Packing_BFD_v1(string scenario)
	{
		var testScenario = this.Fixture.GetKnownAnswerByName(scenario);

		var result = this.Fixture.Run(AlgorithmFactories.BFD_v1, testScenario, AlgorithmOperation.Packing);

		this.Fixture.AssertKnownAnswer(testScenario, result);
	}

	[Theory]
	[MemberData(nameof(KnownAnswers.TheoryNames), MemberType = typeof(KnownAnswers))]
	public void KnownAnswers_Packing_BFD_v2(string scenario)
	{
		var testScenario = this.Fixture.GetKnownAnswerByName(scenario);

		var result = this.Fixture.Run(AlgorithmFactories.BFD_v2, testScenario, AlgorithmOperation.Packing);

		this.Fixture.AssertKnownAnswer(testScenario, result);
	}

	[Theory]
	[MemberData(nameof(KnownAnswers.TheoryNames), MemberType = typeof(KnownAnswers))]
	public void KnownAnswers_Packing_BFD_v3(string scenario)
	{
		var testScenario = this.Fixture.GetKnownAnswerByName(scenario);

		var result = this.Fixture.Run(AlgorithmFactories.BFD_v3, testScenario, AlgorithmOperation.Packing);

		this.Fixture.AssertKnownAnswer(testScenario, result);
	}

	[Theory]
	[MemberData(nameof(KnownAnswers.TheoryNames), MemberType = typeof(KnownAnswers))]
	public void KnownAnswers_Packing_AP_v1(string scenario)
	{
		var testScenario = this.Fixture.GetKnownAnswerByName(scenario);

		var result = this.Fixture.Run(AlgorithmFactories.AP_v1, testScenario, AlgorithmOperation.Packing);

		this.Fixture.AssertKnownAnswer(testScenario, result);
	}

	[Theory]
	[MemberData(nameof(KnownAnswers.TheoryNames), MemberType = typeof(KnownAnswers))]
	public void KnownAnswers_Packing_AP_v2(string scenario)
	{
		var testScenario = this.Fixture.GetKnownAnswerByName(scenario);

		var result = this.Fixture.Run(AlgorithmFactories.AP_v2, testScenario, AlgorithmOperation.Packing);

		this.Fixture.AssertKnownAnswer(testScenario, result);
	}

	[Theory]
	[MemberData(nameof(KnownAnswers.TheoryNames), MemberType = typeof(KnownAnswers))]
	public void KnownAnswers_Packing_AP_v3(string scenario)
	{
		var testScenario = this.Fixture.GetKnownAnswerByName(scenario);

		var result = this.Fixture.Run(AlgorithmFactories.AP_v3, testScenario, AlgorithmOperation.Packing);

		this.Fixture.AssertKnownAnswer(testScenario, result);
	}

	[Theory]
	[MemberData(nameof(KnownAnswers.TheoryNames), MemberType = typeof(KnownAnswers))]
	public void KnownAnswers_Packing_EPFFD_v1(string scenario)
	{
		var testScenario = this.Fixture.GetKnownAnswerByName(scenario);

		var result = this.Fixture.Run(AlgorithmFactories.EPFFD_v1, testScenario, AlgorithmOperation.Packing);

		this.Fixture.AssertKnownAnswer(testScenario, result);
	}

	[Theory]
	[MemberData(nameof(KnownAnswers.TheoryNames), MemberType = typeof(KnownAnswers))]
	public void KnownAnswers_Packing_EPBFD_v1(string scenario)
	{
		var testScenario = this.Fixture.GetKnownAnswerByName(scenario);

		var result = this.Fixture.Run(AlgorithmFactories.EPBFD_v1, testScenario, AlgorithmOperation.Packing);

		this.Fixture.AssertKnownAnswer(testScenario, result);
	}

	[Theory]
	[MemberData(nameof(KnownAnswers.TheoryNames), MemberType = typeof(KnownAnswers))]
	public void KnownAnswers_Packing_EBAFIT_v1(string scenario)
	{
		var testScenario = this.Fixture.GetKnownAnswerByName(scenario);

		var result = this.Fixture.Run(AlgorithmFactories.EBAFIT_v1, testScenario, AlgorithmOperation.Packing);

		this.Fixture.AssertKnownAnswer(testScenario, result);
	}
}
