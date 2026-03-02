using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using BRS_API.Configuration;
using BRS_API.Data;
using BRS_API.Services;
using Microsoft.Extensions.Options;

namespace BRS_API.Tests;

public class JwtTokenServiceTests
{
    private readonly JwtTokenService _sut;
    private readonly JwtSettings _settings;

    public JwtTokenServiceTests()
    {
        _settings = new JwtSettings
        {
            SecretKey = "test-secret-key-that-is-at-least-32-bytes-long-for-hmac",
            Issuer = "test-issuer",
            Audience = "test-audience",
            ExpirationMinutes = 60
        };
        _sut = new JwtTokenService(Options.Create(_settings));
    }

    [Fact]
    public void GenerateToken_ReturnsValidJwt()
    {
        var user = new BrsUser
        {
            Id = "user-123",
            UserName = "testuser",
            LegacyUserId = 42
        };
        IList<string> roles = ["User", "Admin"];

        var token = _sut.GenerateToken(user, roles);

        Assert.NotNull(token);
        Assert.NotEmpty(token);

        var handler = new JwtSecurityTokenHandler();
        Assert.True(handler.CanReadToken(token));
    }

    [Fact]
    public void GenerateToken_ContainsExpectedClaims()
    {
        var user = new BrsUser
        {
            Id = "user-456",
            UserName = "claimuser",
            LegacyUserId = 99
        };
        IList<string> roles = ["Customer"];

        var tokenString = _sut.GenerateToken(user, roles);

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(tokenString);

        Assert.Equal(_settings.Issuer, jwt.Issuer);
        Assert.Contains(jwt.Audiences, a => a == _settings.Audience);
        Assert.Contains(jwt.Claims, c => c.Type == ClaimTypes.NameIdentifier && c.Value == "user-456");
        Assert.Contains(jwt.Claims, c => c.Type == ClaimTypes.Name && c.Value == "claimuser");
        Assert.Contains(jwt.Claims, c => c.Type == ClaimTypes.Role && c.Value == "Customer");
    }

    [Fact]
    public void GenerateToken_SetsExpiration()
    {
        var user = new BrsUser
        {
            Id = "user-789",
            UserName = "expuser",
            LegacyUserId = 10
        };
        IList<string> roles = [];

        var tokenString = _sut.GenerateToken(user, roles);

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(tokenString);

        Assert.True(jwt.ValidTo > DateTime.UtcNow);
        Assert.True(jwt.ValidTo <= DateTime.UtcNow.AddMinutes(_settings.ExpirationMinutes + 1));
    }
}
