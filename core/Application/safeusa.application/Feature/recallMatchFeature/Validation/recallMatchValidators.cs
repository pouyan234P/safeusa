using FluentValidation;
using safeusa.application.Feature.recallMatchFeature.request.Commands;
using safeusa.domain;
using safeusa.domain.enums;

namespace safeusa.application.Feature.recallMatchFeature.Validation
{
    public class resolveRecallMatchCommandValidator : AbstractValidator<resolveRecallMatchCommand>
    {
        public resolveRecallMatchCommandValidator()
        {
            RuleFor(x => x.PublicId).NotEmpty();
            RuleFor(x => x.resolveDTO).NotNull();
            RuleFor(x => x.resolveDTO.Action)
                .Must(a => a is MatchStatus.Fixed or MatchStatus.Dismissed)
                .WithMessage("Action must be Fixed or Dismissed.");
            RuleFor(x => x.resolveDTO.FixedOn)
                .NotNull().When(x => x.resolveDTO.Action == MatchStatus.Fixed)
                .WithMessage("FixedOn is required when the action is Fixed.");
            RuleFor(x => x.resolveDTO.FixedOn)
                .LessThanOrEqualTo(_ => DateOnly.FromDateTime(DateTime.UtcNow))
                .When(x => x.resolveDTO.FixedOn is not null)
                .WithMessage("The repair date can't be in the future.");
            RuleFor(x => x.resolveDTO.Note).MaximumLength(MatchResolution.MaxNoteLength);
        }
    }

    public class remindRecallMatchCommandValidator : AbstractValidator<remindRecallMatchCommand>
    {
        public remindRecallMatchCommandValidator()
        {
            RuleFor(x => x.PublicId).NotEmpty();
            RuleFor(x => x.remindDTO.RemindAt)
                .GreaterThan(_ => DateTime.UtcNow).WithMessage("The reminder must be in the future.")
                .LessThanOrEqualTo(_ => DateTime.UtcNow.AddYears(1)).WithMessage("The reminder can be at most one year ahead.");
        }
    }
}
