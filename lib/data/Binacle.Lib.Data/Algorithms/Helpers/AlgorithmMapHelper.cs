namespace Binacle.Lib.Data.Algorithms.Helpers;

internal static class AlgorithmMapHelper
{
	// A JSON object keyed by algorithm name. It must name every algorithm, each once.
	public static Dictionary<Algorithm, T> ParseFromMap<T>(
		IReadOnlyDictionary<string, string> byAlgorithm,
		Func<string, T> parseValue)
	{
		var parsed = new Dictionary<Algorithm, T>();
		foreach (var (name, compactString) in byAlgorithm)
		{
			// Enum.TryParse also takes a number and any value the enum does not define, so the round trip is
			// what rejects "0" and "ffd".
			if (!Enum.TryParse(name, out Algorithm algorithm) || algorithm.ToString() != name)
			{
				throw new ArgumentException(
					$"Invalid algorithm. Value {name} should be one of {string.Join(", ", Enum.GetNames<Algorithm>())}.");
			}

			if (!parsed.TryAdd(algorithm, parseValue(compactString)))
			{
				throw new ArgumentException($"Invalid format. Algorithm {algorithm} is named more than once.");
			}
		}

		var missing = Enum.GetValues<Algorithm>().Where(x => !parsed.ContainsKey(x)).ToArray();
		if (missing.Length > 0)
		{
			throw new ArgumentException(
				$"Invalid format. A map must name every algorithm. Missing {string.Join(", ", missing)}.");
		}

		return parsed;
	}
}
