using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Projects_And_Tasks_Management_WebAPI.Exceptions;

namespace Projects_And_Tasks_Management_WebAPI.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal claims)
    {
        var value = claims.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

        if(!Guid.TryParse(value, out var userId))
            throw new BusinessRuleException("Invalid or missing user identity.", StatusCodes.Status401Unauthorized);
        
        return userId;
    }
}