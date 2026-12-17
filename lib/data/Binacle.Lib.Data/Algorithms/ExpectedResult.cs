using System.Globalization;
using Binacle.Lib.Data.Algorithms.Helpers;

namespace Binacle.Lib.Data.Algorithms;

// What one operation should return: the status, its early-exit reason and the fill.
public sealed record ExpectedResult(OperationResultStatus Status, EarlyExitReason EarlyExitReason, decimal Fill)
{
	// "<Status>[-<EarlyExitReason>]" and "<fill>", e.g. "PartiallyPacked" and "80.95".
	internal static ExpectedResult Parse(string status, string fill, string scenarioName)
	{
		var (parsedStatus, earlyExitReason) = OperationResultStatusHelper.ParseFromCompactString(status);
		if (!decimal.TryParse(fill, NumberStyles.Number, CultureInfo.InvariantCulture, out var parsedFill))
		{
			throw new ArgumentException($"Invalid fill in scenario {scenarioName}. Value {fill} should be a number.");
		}

		return new ExpectedResult(parsedStatus, earlyExitReason, parsedFill);
	}
}
