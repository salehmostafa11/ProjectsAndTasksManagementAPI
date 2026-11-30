using Microsoft.AspNetCore.Mvc;
using Projects_And_Tasks_Management_WebAPI.IServices;
using Projects_And_Tasks_Management_WebAPI.Requests.Authentication;
using Projects_And_Tasks_Management_WebAPI.Responses;

namespace Projects_And_Tasks_Management_WebAPI.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService _authService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody]RegisterRequest request, CancellationToken ct)
    {
        await _authService.Register(request, ct);
        return Created();
    }

    [HttpPost("login")]
    public async Task<ActionResult<TokenResponse>> Login([FromBody]LoginRequest request, CancellationToken ct)
    {
        var token = await _authService.Login(request, ct);

        return Ok(token);
    }
}