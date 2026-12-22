using Binacle.Lib.Abstractions;

namespace Binacle.Lib.Testing;

public class TestCostedBin : IWithReadOnlyID, IWithReadOnlyCost
{
	public required string ID { get; init; }
	public required decimal Cost { get; init; }
}
