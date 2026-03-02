using BRS_API.Data;

namespace BRS_API.Services;

public interface IJwtTokenService
{
    string GenerateToken(BrsUser user, IList<string> roles);
}
