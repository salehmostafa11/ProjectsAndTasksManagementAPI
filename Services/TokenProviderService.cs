using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Projects_And_Tasks_Management_WebAPI.IServices;
using Projects_And_Tasks_Management_WebAPI.Options;
using Projects_And_Tasks_Management_WebAPI.Responses;

namespace Projects_And_Tasks_Management_WebAPI.Services;

public class TokenProviderService(IOptions<JwtOptions> jwtOptions) : ITokenProviderService
{
    private readonly JwtOptions _jwt = jwtOptions.Value;
    public TokenResponse GenerateToken(IdentityUser<Guid> user)
    {
        var expires = DateTime.UtcNow.AddMinutes(_jwt.ExpiryMinutes);

        List<Claim> claims = new()
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new(JwtRegisteredClaimNames.Name, user.UserName!),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        //no need for permissions and roles, handeled on service by checking owner and assignee(may be in the future)

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expires,
            Issuer = _jwt.Issuer,
            Audience = _jwt.Audience,
            SigningCredentials = new SigningCredentials(
                            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.SecretKey))
                            , SecurityAlgorithms.HmacSha256)
        };

        var handler = new JwtSecurityTokenHandler();

        var token = handler.CreateToken(descriptor);

        return new TokenResponse
        {
            AccessToken = handler.WriteToken(token),
            ExpiresAt = expires
        };
    }
}