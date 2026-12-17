using Crm.Api.DTOs;
using Crm.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crm.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(AuthService service) : ControllerBase
{
    [HttpPost("login")]
    public Task<LoginResponse> Login(LoginRequest input) => service.LoginAsync(input);

    [Authorize]
    [HttpGet("me")]
    public Task<UserDto> Me() => service.GetMeAsync();
}
