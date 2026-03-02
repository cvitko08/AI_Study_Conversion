using System.Security.Cryptography;
using System.Text;
using BRS_API.Common;
using BRS_API.Data;
using BRS_API.Dtos;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BRS_API.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<BrsUser> _userManager;
    private readonly SignInManager<BrsUser> _signInManager;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IEmailService _emailService;

    public AuthService(
        UserManager<BrsUser> userManager,
        SignInManager<BrsUser> signInManager,
        IJwtTokenService jwtTokenService,
        IEmailService emailService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtTokenService = jwtTokenService;
        _emailService = emailService;
    }

    public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request)
    {
        var user = await _userManager.FindByNameAsync(request.UserName);
        if (user == null)
            return Result.Failure<LoginResponse>("The user name or password provided is incorrect.", ErrorType.Unauthorized);

        if (!user.Active)
            return Result.Failure<LoginResponse>("The user name or password provided is incorrect.", ErrorType.Unauthorized);

        var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: false);
        if (!result.Succeeded)
            return Result.Failure<LoginResponse>("The user name or password provided is incorrect.", ErrorType.Unauthorized);

        var roles = await _userManager.GetRolesAsync(user);
        var token = _jwtTokenService.GenerateToken(user, roles);

        var redirectHint = GetRedirectHint(roles);

        return Result.Success(new LoginResponse(token, user.UserName!, roles.ToArray(), redirectHint));
    }

    public async Task<Result> ForgotPasswordAsync(ForgotPasswordRequest request)
    {
        var user = await _userManager.Users
            .FirstOrDefaultAsync(u => u.Email != null && u.Email.ToLower() == request.EmailAddress.ToLower());

        if (user == null)
            return Result.Failure("Could not find account.", ErrorType.NotFound);

        var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
        await _emailService.SendPasswordResetEmailAsync(user.Email!, user.UserName!, resetToken);

        return Result.Success();
    }

    public async Task<Result> ResetPasswordAsync(ResetPasswordRequest request)
    {
        var user = await _userManager.FindByNameAsync(request.UserName);
        if (user == null)
            return Result.Failure("There was a problem resetting your password.", ErrorType.Validation);

        var result = await _userManager.ResetPasswordAsync(user, request.Token, request.NewPassword);
        if (!result.Succeeded)
            return Result.Failure("There was a problem resetting your password.", ErrorType.Validation);

        return Result.Success();
    }

    public async Task<Result<LoginResponse>> PartnerLoginAsync(PartnerLoginRequest request)
    {
        var user = await _userManager.Users
            .FirstOrDefaultAsync(u => u.LegacyUserId == request.UserId);

        if (user == null)
            return Result.Failure<LoginResponse>("Invalid partner credentials.", ErrorType.Unauthorized);

        if (string.IsNullOrEmpty(user.PartnerToken) || user.PartnerToken != request.PartnerToken)
            return Result.Failure<LoginResponse>("Invalid partner credentials.", ErrorType.Unauthorized);

        if (!user.Active)
            return Result.Failure<LoginResponse>("Account is inactive.", ErrorType.Unauthorized);

        var roles = await _userManager.GetRolesAsync(user);
        var token = _jwtTokenService.GenerateToken(user, roles);
        var redirectHint = GetRedirectHint(roles);

        return Result.Success(new LoginResponse(token, user.UserName!, roles.ToArray(), redirectHint));
    }

    public async Task<Result<UsernameAvailableResponse>> CheckUsernameAsync(string userName)
    {
        var existingUser = await _userManager.FindByNameAsync(userName);
        if (existingUser == null)
            return Result.Success(new UsernameAvailableResponse(true, null));

        // Try to suggest an alternative
        string? suggestion = null;
        for (int i = 1; i < 100; i++)
        {
            var candidate = $"{userName}{i}";
            var candidateUser = await _userManager.FindByNameAsync(candidate);
            if (candidateUser == null)
            {
                suggestion = $"{userName} is not available. Try {candidate}.";
                break;
            }
        }

        suggestion ??= $"{userName} is not available.";

        return Result.Success(new UsernameAvailableResponse(false, suggestion));
    }

    private static string GetRedirectHint(IList<string> roles)
    {
        if (roles.Contains("Admin")) return "/admin";
        if (roles.Contains("Customer") || roles.Contains("Branch")) return "/customer";
        if (roles.Contains("User")) return "/user";
        if (roles.Contains("Production")) return "/production";
        return "/";
    }
}
