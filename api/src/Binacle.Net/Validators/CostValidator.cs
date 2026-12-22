using Binacle.Lib.Abstractions;
using FluentValidation;

namespace Binacle.Net.Validators;

internal class CostValidator : AbstractValidator<IWithReadOnlyCost>
{
	public CostValidator()
	{
		RuleFor(x => x.Cost)
			.GreaterThanOrEqualTo(0);
	}
}
