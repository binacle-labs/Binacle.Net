using Binacle.Lib.Abstractions.Algorithms;

namespace Binacle.Lib.PackingEfficiency;

internal sealed record MeasuredAlgorithm(string Family, int Version, TestAlgorithmFactory<IPackingAlgorithm> Create)
{
	public string Key => $"{this.Family}_v{this.Version}";
}

// What the runner packs and what each report shows. Every list is written out by hand.
internal static class Algorithms
{
	public static readonly MeasuredAlgorithm FFD_v1 = new("FFD", 1, AlgorithmFactories.FFD_v1);
	public static readonly MeasuredAlgorithm FFD_v2 = new("FFD", 2, AlgorithmFactories.FFD_v2);
	public static readonly MeasuredAlgorithm WFD_v1 = new("WFD", 1, AlgorithmFactories.WFD_v1);
	public static readonly MeasuredAlgorithm WFD_v2 = new("WFD", 2, AlgorithmFactories.WFD_v2);
	public static readonly MeasuredAlgorithm WFD_v3 = new("WFD", 3, AlgorithmFactories.WFD_v3);
	public static readonly MeasuredAlgorithm BFD_v1 = new("BFD", 1, AlgorithmFactories.BFD_v1);
	public static readonly MeasuredAlgorithm BFD_v2 = new("BFD", 2, AlgorithmFactories.BFD_v2);
	public static readonly MeasuredAlgorithm BFD_v3 = new("BFD", 3, AlgorithmFactories.BFD_v3);
	public static readonly MeasuredAlgorithm AP_v1 = new("AP", 1, AlgorithmFactories.AP_v1);
	public static readonly MeasuredAlgorithm AP_v2 = new("AP", 2, AlgorithmFactories.AP_v2);

	// Every version the runner packs.
	public static readonly MeasuredAlgorithm[] All =
		[FFD_v1, FFD_v2, WFD_v1, WFD_v2, WFD_v3, BFD_v1, BFD_v2, BFD_v3, AP_v1, AP_v2];

	// packing-efficiency.md: one column each, in this order, and what Best and Margin compare.
	public static readonly MeasuredAlgorithm[] PackingEfficiency =
		[FFD_v2, WFD_v2, BFD_v2, AP_v2];

	// version-parity.md: one section each, comparing the versions listed.
	public static readonly MeasuredAlgorithm[][] VersionParity =
	[
		[FFD_v1, FFD_v2],
		[WFD_v1, WFD_v2, WFD_v3],
		[BFD_v1, BFD_v2, BFD_v3],
		[AP_v1, AP_v2]
	];
}
