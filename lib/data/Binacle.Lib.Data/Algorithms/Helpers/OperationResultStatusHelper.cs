namespace Binacle.Lib.Data.Algorithms.Helpers;

internal static class OperationResultStatusHelper
{
	// "<Status>" or "<Status>-<EarlyExitReason>", e.g. "EarlyExit-ContainerDimensionExceeded".
	public static (OperationResultStatus Status, EarlyExitReason EarlyExitReason) ParseFromCompactString(
		string compactString)
	{
		if (!compactString.Contains('-'))
		{
			if (!Enum.TryParse(compactString, out OperationResultStatus parsedStatus))
			{
				throw new ArgumentException(
					$"Invalid Operation Result Status format. Value {compactString} should be a valid OperationResultStatus.");
			}

			return (parsedStatus, EarlyExitReason.None);
		}

		var parts = compactString.Split('-');
		if (parts.Length != 2)
		{
			throw new ArgumentException(
				$"Invalid format. Value {compactString} should have format '{{Operation Result Status}}-{{Early Exit Reason}}'.");
		}

		if (!Enum.TryParse(parts[0], out OperationResultStatus status))
		{
			throw new ArgumentException(
				$"Invalid Operation Result Status format. Value {compactString} should be a valid OperationResultStatus.");
		}

		if (!Enum.TryParse(parts[1], out EarlyExitReason earlyExitReason))
		{
			throw new ArgumentException(
				$"Invalid Early Exit Reason format. Value {compactString} should be a valid EarlyExitReason.");
		}

		return (status, earlyExitReason);
	}
}
