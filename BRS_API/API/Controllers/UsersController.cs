using System.Security.Claims;
using BRS_API.Dtos;
using BRS_API.Services;
using BRS_API.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BRS_API.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    private string GetUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException("User ID not found in token.");

    [HttpGet("me")]
    public async Task<IActionResult> GetProfile()
    {
        var result = await _userService.GetProfileAsync(GetUserId());
        return result.ToActionResult();
    }

    [HttpPut("me")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
    {
        var result = await _userService.UpdateProfileAsync(GetUserId(), request);
        return result.ToActionResult();
    }

    [HttpPut("me/username")]
    public async Task<IActionResult> ChangeUsername([FromBody] ChangeUsernameRequest request)
    {
        var result = await _userService.ChangeUsernameAsync(GetUserId(), request);
        return result.ToActionResult();
    }

    [HttpGet("me/dashboard")]
    public async Task<IActionResult> GetDashboard()
    {
        var result = await _userService.GetDashboardAsync(GetUserId());
        return result.ToActionResult();
    }

    [HttpGet("me/programs")]
    public async Task<IActionResult> GetPrograms()
    {
        var result = await _userService.GetProgramsAsync(GetUserId());
        return result.ToActionResult();
    }

    [HttpGet("me/orders")]
    public async Task<IActionResult> GetOrders(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate,
        [FromQuery] int statusFilter = 0)
    {
        var result = await _userService.GetOrdersAsync(GetUserId(), startDate, endDate, statusFilter);
        return result.ToActionResult();
    }

    [HttpGet("me/orders/names")]
    public async Task<IActionResult> GetRangeNameList(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate,
        [FromQuery] int statusFilter = 0)
    {
        // TODO: Wire up to legacy RangeNameList data
        return Ok(new { names = Array.Empty<object>() });
    }

    [HttpGet("me/orders/names/export")]
    public async Task<IActionResult> DownloadRangeNameList(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate,
        [FromQuery] int statusFilter = 0)
    {
        // TODO: Wire up to legacy Excel export
        return File(Array.Empty<byte>(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "namelist.xlsx");
    }

    [HttpPut("me/preferences")]
    public async Task<IActionResult> SavePreference([FromBody] SavePreferenceRequest request)
    {
        var result = await _userService.SavePreferenceAsync(GetUserId(), request);
        return result.ToActionResult();
    }

    [HttpGet("availability/email")]
    public async Task<IActionResult> CheckEmailAvailable([FromQuery] string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return BadRequest(new { error = "email is required." });

        var userId = User.Identity?.IsAuthenticated == true ? GetUserId() : null;
        var result = await _userService.CheckEmailAvailableAsync(userId, email);
        return result.ToActionResult();
    }

    [HttpGet("availability/username")]
    public async Task<IActionResult> CheckUsernameAvailable([FromQuery] string userName)
    {
        if (string.IsNullOrWhiteSpace(userName))
            return BadRequest(new { error = "userName is required." });

        var userId = User.Identity?.IsAuthenticated == true ? GetUserId() : null;
        var result = await _userService.CheckUsernameAvailableAsync(userId, userName);
        return result.ToActionResult();
    }

    [HttpGet("availability")]
    public async Task<IActionResult> CheckBothAvailable([FromQuery] string email, [FromQuery] string userName)
    {
        var userId = User.Identity?.IsAuthenticated == true ? GetUserId() : null;
        var emailResult = await _userService.CheckEmailAvailableAsync(userId, email);
        var usernameResult = await _userService.CheckUsernameAvailableAsync(userId, userName);

        return Ok(new AvailabilityResponse(
            emailResult.IsSuccess && emailResult.Value,
            usernameResult.IsSuccess && usernameResult.Value
        ));
    }

    [HttpPost("{id:int}/auto-login-token")]
    [Authorize(Roles = "Admin,Customer")]
    public async Task<IActionResult> GenerateAutoLoginToken(int id)
    {
        var result = await _userService.GenerateAutoLoginTokenAsync(id);
        return result.ToActionResult();
    }
}
