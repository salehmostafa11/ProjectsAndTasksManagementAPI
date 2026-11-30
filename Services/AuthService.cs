using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Projects_And_Tasks_Management_WebAPI.Exceptions;
using Projects_And_Tasks_Management_WebAPI.IServices;
using Projects_And_Tasks_Management_WebAPI.Requests.Authentication;
using Projects_And_Tasks_Management_WebAPI.Responses;

namespace Projects_And_Tasks_Management_WebAPI.Services;

public class AuthService(
    ITokenProviderService _tokenProvider,
    UserManager<IdentityUser<Guid>> _userManager) : IAuthService
{
    public async Task<TokenResponse> Login(LoginRequest request, CancellationToken ct = default)
    {
        var user = await _userManager.FindByNameAsync(request.UserName!);

        if(user is null || !await _userManager.CheckPasswordAsync(user, request.Password!))
            throw new BusinessRuleException("Invalid username or password.", StatusCodes.Status401Unauthorized);
        
        return _tokenProvider.GenerateToken(user);
    }

    public async Task Register(RegisterRequest request, CancellationToken ct = default)
    {
        var user = new IdentityUser<Guid>
        {
            Id = Guid.NewGuid(),
            UserName = request.UserName
        };

        var result = await _userManager.CreateAsync(user, request.Password!);
        if(!result.Succeeded)
            throw ToBusinessRuleException(result);

        result = await _userManager.AddClaimsAsync(user,
        [
            new Claim(ClaimTypes.GivenName, request.FirstName!),
            new Claim(ClaimTypes.Surname, request.LastName!)
        ]);

        if (!result.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            throw ToBusinessRuleException(result);
        }
    }

    private static BusinessRuleException ToBusinessRuleException(IdentityResult result)
    {
        var statusCode = result.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.DuplicateUserName))
            ? StatusCodes.Status409Conflict
            : StatusCodes.Status400BadRequest;

        var message = string.Join(" ", result.Errors.Select(e => e.Description));

        return new BusinessRuleException(message, statusCode);
    }
}