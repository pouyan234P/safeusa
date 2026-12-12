using FluentValidation;
using safeusa.application.DTO;
using safeusa.domain;

namespace safeusa.application.Feature.itemFeature.Validation
{
    public class setItemDTOValidator : AbstractValidator<setItemDTO>
    {
        public setItemDTOValidator()
        {
            RuleFor(x => x.Category).IsInEnum();
            RuleFor(x => x.Name).NotEmpty().MaximumLength(120);
            RuleFor(x => x.Brand).MaximumLength(100);
            RuleFor(x => x.Model).MaximumLength(100);
            RuleFor(x => x.Year)
                .InclusiveBetween(1900, DateTime.UtcNow.Year + 1)
                .When(x => x.Year is not null);
            RuleFor(x => x.Vin)
                .Must(Vin.IsValid).WithMessage("VIN must be 17 characters and cannot contain I, O or Q.")
                .When(x => !string.IsNullOrWhiteSpace(x.Vin));
            RuleFor(x => x.Upc)
                .Matches(@"^\d{8,14}$").WithMessage("UPC must be 8 to 14 digits.")
                .When(x => !string.IsNullOrWhiteSpace(x.Upc));
            RuleFor(x => x.ModelNumber).MaximumLength(100);
            RuleFor(x => x.SerialNumber).MaximumLength(100);
            RuleFor(x => x.ManufactureDate)
                .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow))
                .When(x => x.ManufactureDate is not null)
                .WithMessage("Manufacture date can't be in the future.");
        }
    }
}
