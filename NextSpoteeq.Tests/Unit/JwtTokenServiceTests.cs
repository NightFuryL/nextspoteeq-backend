using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using NextSpoteeq.Data.Entities;
using NextSpoteeq.Server.Features.Common.Options;
using NextSpoteeq.Server.Services;

namespace NextSpoteeq.Tests.Unit;

public class JwtTokenServiceTests
{
    private readonly JwtOptions _options;
    private readonly JwtTokenService _service;

    public JwtTokenServiceTests()
    {
        _options = new JwtOptions
        {
            SecretKey = "SuperSecretUnitTestKeyForNextSpoteeq123456",
            Issuer = "NextSpoteeq.TestIssuer",
            Audience = "NextSpoteeq.TestAudience",
            ExpirationMinutes = 30
        };

        _service = new JwtTokenService(Options.Create(_options));
    }

    #region CreateToken

    [Fact]
    public void CreateToken_WhenValidUser_ReturnsJwtWithExpectedClaimsAndMetadata()
    {
        // Arrange
        var user = new User
        {
            Id = 17,
            Username = "spoteeq_user",
            Email = "user@nextspoteeq.dev",
            Theme = "dark"
        };

        // Act
        var tokenString = _service.CreateToken(user);

        // Assert
        Assert.False(string.IsNullOrWhiteSpace(tokenString));

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(tokenString);

        Assert.Equal(_options.Issuer, jwt.Issuer);
        Assert.Contains(_options.Audience, jwt.Audiences);
        Assert.Equal("17", jwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Sub).Value);
        Assert.Equal("user@nextspoteeq.dev", jwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Email).Value);
        Assert.Equal("spoteeq_user", jwt.Claims.First(c => c.Type == ClaimTypes.Name).Value);
        Assert.Contains(jwt.Claims, c => c.Type == JwtRegisteredClaimNames.Jti && !string.IsNullOrWhiteSpace(c.Value));
        Assert.True(jwt.ValidTo > DateTime.UtcNow.AddMinutes(25));
    }

    #endregion
}
