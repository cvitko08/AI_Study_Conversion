using BRS_API.Common;
using BRS_API.Controllers;
using BRS_API.Dtos;
using BRS_API.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BRS_API.Tests;

public class AuthControllerTests
{
    private readonly Mock<IAuthService> _authService = new();
    private readonly AuthController _sut;

    public AuthControllerTests()
    {
        _sut = new AuthController(_authService.Object);
    }

    // ── Login ──────────────────────────────────────────────────────

    [Fact]
    public async Task Login_Success_ReturnsOkWithToken()
    {
        var request = new LoginRequest { UserName = "testuser", Password = "pass123" };
        var response = new LoginResponse("jwt-token", "testuser", ["User"], "/user");
        _authService.Setup(s => s.LoginAsync(request)).ReturnsAsync(Result.Success(response));

        var result = await _sut.Login(request);

        var ok = Assert.IsType<OkObjectResult>(result);
        var body = Assert.IsType<LoginResponse>(ok.Value);
        Assert.Equal("jwt-token", body.Token);
        Assert.Equal("testuser", body.UserName);
    }

    [Fact]
    public async Task Login_BadCredentials_ReturnsUnauthorized()
    {
        var request = new LoginRequest { UserName = "bad", Password = "wrong" };
        _authService.Setup(s => s.LoginAsync(request))
            .ReturnsAsync(Result.Failure<LoginResponse>("The user name or password provided is incorrect.", ErrorType.Unauthorized));

        var result = await _sut.Login(request);

        Assert.IsType<UnauthorizedResult>(result);
    }

    [Fact]
    public async Task Login_InactiveUser_ReturnsUnauthorized()
    {
        var request = new LoginRequest { UserName = "inactive", Password = "pass123" };
        _authService.Setup(s => s.LoginAsync(request))
            .ReturnsAsync(Result.Failure<LoginResponse>("The user name or password provided is incorrect.", ErrorType.Unauthorized));

        var result = await _sut.Login(request);

        Assert.IsType<UnauthorizedResult>(result);
    }

    // ── Logout ─────────────────────────────────────────────────────

    [Fact]
    public void Logout_ReturnsOk()
    {
        var result = _sut.Logout();

        Assert.IsType<OkObjectResult>(result);
    }

    // ── ForgotPassword ─────────────────────────────────────────────

    [Fact]
    public async Task ForgotPassword_ValidEmail_ReturnsOk()
    {
        var request = new ForgotPasswordRequest { EmailAddress = "user@example.com" };
        _authService.Setup(s => s.ForgotPasswordAsync(request)).ReturnsAsync(Result.Success());

        var result = await _sut.ForgotPassword(request);

        Assert.IsType<OkResult>(result);
    }

    [Fact]
    public async Task ForgotPassword_UnknownEmail_ReturnsNotFound()
    {
        var request = new ForgotPasswordRequest { EmailAddress = "unknown@example.com" };
        _authService.Setup(s => s.ForgotPasswordAsync(request))
            .ReturnsAsync(Result.Failure("Could not find account.", ErrorType.NotFound));

        var result = await _sut.ForgotPassword(request);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    // ── ResetPassword ──────────────────────────────────────────────

    [Fact]
    public async Task ResetPassword_ValidToken_ReturnsOk()
    {
        var request = new ResetPasswordRequest
        {
            UserName = "testuser",
            Token = "valid-token",
            NewPassword = "newpass123",
            ConfirmNewPassword = "newpass123"
        };
        _authService.Setup(s => s.ResetPasswordAsync(request)).ReturnsAsync(Result.Success());

        var result = await _sut.ResetPassword(request);

        Assert.IsType<OkResult>(result);
    }

    [Fact]
    public async Task ResetPassword_InvalidToken_ReturnsBadRequest()
    {
        var request = new ResetPasswordRequest
        {
            UserName = "testuser",
            Token = "bad-token",
            NewPassword = "newpass123",
            ConfirmNewPassword = "newpass123"
        };
        _authService.Setup(s => s.ResetPasswordAsync(request))
            .ReturnsAsync(Result.Failure("There was a problem resetting your password.", ErrorType.Validation));

        var result = await _sut.ResetPassword(request);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    // ── PartnerLogin ───────────────────────────────────────────────

    [Fact]
    public async Task PartnerLogin_ValidToken_ReturnsOkWithJwt()
    {
        var request = new PartnerLoginRequest { UserId = 42, PartnerToken = "valid-partner" };
        var response = new LoginResponse("jwt-partner", "partneruser", ["User"], "/user");
        _authService.Setup(s => s.PartnerLoginAsync(request)).ReturnsAsync(Result.Success(response));

        var result = await _sut.PartnerLogin(request);

        var ok = Assert.IsType<OkObjectResult>(result);
        var body = Assert.IsType<LoginResponse>(ok.Value);
        Assert.Equal("jwt-partner", body.Token);
    }

    [Fact]
    public async Task PartnerLogin_InvalidToken_ReturnsUnauthorized()
    {
        var request = new PartnerLoginRequest { UserId = 42, PartnerToken = "bad-token" };
        _authService.Setup(s => s.PartnerLoginAsync(request))
            .ReturnsAsync(Result.Failure<LoginResponse>("Invalid partner credentials.", ErrorType.Unauthorized));

        var result = await _sut.PartnerLogin(request);

        Assert.IsType<UnauthorizedResult>(result);
    }

    // ── CheckUsernameAvailable ─────────────────────────────────────

    [Fact]
    public async Task CheckUsernameAvailable_Available_ReturnsOk()
    {
        _authService.Setup(s => s.CheckUsernameAsync("newuser"))
            .ReturnsAsync(Result.Success(new UsernameAvailableResponse(true, null)));

        var result = await _sut.CheckUsernameAvailable("newuser");

        var ok = Assert.IsType<OkObjectResult>(result);
        var body = Assert.IsType<UsernameAvailableResponse>(ok.Value);
        Assert.True(body.IsAvailable);
    }

    [Fact]
    public async Task CheckUsernameAvailable_Taken_ReturnsSuggestion()
    {
        _authService.Setup(s => s.CheckUsernameAsync("taken"))
            .ReturnsAsync(Result.Success(new UsernameAvailableResponse(false, "taken is not available. Try taken1.")));

        var result = await _sut.CheckUsernameAvailable("taken");

        var ok = Assert.IsType<OkObjectResult>(result);
        var body = Assert.IsType<UsernameAvailableResponse>(ok.Value);
        Assert.False(body.IsAvailable);
        Assert.NotNull(body.Suggestion);
    }

    [Fact]
    public async Task CheckUsernameAvailable_EmptyUserName_ReturnsBadRequest()
    {
        var result = await _sut.CheckUsernameAvailable("");

        Assert.IsType<BadRequestObjectResult>(result);
    }
}
