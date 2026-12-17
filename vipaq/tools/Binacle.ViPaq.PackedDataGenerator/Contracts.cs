using Binacle.Data;

namespace Binacle.ViPaq.PackedDataGenerator;

// A source family: its collection keys, the provider call that reads one, and the destination subfolder for
// its placed results. Each key is one source file.
internal sealed record SourceFamily(
	string[] Keys,
	Func<string, IEnumerable<Scenario>> Read,
	string DestinationFolder);

// What one family's run produced.
internal sealed record GenerationResult(int Samples, int Items);

// One placed-result row this tool writes. PascalCase keys and compact-notation strings match the test-vectors
// conventions. WidthBits is 8 if every bin dim, item dim and coord fits in a byte, else 16. No token is stored
// - it is derivable from the geometry, and its compressed bytes vary by runtime.
internal sealed class PackedSample
{
	public required string Name { get; init; }
	public required int WidthBits { get; init; }
	public required string Bin { get; init; }
	public required string[] Items { get; init; }
}
