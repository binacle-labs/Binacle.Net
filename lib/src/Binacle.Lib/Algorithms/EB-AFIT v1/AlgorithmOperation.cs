using Binacle.Lib.ExtensionMethods;

namespace Binacle.Lib.Algorithms;

// Baltacioglu, 2001. Each turn of the bin, with each starting layer thickness, is one run from an empty bin.
// Only the best run's turn and thickness are kept; that run is done again at the end to place the items.
internal partial class EbAfit_v1<TBin, TItem>
{
	// The bin's sides, in the order each is tried as Up.
	private static readonly (int X, int Up, int Depth)[] TurnAxes =
	[
		(0, 2, 1), (1, 2, 0), (0, 1, 2), (2, 1, 0), (1, 0, 2), (2, 0, 1)
	];

	// The state of the run in progress.
	private readonly List<Step> steps = new();
	private int[] remaining = [];
	private Turn turn;
	private int packedCount;
	private long packedVolume;
	private bool placing;

	public OperationResult Execute(IOperationParameters parameters)
	{
		var resultBuilder = this.CreateResultBuilder<Bin, Item>(
			this.bin,
			this.items.Length,
			this.totalItemsVolume,
			parameters
		);

		if (parameters.Operation == AlgorithmOperation.Fitting)
		{
			if (this.totalItemsVolume > this.bin.Volume)
			{
				return resultBuilder
					.WithUnpackedItems(this.items.Where(x => !x.IsPacked))
					.EarlyExit(EarlyExitReason.ContainerVolumeExceeded);
			}

			var itemsNotFittingDueToLongestDimension = this.items.Where(x => x.LongestDimension > this.bin.LongestDimension);
			if (itemsNotFittingDueToLongestDimension.Any())
			{
				return resultBuilder
					.WithUnpackedItems(this.items.Where(x => !x.IsPacked))
					.EarlyExit(EarlyExitReason.ContainerDimensionExceeded);
			}
		}

		// When fitting, a run that leaves more empty space than this can no longer pack every item.
		var spareVolume = parameters.Operation == AlgorithmOperation.Fitting
			? (long)this.bin.Volume - this.totalItemsVolume
			: long.MaxValue;

		this.remaining = new int[this.typeCount.Length];

		if (this.Search(spareVolume, out var bestTurn, out var bestThickness))
		{
			this.placing = true;
			this.Run(bestTurn, bestThickness, spareVolume);
		}

		return resultBuilder
			.WithPackedItems(this.items.Where(x => x.IsPacked))
			.WithUnpackedItems(this.items.Where(x => !x.IsPacked))
			.Complete();
	}

	private bool Search(long spareVolume, out Turn bestTurn, out int bestThickness)
	{
		bestTurn = default;
		bestThickness = 0;
		var bestVolume = 0L;

		foreach (var turn in this.Turns())
		{
			foreach (var thickness in this.StartThicknesses(turn))
			{
				this.Run(turn, thickness, spareVolume);

				if (this.packedVolume > bestVolume)
				{
					bestVolume = this.packedVolume;
					bestTurn = turn;
					bestThickness = thickness;
				}

				if (this.packedCount == this.items.Length || this.packedVolume == this.bin.Volume)
					return true;
			}
		}

		return bestVolume > 0;
	}

	// Turns that give the same sizes pack the same, so each is tried once.
	private List<Turn> Turns()
	{
		Span<int> sizes = [this.bin.Length, this.bin.Width, this.bin.Height];
		var turns = new List<Turn>(TurnAxes.Length);
		foreach (var axes in TurnAxes)
		{
			var turn = new Turn(axes.X, axes.Up, axes.Depth, sizes[axes.X], sizes[axes.Up], sizes[axes.Depth]);
			if (!turns.Exists(x => x.SameSizeAs(turn)))
				turns.Add(turn);
		}
		return turns;
	}

	// Every side of every box that can stand as a layer in this turn, best score first. Equal scores keep
	// the order they were found in.
	private List<int> StartThicknesses(Turn turn)
	{
		this.turn = turn;
		Array.Copy(this.typeCount, this.remaining, this.typeCount.Length);

		var candidates = new List<(int Thickness, long Score)>();
		for (var t = 0; t < this.typeCount.Length; t++)
		{
			for (var side = 0; side < 3; side++)
			{
				if (!this.FitsStanding(t, side, turn.SizeUp))
					continue;

				var thickness = this.Side(t, side);
				if (candidates.Exists(x => x.Thickness == thickness))
					continue;

				candidates.Add((thickness, this.Score(thickness)));
			}
		}

		return candidates.OrderBy(x => x.Score).Select(x => x.Thickness).ToList();
	}

