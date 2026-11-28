using FluentValidation;
using Projects_And_Tasks_Management_WebAPI.Options;

namespace Projects_And_Tasks_Management_WebAPI.Validators.OptionValidators;

public class JwtOptionsValidator : AbstractValidator<JwtOptions>
{
    public JwtOptionsValidator()
    {
        RuleFor(x => x.Issuer).NotEmpty();
        RuleFor(x => x.Audience).NotEmpty();
        RuleFor(x => x.SecretKey).NotEmpty().MinimumLength(32);
        RuleFor(x => x.ExpiryMinutes).InclusiveBetween(1, 1440);
    }
}