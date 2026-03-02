using System.Security.Claims;
using BRS_API.Dtos;
using BRS_API.Services;
using BRS_API.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BRS_API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);
        return result.ToActionResult();
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        // JWT is stateless; the client clears the token
        return Ok(new { message = "Logged out successfully." });
    }

    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
    {
        var result = await _authService.ForgotPasswordAsync(request);
        return result.ToActionResult();
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        var result = await _authService.ResetPasswordAsync(request);
        return result.ToActionResult();
    }

    [HttpPost("partner-login")]
    [AllowAnonymous]
    public async Task<IActionResult> PartnerLogin([FromBody] PartnerLoginRequest request)
    {
        var result = await _authService.PartnerLoginAsync(request);
        return result.ToActionResult();
    }

    [HttpGet("username-available")]
    [AllowAnonymous]
    public async Task<IActionResult> CheckUsernameAvailable([FromQuery] string userName)
    {
        if (string.IsNullOrWhiteSpace(userName))
            return BadRequest(new { error = "userName is required." });

        var result = await _authService.CheckUsernameAsync(userName);
        return result.ToActionResult();
    }
}
