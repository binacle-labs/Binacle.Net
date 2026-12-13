using Binacle.Lib.GuardClauses;
using Binacle.Lib.Abstractions.Algorithms;

namespace Binacle.Lib.Algorithms;

internal partial class ExtremePointFirstFitDecreasing_v1<TBin, TItem> : IPackingAlgorithm
	where TBin : class, IWithID, IWithReadOnlyDimensions
	where TItem : class, IWithID, IWithReadOnlyDimensions, IWithQuantity
{
	public Algorithm Algorithm => Algorithm.EPFFD;
	public int Version => 1;

	internal const int DefaultMinimumSupportPercent = 0;

	// Share of an item's base that must rest on other items' tops. 0 means any touch.
	private readonly int minimumSupportPercent;
	private readonly Bin bin;
	private readonly Item[] items;
	private readonly int totalItemsVolume;

	internal ExtremePointFirstFitDecreasing_v1(TBin bin, IList<TItem> items, int minimumSupportPercent = DefaultMinimumSupportPercent)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(minimumSupportPercent);
		ArgumentOutOfRangeException.ThrowIfGreaterThan(minimumSupportPercent, 100);
		this.minimumSupportPercent = minimumSupportPercent;

		Guard.Against
			.Null(bin)
			.ZeroOrNegativeDimensions(bin)
			.NullOrEmpty(items);

		this.bin = new Bin(bin);

		// Not covered by the dimension guards above: Volume is an unchecked int multiply, so three
		// positive dimensions can still overflow into zero or negative.
		Guard.Against
			.ZeroOrNegativeVolume(this.bin);

		var totalItemCount = 0;
		for (int i = 0; i < items.Count; i++)
		{
			var item = items[i];

			Guard.Against
				.ZeroOrNegativeDimensions(item)
				.ZeroOrNegativeQuantity(item);

			totalItemCount += items[i].Quantity;
		}

		this.items = new Item[totalItemCount];
		totalItemCount = 0;
		for (int i = 0; i < items.Count; i++)
		{
			var incomingItem = items[i];
			var incomingItemVolume = incomingItem.CalculateVolume();
			var incomingItemLongestDimension = incomingItem.CalculateLongestDimension();

			for (var quantity = 1; quantity <= incomingItem.Quantity; quantity++)
			{
				this.items[totalItemCount] = new Item(incomingItem, incomingItemVolume, incomingItemLongestDimension);
				this.totalItemsVolume += incomingItemVolume;

				totalItemCount++;
			}
		}

	}
}
