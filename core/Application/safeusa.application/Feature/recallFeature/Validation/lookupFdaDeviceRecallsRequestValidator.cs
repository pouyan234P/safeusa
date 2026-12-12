using FluentValidation;
using safeusa.application.Feature.recallFeature.request.Queries;

namespace safeusa.application.Feature.recallFeature.Validation
{
    public class lookupFdaDeviceRecallsRequestValidator : AbstractValidator<lookupFdaDeviceRecallsRequest>
    {
        public lookupFdaDeviceRecallsRequestValidator()
        {
            RuleFor(x => x.Text).NotEmpty().MinimumLength(3).MaximumLength(100).OverridePropertyName("text")
                .WithMessage("Give a device name, company, model or catalog number of 3 to 100 characters.");
        }
    }
}
