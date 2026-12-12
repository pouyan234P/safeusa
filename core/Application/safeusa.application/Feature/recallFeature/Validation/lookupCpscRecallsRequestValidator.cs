using FluentValidation;
using safeusa.application.Feature.recallFeature.request.Queries;

namespace safeusa.application.Feature.recallFeature.Validation
{
    public class lookupCpscRecallsRequestValidator : AbstractValidator<lookupCpscRecallsRequest>
    {
        public lookupCpscRecallsRequestValidator()
        {
            RuleFor(x => x)
                .Must(x => !string.IsNullOrWhiteSpace(x.Upc) || !string.IsNullOrWhiteSpace(x.Model) || !string.IsNullOrWhiteSpace(x.ProductName))
                .WithMessage("Give a upc, a model or a productName.");
            RuleFor(x => x.ProductName).MinimumLength(3).When(x => !string.IsNullOrWhiteSpace(x.ProductName))
                .WithMessage("productName must be at least 3 characters.");
            RuleFor(x => x.Upc).MaximumLength(20);
            RuleFor(x => x.Model).MaximumLength(50);
            RuleFor(x => x.ProductName).MaximumLength(100);
        }
    }
}
