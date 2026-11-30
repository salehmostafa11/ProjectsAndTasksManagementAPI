using FluentValidation;
using Projects_And_Tasks_Management_WebAPI.Requests.Authentication;

namespace Projects_And_Tasks_Management_WebAPI.Validators.AuthenticationValidators;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(p=> p.FirstName).Cascade(CascadeMode.Stop)
        .NotEmpty().WithMessage("First name is required.")
        .Length(2, 70).WithMessage("First name must be between 2 and 70 characters.");

        RuleFor(p=> p.LastName).Cascade(CascadeMode.Stop)
        .NotEmpty().WithMessage("Last name is required.")
        .Length(2, 70).WithMessage("Last name must be between 2 and 70 characters.");

        RuleFor(p=> p.UserName).Cascade(CascadeMode.Stop)
        .NotEmpty().WithMessage("UserName is required.")
        .MaximumLength(256).WithMessage("Username must not exceed 256 characters.")
        .Matches("^[a-zA-Z0-9._-]+$").WithMessage("UserName can contain only letters, numbers, '.', '_' and '-'.");

        RuleFor(p=> p.Password).Cascade(CascadeMode.Stop)
        .NotEmpty().WithMessage("Password is required.")
        .MaximumLength(128).WithMessage("Password must not exceed 128 characters.");
    }
}