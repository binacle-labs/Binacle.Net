using Binacle.Lib.Abstractions.Algorithms;

namespace Binacle.Lib.PackingEfficiency;

// Variant tells apart runs of one version with different settings.
internal sealed record MeasuredAlgorithm(
	string Family,
	int Version,
	TestAlgorithmFactory<IPackingAlgorithm> Create,
	string? Variant = null
)
{
	public string Key => this.Variant is null ? $"{this.Family}_v{this.Version}" : $"{this.Family}_v{this.Version}_{this.Variant}";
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
	public static readonly MeasuredAlgorithm AP_v3 = new("AP", 3, AlgorithmFactories.AP_v3);
	public static readonly MeasuredAlgorithm EPFFD_v1 = new("EPFFD", 1, AlgorithmFactories.EPFFD_v1);
	public static readonly MeasuredAlgorithm EPBFD_v1 = new("EPBFD", 1, AlgorithmFactories.EPBFD_v1);
	public static readonly MeasuredAlgorithm EBAFIT_v1 = new("EBAFIT", 1, AlgorithmFactories.EBAFIT_v1);
	public static readonly MeasuredAlgorithm AP_v2_Support50 = new("AP", 2, AlgorithmFactories.AP_v2_WithSupport(50), "support50");
	public static readonly MeasuredAlgorithm AP_v2_Support75 = new("AP", 2, AlgorithmFactories.AP_v2_WithSupport(75), "support75");
	public static readonly MeasuredAlgorithm AP_v2_Support100 = new("AP", 2, AlgorithmFactories.AP_v2_WithSupport(100), "support100");

	// Every version and setting the runner packs.
	public static readonly MeasuredAlgorithm[] All =
	[
		FFD_v1, FFD_v2,
		WFD_v1, WFD_v2, WFD_v3,
		BFD_v1, BFD_v2, BFD_v3,
		AP_v1, AP_v2, AP_v3, AP_v2_Support50, AP_v2_Support75, AP_v2_Support100,
		EPFFD_v1, EPBFD_v1,
		EBAFIT_v1
	];

	// packing-efficiency.md: one column each, in this order, and what Best and Margin compare.
	public static readonly MeasuredAlgorithm[] PackingEfficiency =
		[FFD_v2, WFD_v2, BFD_v2, AP_v2, EPFFD_v1, EPBFD_v1, EBAFIT_v1];

	// support-share.md: one column each, in this order, under the header given. BFD rests every item fully.
	public static readonly (string Header, MeasuredAlgorithm Algorithm)[] SupportShare =
	[
		("BFD", BFD_v2),
		("AP any touch", AP_v2),
		("AP 50%", AP_v2_Support50),
		("AP 75%", AP_v2_Support75),
		("AP 100%", AP_v2_Support100)
	];

	// version-parity.md: one section each, comparing the versions listed.
	public static readonly MeasuredAlgorithm[][] VersionParity =
	[
		[FFD_v1, FFD_v2],
		[WFD_v1, WFD_v2, WFD_v3],
		[BFD_v1, BFD_v2, BFD_v3],
		[AP_v1, AP_v2, AP_v3]
	];
}
