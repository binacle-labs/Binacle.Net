using Binacle.Lib.GuardClauses;
using Binacle.Lib.Abstractions.Algorithms;

namespace Binacle.Lib.Algorithms;

internal partial class EbAfit_v1<TBin, TItem> : IPackingAlgorithm
	where TBin : class, IWithID, IWithReadOnlyDimensions
	where TItem : class, IWithID, IWithReadOnlyDimensions, IWithQuantity
{
	public Algorithm Algorithm => Algorithm.EBAFIT;
	public int Version => 1;

	private readonly Bin bin;
	private readonly Item[] items;
	private readonly int totalItemsVolume;

	// One box type per incoming item. The copies of type t are items[typeStart[t]] onwards.
	private readonly int[] typeLength;
	private readonly int[] typeWidth;
	private readonly int[] typeHeight;
	private readonly int[] typeCount;
	private readonly int[] typeStart;

	internal EbAfit_v1(TBin bin, IList<TItem> items)
	{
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
		this.typeLength = new int[items.Count];
		this.typeWidth = new int[items.Count];
		this.typeHeight = new int[items.Count];
		this.typeCount = new int[items.Count];
		this.typeStart = new int[items.Count];

		totalItemCount = 0;
		for (int i = 0; i < items.Count; i++)
		{
			var incomingItem = items[i];
			var incomingItemVolume = incomingItem.CalculateVolume();
			var incomingItemLongestDimension = incomingItem.CalculateLongestDimension();

			this.typeLength[i] = incomingItem.Length;
			this.typeWidth[i] = incomingItem.Width;
			this.typeHeight[i] = incomingItem.Height;
			this.typeCount[i] = incomingItem.Quantity;
			this.typeStart[i] = totalItemCount;

			for (var quantity = 1; quantity <= incomingItem.Quantity; quantity++)
			{
				this.items[totalItemCount] = new Item(incomingItem, incomingItemVolume, incomingItemLongestDimension);
				this.totalItemsVolume += incomingItemVolume;

				totalItemCount++;
			}
		}
	}
}
