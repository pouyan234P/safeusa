using FluentValidation;
using safeusa.application.Feature.authFeature.request.Commands;

namespace safeusa.application.Feature.authFeature.Validation
{
    // Password strength itself (length, digit, upper/lower case) is checked by Identity,
    // so those rules live in one place: persistenceServicesRegistration.
    // OverridePropertyName gives friendly names in the messages ("Email" instead of "registerDTO.Email").

    public class registerCommandValidator : AbstractValidator<registerCommand>
    {
        public registerCommandValidator()
        {
            RuleFor(x => x.registerDTO).NotNull();
            RuleFor(x => x.registerDTO.Email).NotEmpty().EmailAddress().MaximumLength(256).OverridePropertyName("Email");
            RuleFor(x => x.registerDTO.Password).NotEmpty().MaximumLength(100).OverridePropertyName("Password");
            RuleFor(x => x.registerDTO.Username)
                .Matches("^[a-zA-Z0-9._@+-]+$").WithMessage("Username can only use letters, digits and . _ @ + -")
                .MaximumLength(256)
                .When(x => !string.IsNullOrWhiteSpace(x.registerDTO.Username))
                .OverridePropertyName("Username");
            RuleFor(x => x.registerDTO.Name).NotEmpty().MaximumLength(100).OverridePropertyName("Name");
            RuleFor(x => x.registerDTO.family).NotEmpty().MaximumLength(100).OverridePropertyName("Family");
            RuleFor(x => x.registerDTO.Country).NotEmpty().MaximumLength(100).OverridePropertyName("Country");
            RuleFor(x => x.registerDTO.phoneNumber).MaximumLength(30).OverridePropertyName("Phone number");
        }
    }

    public class loginCommandValidator : AbstractValidator<loginCommand>
    {
        public loginCommandValidator()
        {
            RuleFor(x => x.loginDTO).NotNull();
            RuleFor(x => x.loginDTO.Email).NotEmpty().OverridePropertyName("Email");
            RuleFor(x => x.loginDTO.Password).NotEmpty().OverridePropertyName("Password");
        }
    }

    public class changePasswordCommandValidator : AbstractValidator<changePasswordCommand>
    {
        public changePasswordCommandValidator()
        {
            RuleFor(x => x.passwordDTO.CurrentPassword).NotEmpty().OverridePropertyName("Current password");
            RuleFor(x => x.passwordDTO.NewPassword)
                .NotEmpty().MaximumLength(100)
                .NotEqual(x => x.passwordDTO.CurrentPassword).WithMessage("The new password must be different.")
                .OverridePropertyName("New password");
        }
    }

    public class updateMyProfileCommandValidator : AbstractValidator<updateMyProfileCommand>
    {
        public updateMyProfileCommandValidator()
        {
            RuleFor(x => x.userDTO.Name).NotEmpty().MaximumLength(100).OverridePropertyName("Name");
            RuleFor(x => x.userDTO.family).NotEmpty().MaximumLength(100).OverridePropertyName("Family");
            RuleFor(x => x.userDTO.Country).NotEmpty().MaximumLength(100).OverridePropertyName("Country");
            RuleFor(x => x.userDTO.PhoneNumber).MaximumLength(30).OverridePropertyName("Phone number");
        }
    }

    public class assignRoleCommandValidator : AbstractValidator<assignRoleCommand>
    {
        public assignRoleCommandValidator()
        {
            RuleFor(x => x.roleDTO.UserId).GreaterThan(0).OverridePropertyName("User");
            RuleFor(x => x.roleDTO.RoleName).NotEmpty().MaximumLength(50).OverridePropertyName("Role name");
        }
    }
}
