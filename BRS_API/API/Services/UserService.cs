using System.Security.Cryptography;
using System.Text;
using BRS_API.Common;
using BRS_API.Data;
using BRS_API.Dtos;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BRS_API.Services;

public class UserService : IUserService
{
    private readonly UserManager<BrsUser> _userManager;
    private readonly BrsIdentityDbContext _dbContext;

    public UserService(UserManager<BrsUser> userManager, BrsIdentityDbContext dbContext)
    {
        _userManager = userManager;
        _dbContext = dbContext;
    }

    public async Task<Result<UserProfileResponse>> GetProfileAsync(string identityUserId)
    {
        var user = await _userManager.FindByIdAsync(identityUserId);
        if (user == null)
            return Result.Failure<UserProfileResponse>("User not found.", ErrorType.NotFound);

        var roles = await _userManager.GetRolesAsync(user);
        var permissions = MapPermissions(user);

        return Result.Success(new UserProfileResponse(
            user.LegacyUserId,
            user.UserName ?? string.Empty,
            user.FirstName,
            user.LastName,
            user.Email ?? string.Empty,
            roles.ToArray(),
            permissions
        ));
    }

    public async Task<Result> UpdateProfileAsync(string identityUserId, UpdateProfileRequest request)
    {
        var user = await _userManager.FindByIdAsync(identityUserId);
        if (user == null)
            return Result.Failure("User not found.", ErrorType.NotFound);

        // Check username uniqueness if it changed
        if (!string.Equals(user.UserName, request.UserName, StringComparison.OrdinalIgnoreCase))
        {
            var existingUser = await _userManager.FindByNameAsync(request.UserName);
            if (existingUser != null)
                return Result.Failure($"{request.UserName} is not available.", ErrorType.Conflict);
        }

        // Check email uniqueness if it changed
        if (!string.IsNullOrEmpty(request.Email) &&
            !string.Equals(user.Email, request.Email, StringComparison.OrdinalIgnoreCase))
        {
            var existingEmail = await _userManager.Users
                .AnyAsync(u => u.Email != null && u.Email.ToLower() == request.Email.ToLower() && u.Id != identityUserId);
            if (existingEmail)
                return Result.Failure("This email address is already assigned to another user.", ErrorType.Conflict);
        }

        user.UserName = request.UserName;
        user.Email = request.Email;
        user.FirstName = request.FirstName;
        user.LastName = request.LastName;

        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
            return Result.Failure(string.Join(", ", updateResult.Errors.Select(e => e.Description)), ErrorType.Validation);

        // Update password if provided
        if (!string.IsNullOrEmpty(request.Password))
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var passwordResult = await _userManager.ResetPasswordAsync(user, token, request.Password);
            if (!passwordResult.Succeeded)
                return Result.Failure(string.Join(", ", passwordResult.Errors.Select(e => e.Description)), ErrorType.Validation);
        }

