
namespace Binacle.Packing;

public static class AlgorithmExtensions
{
	public static string GetAlgorithmIdentifierName(this AlgorithmInfo algorithmInfo)
	{
		return $"{algorithmInfo.Algorithm.ToShortName()}_v{algorithmInfo.Version}";
	}

	private static string ToShortName(this Algorithm algorithm)
	{
		return algorithm switch
		{
			Algorithm.FFD => $"FFD",
			Algorithm.BFD => $"BFD",
			Algorithm.WFD => $"WFD",
			Algorithm.AP => $"AP",
			Algorithm.EPFFD => $"EPFFD",
			Algorithm.EPBFD => $"EPBFD",
			Algorithm.EBAFIT => $"EBAFIT",
			_ => $"UNK"
		};
	}
}
