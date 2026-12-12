using FluentValidation;
using safeusa.application.Feature.itemFeature.request.Commands;

namespace safeusa.application.Feature.itemFeature.Validation
{
    // ValidationBehaviour validates the MediatR request, so each command gets a validator that reuses the DTO rules.

    public class createItemCommandValidator : AbstractValidator<createItemCommand>
    {
        public createItemCommandValidator()
        {
            RuleFor(x => x.itemDTO).NotNull().SetValidator(new setItemDTOValidator());
        }
    }

    public class updateItemCommandValidator : AbstractValidator<updateItemCommand>
    {
        public updateItemCommandValidator()
        {
            RuleFor(x => x.PublicId).NotEmpty();
            RuleFor(x => x.itemDTO).NotNull().SetValidator(new setItemDTOValidator());
        }
    }
}