        return Result.Success();
    }

    public async Task<Result> ChangeUsernameAsync(string identityUserId, ChangeUsernameRequest request)
    {
        var user = await _userManager.FindByIdAsync(identityUserId);
        if (user == null)
            return Result.Failure("User not found.", ErrorType.NotFound);

        var existingUser = await _userManager.FindByNameAsync(request.NewUserName);
        if (existingUser != null)
            return Result.Failure($"{request.NewUserName} is not available. Try something else.", ErrorType.Conflict);

        user.UserName = request.NewUserName;
        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
            return Result.Failure(string.Join(", ", result.Errors.Select(e => e.Description)), ErrorType.Validation);

        return Result.Success();
    }

    public async Task<Result<DashboardResponse>> GetDashboardAsync(string identityUserId)
    {
        var user = await _userManager.FindByIdAsync(identityUserId);
        if (user == null)
            return Result.Failure<DashboardResponse>("User not found.", ErrorType.NotFound);

        return Result.Success(new DashboardResponse(MapPermissions(user)));
    }

    public async Task<Result<List<UserProgramDto>>> GetProgramsAsync(string identityUserId)
    {
        var user = await _userManager.FindByIdAsync(identityUserId);
        if (user == null)
            return Result.Failure<List<UserProgramDto>>("User not found.", ErrorType.NotFound);

        var programs = await _dbContext.ProgramUsers
            .Where(pu => pu.UserAccountId == user.LegacyUserId && pu.Active)
            .Include(pu => pu.Program)
            .Where(pu => pu.Program.ProgramStatusTypeId == 1 || pu.Program.ProgramStatusTypeId == 3)
            .Select(pu => new UserProgramDto(
                pu.Program.Id,
                pu.Program.ProgramName ?? string.Empty,
                pu.Program.ProgramNumber,
                null,
                0))
            .ToListAsync();

        return Result.Success(programs);
    }

    public async Task<Result<object>> GetOrdersAsync(string identityUserId, DateTime startDate, DateTime endDate, int statusFilter)
    {
        var user = await _userManager.FindByIdAsync(identityUserId);
        if (user == null)
            return Result.Failure<object>("User not found.", ErrorType.NotFound);

        var rows = await _dbContext.Database
            .SqlQueryRaw<OrderGridRow>(
                "EXEC dbo.User_OrderGrid @p0, @p1, @p2, @p3",
                user.LegacyUserId, startDate, endDate, statusFilter)
            .ToListAsync();

        return Result.Success<object>(new { rows, page = 1, total = rows.Count, records = rows.Count });
    }

    public async Task<Result> SavePreferenceAsync(string identityUserId, SavePreferenceRequest request)
    {
        var user = await _userManager.FindByIdAsync(identityUserId);
        if (user == null)
            return Result.Failure("User not found.", ErrorType.NotFound);

        var pref = await _dbContext.UserAccountPreferences
            .FirstOrDefaultAsync(p => p.UserAccountId == user.LegacyUserId);

        if (pref == null)
        {
            pref = new UserAccountPreferenceEntity
            {
                UserAccountId = user.LegacyUserId,
                ProgramSort = request.ProgramSort
            };
            _dbContext.UserAccountPreferences.Add(pref);
        }
        else
        {
            pref.ProgramSort = request.ProgramSort;
        }

        await _dbContext.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<Result<bool>> CheckEmailAvailableAsync(string? identityUserId, string email)
    {
        if (string.IsNullOrEmpty(email))
            return Result.Success(true);

        var query = _userManager.Users
            .Where(u => u.Email != null && u.Email.ToLower() == email.ToLower());

        if (!string.IsNullOrEmpty(identityUserId))
            query = query.Where(u => u.Id != identityUserId);

        var exists = await query.AnyAsync();
        return Result.Success(!exists);
    }

    public async Task<Result<bool>> CheckUsernameAvailableAsync(string? identityUserId, string userName)
    {
        var query = _userManager.Users
            .Where(u => u.UserName != null && u.UserName.ToLower() == userName.ToLower());

        if (!string.IsNullOrEmpty(identityUserId))
            query = query.Where(u => u.Id != identityUserId);

        var exists = await query.AnyAsync();
        return Result.Success(!exists);
    }

    public async Task<Result<string>> GenerateAutoLoginTokenAsync(int userId)
    {
        var user = await _userManager.Users
            .FirstOrDefaultAsync(u => u.LegacyUserId == userId);

        if (user == null)
            return Result.Failure<string>("User not found.", ErrorType.NotFound);

        if (!string.IsNullOrEmpty(user.PartnerToken))
            return Result.Success(user.PartnerToken);

        // Generate a new partner token
        var tokenData = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(tokenData);
        var token = Convert.ToBase64String(tokenData);

        user.PartnerToken = token;
        await _userManager.UpdateAsync(user);

        return Result.Success(token);
    }

    private static UserPermissions MapPermissions(BrsUser user) => new(
        CanEditAddresses: user.CanEditAddresses,
        CanEditProfile: user.CanEditProfile,
        CanGenerateReports: user.CanGenerateReports,
        CanReorderInventory: user.CanReorderInventory,
        CanSubmitOrders: user.CanSubmitOrders,
        CanViewInventoryActivity: user.CanViewInventoryActivity,
        CanViewOrderSummary: user.CanViewOrderSummary
    );
}
