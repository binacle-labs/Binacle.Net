namespace Binacle.Net.IntegrationTests;

// The sample-preset preset: five bins of different sizes, written out so the tests need no data project.
public static class SamplePreset
{
	private static readonly (string ID, int Length, int Width, int Height)[] bins =
	[
		("60x40x10", 60, 40, 10),
		("60x40x20", 60, 40, 20),
		("60x40x30", 60, 40, 30),
		("50x50x50", 50, 50, 50),
		("600x400x300", 600, 400, 300),
	];

	// The smallest by volume: an item that fits it wins a smallest-bin or best-bin selection here.
	public const string SmallestBinId = "60x40x10";

	public static IEnumerable<string> BinIds
		=> bins.Select(bin => bin.ID);

	public static List<BinOption> Bins()
		=> bins.Select(bin => new BinOption
		{
			ID = bin.ID,
			Length = bin.Length,
			Width = bin.Width,
			Height = bin.Height
		}).ToList();
}
