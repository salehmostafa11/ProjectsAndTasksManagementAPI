using FluentValidation;
using Projects_And_Tasks_Management_WebAPI.Requests.Authentication;

namespace Projects_And_Tasks_Management_WebAPI.Validators.AuthenticationValidators;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(p=> p.UserName)
        .NotEmpty().WithMessage("UserName is required.");

        RuleFor(p=> p.Password)
        .NotEmpty().WithMessage("Password is required.");
    }
}