using Microsoft.AspNetCore.Identity;
using Projects_And_Tasks_Management_WebAPI.Responses;

namespace Projects_And_Tasks_Management_WebAPI.IServices;

public interface ITokenProviderService
{
    TokenResponse GenerateToken(IdentityUser<Guid> user);
}