	private void Run(Turn turn, int startThickness, long spareVolume)
	{
		this.turn = turn;
		Array.Copy(this.typeCount, this.remaining, this.typeCount.Length);
		this.packedCount = 0;
		this.packedVolume = 0;

		var floor = 0;
		var thickness = startThickness;
		while (thickness > 0)
		{
			var packedBefore = this.packedCount;
			floor = this.PackLayer(floor, thickness);

			if (this.packedCount == this.items.Length || this.packedCount == packedBefore)
				return;

			// Nothing goes below a finished layer's top, so its empty space stays empty.
			if ((long)floor * turn.SizeX * turn.SizeDepth - this.packedVolume > spareVolume)
				return;

			thickness = this.NextThickness(turn.SizeUp - floor);
		}
	}

	// Returns the top of the layer.
	private int PackLayer(int floor, int thickness)
	{
		thickness = this.FillLayer(floor, thickness, this.turn.SizeDepth, this.turn.SizeUp - floor, out var thicknessBeforeRaise, out var raiseDepth);

		// A taller box raised the layer. Everything in front of where that happened is no taller than the
		// layer was, so the space above it is free for a thin layer of its own.
		if (raiseDepth > 0)
		{
			var extra = thickness - thicknessBeforeRaise;
			this.FillLayer(floor + thicknessBeforeRaise, extra, raiseDepth, extra, out _, out _);
		}

		return floor + thickness;
	}

	// Fills one layer up to depth and returns its thickness, which a taller box may have raised.
	private int FillLayer(int floor, int thickness, int depth, int maxHeight, out int thicknessBeforeRaise, out int raiseDepth)
	{
		thicknessBeforeRaise = thickness;
		raiseDepth = -1;

		this.steps.Clear();
		this.steps.Add(new Step(this.turn.SizeX, 0));

		while (this.packedCount < this.items.Length)
		{
			var i = this.ShallowestStep();
			var step = this.steps[i];
			if (step.Depth >= depth)
				break;

			var left = i > 0 ? this.steps[i - 1].Right : 0;
			var width = step.Right - left;
			var room = depth - step.Depth;

			this.FindBox(width, thickness, maxHeight, this.Notch(i, room), room, out var fit, out var tall);

			Candidate box;
			if (fit.Found)
			{
				box = fit;
			}
			else if (tall.Found && this.steps.Count == 1)
			{
				if (raiseDepth < 0)
				{
					thicknessBeforeRaise = thickness;
					raiseDepth = step.Depth;
				}
				thickness = tall.Up;
				box = tall;
			}
			else if (this.steps.Count == 1)
			{
				break;
			}
			else
			{
				this.SkipStep(i);
				continue;
			}

			this.Place(box, left, floor, step.Depth);

			if (box.X == width)
				this.steps[i] = new Step(step.Right, step.Depth + box.Depth);
			else
				this.steps.Insert(i, new Step(left + box.X, step.Depth + box.Depth));

			this.MergeSteps();
		}

		return thickness;
	}

	// The shallowest step, the leftmost of equals.
	private int ShallowestStep()
	{
		var shallowest = 0;
		for (var i = 1; i < this.steps.Count; i++)
		{
			if (this.steps[i].Depth < this.steps[shallowest].Depth)
				shallowest = i;
		}
		return shallowest;
	}

	// How far the step sits back from its nearest neighbour. With no neighbour, the room to the back.
	private int Notch(int i, int room)
	{
		var notch = int.MaxValue;
		if (i > 0)
			notch = this.steps[i - 1].Depth - this.steps[i].Depth;
		if (i < this.steps.Count - 1)
			notch = Math.Min(notch, this.steps[i + 1].Depth - this.steps[i].Depth);
		return notch == int.MaxValue ? room : notch;
	}

	// No box fits the step: it stays empty, brought level with its shallower neighbour.
	private void SkipStep(int i)
	{
		var depth = int.MaxValue;
		if (i > 0)
			depth = this.steps[i - 1].Depth;
		if (i < this.steps.Count - 1)
			depth = Math.Min(depth, this.steps[i + 1].Depth);

		this.steps[i] = new Step(this.steps[i].Right, depth);
		this.MergeSteps();
	}

