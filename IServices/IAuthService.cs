using Projects_And_Tasks_Management_WebAPI.Requests.Authentication;
using Projects_And_Tasks_Management_WebAPI.Responses;

namespace Projects_And_Tasks_Management_WebAPI.IServices;

public interface IAuthService
{
    Task Register(RegisterRequest request, CancellationToken ct = default);
    Task<TokenResponse> Login(LoginRequest request, CancellationToken ct = default);
}