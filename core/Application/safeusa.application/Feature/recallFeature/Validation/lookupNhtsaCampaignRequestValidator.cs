using FluentValidation;
using safeusa.application.Feature.recallFeature.request.Queries;

namespace safeusa.application.Feature.recallFeature.Validation
{
    public class lookupNhtsaCampaignRequestValidator : AbstractValidator<lookupNhtsaCampaignRequest>
    {
        public lookupNhtsaCampaignRequestValidator()
        {
            // 2 digits (year) + V (vehicle) / E (equipment) / T (tire) / C (car seat) + 6 digits
            RuleFor(x => x.Number).Matches(@"^\s*\d{2}[VvEeTtCc]\d{6}\s*$").OverridePropertyName("number")
                .WithMessage("A campaign number looks like 24C001000: 2 digits, V, E, T or C, then 6 digits.");
        }
    }
}
