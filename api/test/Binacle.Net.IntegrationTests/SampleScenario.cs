namespace Binacle.Net.IntegrationTests;

// The problem each endpoint's behaviour tests send. Every slab is as long and wide as the bin, so it can only
// lie flat, and the slabs stack to the bin's height: every algorithm packs all of them and fills the bin.
// Its bin is the one bin of the biscoff-suite preset, so every route, custom or preset, answers in that bin.
public static class SampleScenario
{
	public const string PresetKey = PresetKeys.BiscoffSuite;

	// The preset names its bin by its dimensions.
	public const string BinId = "587x233x220";
	public const int Length = 587;
	public const int Width = 233;
	public const int Height = 220;

	public static readonly (string ID, int Quantity, int Height)[] Slabs =
	[
		("slab_110", 1, 110),
		("slab_55", 2, 55),
	];

	public static int ItemsCount
		=> Slabs.Sum(x => x.Quantity);
}
