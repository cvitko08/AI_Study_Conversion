using System.Security.Claims;
using BRS_API.Common;
using BRS_API.Controllers;
using BRS_API.Dtos;
using BRS_API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BRS_API.Tests;

public class UsersControllerTests
{
    private readonly Mock<IUserService> _userService = new();
    private readonly UsersController _sut;
    private const string TestUserId = "identity-user-id-123";

    public UsersControllerTests()
    {
        _sut = new UsersController(_userService.Object);
        SetupAuthenticatedUser(TestUserId);
    }

    private void SetupAuthenticatedUser(string userId)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Name, "testuser")
        };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var principal = new ClaimsPrincipal(identity);
        _sut.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = principal }
        };
    }

    // ── GetProfile ─────────────────────────────────────────────────

    [Fact]
    public async Task GetProfile_Authenticated_ReturnsOkWithProfile()
    {
        var profile = new UserProfileResponse(
            1, "testuser", "John", "Doe", "john@example.com",
            ["User"],
            new UserPermissions(true, true, false, false, true, false, false));

        _userService.Setup(s => s.GetProfileAsync(TestUserId)).ReturnsAsync(Result.Success(profile));

        var result = await _sut.GetProfile();

        var ok = Assert.IsType<OkObjectResult>(result);
        var body = Assert.IsType<UserProfileResponse>(ok.Value);
        Assert.Equal("testuser", body.UserName);
        Assert.Equal("John", body.FirstName);
    }

    [Fact]
    public async Task GetProfile_NotFound_Returns404()
    {
        _userService.Setup(s => s.GetProfileAsync(TestUserId))
            .ReturnsAsync(Result.Failure<UserProfileResponse>("User not found.", ErrorType.NotFound));

        var result = await _sut.GetProfile();

        Assert.IsType<NotFoundObjectResult>(result);
    }

    // ── UpdateProfile ──────────────────────────────────────────────

    [Fact]
    public async Task UpdateProfile_Valid_ReturnsOk()
    {
        var request = new UpdateProfileRequest
        {
            UserName = "testuser",
            Email = "new@example.com",
            FirstName = "John",
            LastName = "Doe"
        };
        _userService.Setup(s => s.UpdateProfileAsync(TestUserId, request)).ReturnsAsync(Result.Success());

        var result = await _sut.UpdateProfile(request);

        Assert.IsType<OkResult>(result);
    }

    [Fact]
    public async Task UpdateProfile_DuplicateUsername_ReturnsConflict()
    {
        var request = new UpdateProfileRequest
        {
            UserName = "taken",
            FirstName = "John",
            LastName = "Doe"
        };
        _userService.Setup(s => s.UpdateProfileAsync(TestUserId, request))
            .ReturnsAsync(Result.Failure("taken is not available.", ErrorType.Conflict));

        var result = await _sut.UpdateProfile(request);

        Assert.IsType<ConflictObjectResult>(result);
    }

    // ── ChangeUsername ──────────────────────────────────────────────

    [Fact]
    public async Task ChangeUsername_Valid_ReturnsOk()
    {
        var request = new ChangeUsernameRequest { NewUserName = "newname" };
        _userService.Setup(s => s.ChangeUsernameAsync(TestUserId, request)).ReturnsAsync(Result.Success());

        var result = await _sut.ChangeUsername(request);

        Assert.IsType<OkResult>(result);
    }

    [Fact]
    public async Task ChangeUsername_Taken_ReturnsConflict()
    {
        var request = new ChangeUsernameRequest { NewUserName = "taken" };
        _userService.Setup(s => s.ChangeUsernameAsync(TestUserId, request))
            .ReturnsAsync(Result.Failure("taken is not available. Try something else.", ErrorType.Conflict));

        var result = await _sut.ChangeUsername(request);

        Assert.IsType<ConflictObjectResult>(result);
    }

    // ── GetDashboard ───────────────────────────────────────────────

    [Fact]
    public async Task GetDashboard_ReturnsPermissions()
    {
        var dashboard = new DashboardResponse(
            new UserPermissions(true, true, false, false, true, false, false));
        _userService.Setup(s => s.GetDashboardAsync(TestUserId)).ReturnsAsync(Result.Success(dashboard));

        var result = await _sut.GetDashboard();

        var ok = Assert.IsType<OkObjectResult>(result);
        var body = Assert.IsType<DashboardResponse>(ok.Value);
        Assert.True(body.Permissions.CanSubmitOrders);
    }

    // ── GetPrograms ────────────────────────────────────────────────

    [Fact]
    public async Task GetPrograms_ReturnsListOfPrograms()
    {
        var programs = new List<UserProgramDto>
        {
            new(1, "Program A", "P001", null, 0),
            new(2, "Program B", "P002", null, 5)
        };
        _userService.Setup(s => s.GetProgramsAsync(TestUserId)).ReturnsAsync(Result.Success(programs));

        var result = await _sut.GetPrograms();

        var ok = Assert.IsType<OkObjectResult>(result);
        var body = Assert.IsType<List<UserProgramDto>>(ok.Value);
        Assert.Equal(2, body.Count);
    }

    // ── SavePreference ─────────────────────────────────────────────

    [Fact]
    public async Task SavePreference_ReturnsOk()
    {
        var request = new SavePreferenceRequest { ProgramSort = "name_asc" };
        _userService.Setup(s => s.SavePreferenceAsync(TestUserId, request)).ReturnsAsync(Result.Success());

        var result = await _sut.SavePreference(request);

        Assert.IsType<OkResult>(result);
    }

    // ── CheckEmailAvailable ────────────────────────────────────────

    [Fact]
    public async Task CheckEmailAvailable_Available_ReturnsTrue()
    {
        _userService.Setup(s => s.CheckEmailAvailableAsync(TestUserId, "new@example.com"))
            .ReturnsAsync(Result.Success(true));

        var result = await _sut.CheckEmailAvailable("new@example.com");

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(true, ok.Value);
    }

    [Fact]
    public async Task CheckEmailAvailable_Empty_ReturnsBadRequest()
    {
        var result = await _sut.CheckEmailAvailable("");

        Assert.IsType<BadRequestObjectResult>(result);
    }

    // ── CheckUsernameAvailable ─────────────────────────────────────

    [Fact]
    public async Task CheckUsernameAvailable_Available_ReturnsTrue()
    {
        _userService.Setup(s => s.CheckUsernameAvailableAsync(TestUserId, "newname"))
            .ReturnsAsync(Result.Success(true));

        var result = await _sut.CheckUsernameAvailable("newname");

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(true, ok.Value);
    }

    [Fact]
    public async Task CheckUsernameAvailable_Empty_ReturnsBadRequest()
    {
        var result = await _sut.CheckUsernameAvailable("");

        Assert.IsType<BadRequestObjectResult>(result);
    }

    // ── CheckBothAvailable ─────────────────────────────────────────

    [Fact]
    public async Task CheckBothAvailable_BothAvailable_ReturnsOk()
    {
        _userService.Setup(s => s.CheckEmailAvailableAsync(TestUserId, "new@example.com"))
            .ReturnsAsync(Result.Success(true));
        _userService.Setup(s => s.CheckUsernameAvailableAsync(TestUserId, "newname"))
            .ReturnsAsync(Result.Success(true));

        var result = await _sut.CheckBothAvailable("new@example.com", "newname");

        var ok = Assert.IsType<OkObjectResult>(result);
        var body = Assert.IsType<AvailabilityResponse>(ok.Value);
        Assert.True(body.EmailAvailable);
        Assert.True(body.UserNameAvailable);
    }

    // ── GenerateAutoLoginToken ─────────────────────────────────────

    [Fact]
    public async Task GenerateAutoLoginToken_ReturnsToken()
    {
        _userService.Setup(s => s.GenerateAutoLoginTokenAsync(42))
            .ReturnsAsync(Result.Success("auto-token-abc"));

        var result = await _sut.GenerateAutoLoginToken(42);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("auto-token-abc", ok.Value);
    }

    [Fact]
    public async Task GenerateAutoLoginToken_UserNotFound_Returns404()
    {
        _userService.Setup(s => s.GenerateAutoLoginTokenAsync(999))
            .ReturnsAsync(Result.Failure<string>("User not found.", ErrorType.NotFound));

        var result = await _sut.GenerateAutoLoginToken(999);

        Assert.IsType<NotFoundObjectResult>(result);
    }
}
