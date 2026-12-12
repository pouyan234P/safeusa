using FluentValidation;
using safeusa.application.DTO;
using safeusa.application.Feature.recallFeature.request.Commands;

namespace safeusa.application.Feature.recallFeature.Validation
{
    public class setRecallProductDTOValidator : AbstractValidator<setRecallProductDTO>
    {
        public setRecallProductDTOValidator()
        {
            // A product line must say *something* we can match on.
            RuleFor(x => x)
                .Must(p => !string.IsNullOrWhiteSpace(p.Upc)
                        || !string.IsNullOrWhiteSpace(p.ModelNumber)
                        || (!string.IsNullOrWhiteSpace(p.Brand) && !string.IsNullOrWhiteSpace(p.Model)))
                .WithMessage("Each product needs a UPC, a model number, or a brand and model.");

            RuleFor(x => x.Brand).MaximumLength(100);
            RuleFor(x => x.Model).MaximumLength(100);
            RuleFor(x => x.ModelNumber).MaximumLength(100);
            RuleFor(x => x.Upc)
                .Matches(@"^\d{8,14}$").WithMessage("UPC must be 8 to 14 digits.")
                .When(x => !string.IsNullOrWhiteSpace(x.Upc));
            RuleFor(x => x.ProductDescription).MaximumLength(1000);

            RuleFor(x => x.YearTo)
                .GreaterThanOrEqualTo(x => x.YearFrom)
                .When(x => x.YearFrom is not null && x.YearTo is not null)
                .WithMessage("YearTo must be the same as or after YearFrom.");
            RuleFor(x => x.ManufacturedTo)
                .GreaterThanOrEqualTo(x => x.ManufacturedFrom)
                .When(x => x.ManufacturedFrom is not null && x.ManufacturedTo is not null)
                .WithMessage("ManufacturedTo must be the same as or after ManufacturedFrom.");
        }
    }

    public class setRecallDTOValidator : AbstractValidator<setRecallDTO>
    {
        public setRecallDTOValidator()
        {
            RuleFor(x => x.Source).IsInEnum();
            RuleFor(x => x.Category).IsInEnum();
            RuleFor(x => x.RiskLevel).IsInEnum();
            RuleFor(x => x.Status).IsInEnum();
            RuleFor(x => x.ExternalId).NotEmpty().MaximumLength(64);
            RuleFor(x => x.Title).NotEmpty().MaximumLength(500);
            RuleFor(x => x.Description).NotEmpty();
            RuleFor(x => x.ManufacturerName).MaximumLength(200);
            RuleFor(x => x.DistributionStates).MaximumLength(400);
            RuleFor(x => x.SourceUrl)
                .NotEmpty().MaximumLength(1000)
                .Must(u => Uri.TryCreate(u, UriKind.Absolute, out _)).WithMessage("SourceUrl must be a full URL.");
            RuleFor(x => x.ImageUrl).MaximumLength(1000);
            RuleFor(x => x.RecallDate).NotEmpty();
            RuleFor(x => x.Products).NotEmpty().WithMessage("A recall needs at least one product.");
            RuleForEach(x => x.Products).SetValidator(new setRecallProductDTOValidator());
        }
    }

    public class createRecallCommandValidator : AbstractValidator<createRecallCommand>
    {
        public createRecallCommandValidator()
        {
            RuleFor(x => x.recallDTO).NotNull().SetValidator(new setRecallDTOValidator());
        }
    }
}
