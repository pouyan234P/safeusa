using FluentValidation;
using safeusa.application.Feature.recallFeature.request.Queries;

namespace safeusa.application.Feature.recallFeature.Validation
{
    public class lookupFdaDrugRecallsRequestValidator : AbstractValidator<lookupFdaDrugRecallsRequest>
    {
        public lookupFdaDrugRecallsRequestValidator()
        {
            RuleFor(x => x.Text).NotEmpty().MinimumLength(3).MaximumLength(100).OverridePropertyName("text")
                .WithMessage("Give a medicine name, brand, company or NDC of 3 to 100 characters.");
        }
    }
}
