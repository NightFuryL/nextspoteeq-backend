using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NextSpoteeq.Data.Entities;
using NextSpoteeq.Server.Features.UserSettings.Command.UpdateUserSettings;
using NextSpoteeq.Server.Features.UserSettings.Query.GetUserSettings;
using NextSpoteeq.Server.Services;
using NextSpoteeq.Shared.DTOs.UserSettings;

namespace NextSpoteeq.Tests.Integration;

public class UserSettingsEndpointTests : IClassFixture<ApiWebApplicationFactory>
{
    private readonly ApiWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public UserSettingsEndpointTests(ApiWebApplicationFactory factory)
    {
        _factory = factory;
        _factory.SenderMock.Reset();
        _client = _factory.CreateClient();
    }

    #region GetUserSettings

    [Fact]
    public async Task GetUserSettings_WhenNoTokenProvided_ReturnsUnauthorized()
    {
        // Act
        var response = await _client.GetAsync("/api/user/settings");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetUserSettings_WhenValidTokenProvided_ReturnsOkWithSettings()
    {
        // Arrange
        var token = CreateTokenForUser(42);
        var expected = new UserSettingsDto { Theme = "dark", Volume = 75 };

        _factory.SenderMock
            .Setup(s => s.Send(new GetUserSettingsQuery(42), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/api/user/settings");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<UserSettingsDto>();
        Assert.NotNull(payload);
        Assert.Equal("dark", payload.Theme);
        Assert.Equal(75, payload.Volume);
    }

    [Fact]
    public async Task GetUserSettings_WhenUserNotFound_ReturnsNotFound()
    {
        // Arrange
        var token = CreateTokenForUser(404);

        _factory.SenderMock
            .Setup(s => s.Send(new GetUserSettingsQuery(404), It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserSettingsDto?)null);

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/api/user/settings");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    #endregion

    #region UpdateUserSettings

    [Fact]
    public async Task UpdateUserSettings_WhenNoTokenProvided_ReturnsUnauthorized()
    {
        // Arrange
        var request = new UpdateUserSettingsRequest("light", 60);

        // Act
        var response = await _client.PutAsJsonAsync("/api/user/settings", request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UpdateUserSettings_WhenValidRequest_ReturnsOkWithUpdatedSettings()
    {
        // Arrange
        var token = CreateTokenForUser(42);
        var request = new UpdateUserSettingsRequest("light", 60);
        var expected = new UserSettingsDto { Theme = "light", Volume = 60 };

        _factory.SenderMock
            .Setup(s => s.Send(
                new UpdateUserSettingsCommand(42, "light", 60),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.PutAsJsonAsync("/api/user/settings", request);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<UserSettingsDto>();
        Assert.NotNull(payload);
        Assert.Equal("light", payload.Theme);
        Assert.Equal(60, payload.Volume);
    }

    [Fact]
    public async Task UpdateUserSettings_WhenValidationFails_ReturnsBadRequestProblemDetails()
    {
        // Arrange
        var token = CreateTokenForUser(42);
        var request = new UpdateUserSettingsRequest("neon", 150);
        var failures = new List<ValidationFailure>
        {
            new("Theme", "Theme must be either 'dark' or 'light'"),
            new("Volume", "Volume must be between 0 and 100")
        };

        _factory.SenderMock
            .Setup(s => s.Send(It.IsAny<UpdateUserSettingsCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ValidationException(failures));

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.PutAsJsonAsync("/api/user/settings", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal(400, problem.Status);
        Assert.Equal("Validation error", problem.Title);
    }

    [Fact]
    public async Task UpdateUserSettings_WhenUserNotFound_ReturnsNotFound()
    {
        // Arrange
        var token = CreateTokenForUser(404);
        var request = new UpdateUserSettingsRequest("light", 60);

        _factory.SenderMock
            .Setup(s => s.Send(
                new UpdateUserSettingsCommand(404, "light", 60),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserSettingsDto?)null);

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.PutAsJsonAsync("/api/user/settings", request);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    #endregion

    private string CreateTokenForUser(long userId)
    {
        var user = new User
        {
            Id = userId,
            Username = $"user_{userId}",
            Email = $"user_{userId}@nextspoteeq.dev",
            Theme = "dark",
            Volume = 75
        };

        using var scope = _factory.Services.CreateScope();
        var tokenService = scope.ServiceProvider.GetRequiredService<IJwtTokenService>();
        return tokenService.CreateToken(user);
    }
}
