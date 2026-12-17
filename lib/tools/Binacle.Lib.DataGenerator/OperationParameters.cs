using Binacle.Lib.Abstractions.Algorithms;

namespace Binacle.Lib.DataGenerator;

// The packer's Execute takes an IOperationParameters and the lib has no concrete one.
internal sealed class OperationParameters(AlgorithmOperation operation) : IOperationParameters
{
	public AlgorithmOperation Operation { get; } = operation;
}
