using BRS_API.Common;
using BRS_API.Dtos;

namespace BRS_API.Services;

public interface IUserService
{
    Task<Result<UserProfileResponse>> GetProfileAsync(string identityUserId);
    Task<Result> UpdateProfileAsync(string identityUserId, UpdateProfileRequest request);
    Task<Result> ChangeUsernameAsync(string identityUserId, ChangeUsernameRequest request);
    Task<Result<DashboardResponse>> GetDashboardAsync(string identityUserId);
    Task<Result<List<UserProgramDto>>> GetProgramsAsync(string identityUserId);
    Task<Result<object>> GetOrdersAsync(string identityUserId, DateTime startDate, DateTime endDate, int statusFilter);
    Task<Result> SavePreferenceAsync(string identityUserId, SavePreferenceRequest request);
    Task<Result<bool>> CheckEmailAvailableAsync(string? identityUserId, string email);
    Task<Result<bool>> CheckUsernameAvailableAsync(string? identityUserId, string userName);
    Task<Result<string>> GenerateAutoLoginTokenAsync(int userId);
}

public record UserProgramDto(int Id, string ProgramName, string ProgramNumber, string? Graphic, int Inventory);