	private void MergeSteps()
	{
		for (var i = this.steps.Count - 2; i >= 0; i--)
		{
			if (this.steps[i].Depth == this.steps[i + 1].Depth)
				this.steps.RemoveAt(i);
		}
	}

	// The best box no taller than the layer, and the best one taller than it but still under maxHeight.
	private void FindBox(int width, int thickness, int maxHeight, int notch, int room, out Candidate fit, out Candidate tall)
	{
		fit = default;
		tall = default;

		for (var t = 0; t < this.remaining.Length; t++)
		{
			if (this.remaining[t] == 0)
				continue;

			var a = this.typeLength[t];
			var b = this.typeWidth[t];
			var c = this.typeHeight[t];

			Consider(t, a, b, c, width, thickness, maxHeight, notch, room, ref fit, ref tall);
			Consider(t, a, c, b, width, thickness, maxHeight, notch, room, ref fit, ref tall);
			Consider(t, b, a, c, width, thickness, maxHeight, notch, room, ref fit, ref tall);
			Consider(t, b, c, a, width, thickness, maxHeight, notch, room, ref fit, ref tall);
			Consider(t, c, a, b, width, thickness, maxHeight, notch, room, ref fit, ref tall);
			Consider(t, c, b, a, width, thickness, maxHeight, notch, room, ref fit, ref tall);
		}
	}

	private static void Consider(int type, int x, int up, int depth, int width, int thickness, int maxHeight, int notch, int room, ref Candidate fit, ref Candidate tall)
	{
		if (x > width || up > maxHeight || depth > room)
			return;

		var candidate = new Candidate(type, x, up, depth, Math.Abs(thickness - up), width - x, Math.Abs(notch - depth));

		if (up <= thickness)
		{
			if (!fit.Found || candidate.IsBetterThan(fit))
				fit = candidate;
		}
		else if (!tall.Found || candidate.IsBetterThan(tall))
		{
			tall = candidate;
		}
	}

	private void Place(Candidate box, int x, int floor, int depth)
	{
		var copy = this.typeCount[box.Type] - this.remaining[box.Type];
		this.remaining[box.Type]--;
		this.packedCount++;
		this.packedVolume += (long)box.X * box.Up * box.Depth;

		if (!this.placing)
			return;

		var position = this.turn.ToBin(x, floor, depth);
		var size = this.turn.ToBin(box.X, box.Up, box.Depth);
		this.items[this.typeStart[box.Type] + copy].Pack(position, size.X, size.Y, size.Z);
	}

	// The lowest-scoring side, among the boxes left, that can stand as a layer in the height left.
	// 0 when none can.
	private int NextThickness(int heightLeft)
	{
		var best = 0;
		var bestScore = long.MaxValue;
		for (var t = 0; t < this.remaining.Length; t++)
		{
			if (this.remaining[t] == 0)
				continue;

			for (var side = 0; side < 3; side++)
			{
				if (!this.FitsStanding(t, side, heightLeft))
					continue;

				var thickness = this.Side(t, side);
				var score = this.Score(thickness);
				if (score < bestScore)
				{
					best = thickness;
					bestScore = score;
				}
			}
		}
		return best;
	}

	// How far the boxes left are from a layer this thick: for each, the gap to its nearest side.
	// Lower means a flatter layer.
	private long Score(int thickness)
	{
		var score = 0L;
		for (var t = 0; t < this.remaining.Length; t++)
		{
			if (this.remaining[t] == 0)
				continue;

			var gap = Math.Min(
				Math.Abs(this.typeLength[t] - thickness),
				Math.Min(Math.Abs(this.typeWidth[t] - thickness), Math.Abs(this.typeHeight[t] - thickness)));
			score += (long)this.remaining[t] * gap;
		}
		return score;
	}

	// Whether a box of this type, with this side up, fits the turned bin's floor and the height given.
	private bool FitsStanding(int type, int side, int height)
	{
		if (this.Side(type, side) > height)
			return false;

		var a = this.Side(type, (side + 1) % 3);
		var b = this.Side(type, (side + 2) % 3);
		return (a <= this.turn.SizeX && b <= this.turn.SizeDepth)
			|| (b <= this.turn.SizeX && a <= this.turn.SizeDepth);
	}

	private int Side(int type, int side) => side switch
	{
		0 => this.typeLength[type],
		1 => this.typeWidth[type],
		_ => this.typeHeight[type]
	};
}
