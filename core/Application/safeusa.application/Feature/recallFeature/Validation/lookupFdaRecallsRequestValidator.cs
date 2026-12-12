using FluentValidation;
using safeusa.application.Feature.recallFeature.request.Queries;

namespace safeusa.application.Feature.recallFeature.Validation
{
    public class lookupFdaRecallsRequestValidator : AbstractValidator<lookupFdaRecallsRequest>
    {
        public lookupFdaRecallsRequestValidator()
        {
            RuleFor(x => x.Text).NotEmpty().MinimumLength(3).MaximumLength(100).OverridePropertyName("text")
                .WithMessage("Give a brand, product name or UPC of 3 to 100 characters.");
        }
    }
}
