using System.ComponentModel.DataAnnotations;

namespace BRS_API.Dtos;

public record UserProfileResponse(
    int Id,
    string UserName,
    string FirstName,
    string LastName,
    string Email,
    string[] Roles,
    UserPermissions Permissions
);

public record UserPermissions(
    bool CanEditAddresses,
    bool CanEditProfile,
    bool CanGenerateReports,
    bool CanReorderInventory,
    bool CanSubmitOrders,
    bool CanViewInventoryActivity,
    bool CanViewOrderSummary
);

public class UpdateProfileRequest
{
    [Required, StringLength(255, MinimumLength = 3)]
    public string UserName { get; init; } = string.Empty;

    [EmailAddress, StringLength(255)]
    public string? Email { get; init; }

    [Required, StringLength(25, MinimumLength = 3)]
    public string FirstName { get; init; } = string.Empty;

    [Required, StringLength(25, MinimumLength = 3)]
    public string LastName { get; init; } = string.Empty;

    [StringLength(100, MinimumLength = 5)]
    public string? Password { get; init; }
}

public class ChangeUsernameRequest
{
    [Required, StringLength(25, MinimumLength = 3)]
    [RegularExpression(@"(\S)+", ErrorMessage = "White space is not allowed.")]
    public string NewUserName { get; init; } = string.Empty;
}

public class SavePreferenceRequest
{
    public string ProgramSort { get; init; } = string.Empty;
}

public record DashboardResponse(UserPermissions Permissions);

public record AvailabilityResponse(bool EmailAvailable, bool UserNameAvailable);

public record OrderQueryParams(DateTime StartDate, DateTime EndDate, int StatusFilter);
