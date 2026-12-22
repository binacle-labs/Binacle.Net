using Binacle.Net.Validators;
using FluentValidation;

namespace Binacle.Net.v4.Contracts;

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

public interface IWithBins<TBin>
	where TBin : class, IWithID, IWithDimensions
{
	List<TBin> Bins { get; set; }
}

internal class BinsValidator<TBin> : AbstractValidator<IWithBins<TBin>>
	where TBin : class, IWithID, IWithDimensions
{
	public BinsValidator()
	{
		RuleFor(x => x.Bins)
			.NotNull()
			.NotEmpty();

		RuleFor(x => x.Bins)
			.Must(x => x.Select(y => y.ID).Distinct().Count() == x.Count)
			.WithMessage("IDs in `Bins` must be unique");

		RuleForEach(x => x.Bins).ChildRules(binValidator =>
		{
			binValidator.Include(new DimensionsValidator());
			binValidator.Include(new IDValidator());
		});
	}
}
