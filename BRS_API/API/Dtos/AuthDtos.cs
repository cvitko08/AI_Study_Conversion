using System.ComponentModel.DataAnnotations;

namespace BRS_API.Dtos;

public class LoginRequest
{
    [Required, StringLength(255, MinimumLength = 3)]
    public string UserName { get; init; } = string.Empty;

    [Required]
    public string Password { get; init; } = string.Empty;

    public bool RememberMe { get; init; }
}

public record LoginResponse(string Token, string UserName, string[] Roles, string RedirectHint);

public class ForgotPasswordRequest
{
    [Required, EmailAddress]
    public string EmailAddress { get; init; } = string.Empty;
}

public class ResetPasswordRequest
{
    [Required, StringLength(255, MinimumLength = 3)]
    public string UserName { get; init; } = string.Empty;

    [Required]
    public string Token { get; init; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 5)]
    public string NewPassword { get; init; } = string.Empty;

    [Required, Compare(nameof(NewPassword), ErrorMessage = "Must match New Password field.")]
    public string ConfirmNewPassword { get; init; } = string.Empty;
}

public class PartnerLoginRequest
{
    [Required]
    public int UserId { get; init; }

    [Required]
    public string PartnerToken { get; init; } = string.Empty;
}

public record UsernameAvailableResponse(bool IsAvailable, string? Suggestion);
