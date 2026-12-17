using Binacle.Data;

namespace Binacle.Lib.DataGenerator;

// A source family: its collection keys, the provider call that reads one, and the lib/data subfolder to write
// into. Each key is one source file.
internal sealed record SourceFamily(
	string[] Keys,
	Func<string, IEnumerable<Scenario>> Read,
	string DestinationFolder);

// One row this tool writes: the source problem as written, plus what each algorithm returned.
// Each Results value is "<packing status> <fill> <fitting status> <fill>".
internal sealed class DataScenario
{
	public required string Name { get; init; }
	public required string Bin { get; init; }
	public required string Metrics { get; init; }
	public required Dictionary<string, string> Results { get; init; }
	public required string[] Items { get; init; }
}
