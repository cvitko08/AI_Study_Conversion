using BRS_API.Common;
using BRS_API.Dtos;

namespace BRS_API.Services;

public interface IAuthService
{
    Task<Result<LoginResponse>> LoginAsync(LoginRequest request);
    Task<Result> ForgotPasswordAsync(ForgotPasswordRequest request);
    Task<Result> ResetPasswordAsync(ResetPasswordRequest request);
    Task<Result<LoginResponse>> PartnerLoginAsync(PartnerLoginRequest request);
    Task<Result<UsernameAvailableResponse>> CheckUsernameAsync(string userName);
}
