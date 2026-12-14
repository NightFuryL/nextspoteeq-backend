using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NextSpoteeq.Data.Entities;
using NextSpoteeq.Server.Features.Auth.Command.Login;
using NextSpoteeq.Server.Features.Auth.Command.Register;
using NextSpoteeq.Server.Features.Auth.Query.GetCurrentUser;
using NextSpoteeq.Server.Services;
using NextSpoteeq.Shared.DTOs.Auth;

namespace NextSpoteeq.Tests.Integration;

public class AuthEndpointTests : IClassFixture<ApiWebApplicationFactory>
{
    private readonly ApiWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public AuthEndpointTests(ApiWebApplicationFactory factory)
    {
        _factory = factory;
        _factory.SenderMock.Reset();
        _client = _factory.CreateClient();
    }

    #region Register

    [Fact]
    public async Task Register_WhenValidRequest_ReturnsCreatedWithAuthResponse()
    {
        // Arrange
        var request = new RegisterRequest("lev_dev", "lev@nextspoteeq.dev", "Secret1");
        var expectedResponse = new AuthResponse(
            "signed-jwt-token",
            new UserProfileDto
            {
                Id = 1,
                Username = "lev_dev",
                Email = "lev@nextspoteeq.dev",
                Theme = "dark",
                CreatedAt = DateTimeOffset.UtcNow
            });

        _factory.SenderMock
            .Setup(s => s.Send(It.IsAny<RegisterCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/register", request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(payload);
        Assert.Equal("signed-jwt-token", payload.Token);
        Assert.Equal("lev_dev", payload.User.Username);
    }

    [Fact]
    public async Task Register_WhenValidationFails_ReturnsBadRequestProblemDetails()
    {
        // Arrange
        var request = new RegisterRequest("a", "bad-email", "123");
        var failures = new List<ValidationFailure>
        {
            new("Password", "Password must be at least 6 characters long")
        };

        _factory.SenderMock
            .Setup(s => s.Send(It.IsAny<RegisterCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ValidationException(failures));

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/register", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal(400, problem.Status);
        Assert.Equal("Validation error", problem.Title);
    }

    [Fact]
    public async Task Register_WhenUserAlreadyExists_ReturnsConflictProblemDetails()
    {
        // Arrange
        var request = new RegisterRequest("lev_dev", "lev@nextspoteeq.dev", "Secret1");

        _factory.SenderMock
            .Setup(s => s.Send(It.IsAny<RegisterCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("User with email 'lev@nextspoteeq.dev' already exists."));

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/register", request);

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal(409, problem.Status);
        Assert.Equal("Conflict", problem.Title);
    }

    #endregion

    #region Login

    [Fact]
    public async Task Login_WhenValidCredentials_ReturnsOkWithAuthResponse()
    {
        // Arrange
        var request = new LoginRequest("lev_dev", "Secret1");
        var expectedResponse = new AuthResponse(
            "signed-jwt-token",
            new UserProfileDto
            {
                Id = 1,
                Username = "lev_dev",
                Email = "lev@nextspoteeq.dev",
                Theme = "dark",
                CreatedAt = DateTimeOffset.UtcNow
            });

        _factory.SenderMock
            .Setup(s => s.Send(It.IsAny<LoginCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", request);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(payload);
        Assert.Equal("signed-jwt-token", payload.Token);
        Assert.Equal("lev@nextspoteeq.dev", payload.User.Email);
    }

    [Fact]
    public async Task Login_WhenInvalidCredentials_ReturnsUnauthorizedProblemDetails()
    {
        // Arrange
        var request = new LoginRequest("lev_dev", "WrongPass1");

        _factory.SenderMock
            .Setup(s => s.Send(It.IsAny<LoginCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new UnauthorizedAccessException("Invalid credentials."));

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal(401, problem.Status);
        Assert.Equal("Unauthorized", problem.Title);
    }

    #endregion

    #region GetMe

    [Fact]
    public async Task GetMe_WhenNoTokenProvided_ReturnsUnauthorized()
    {
        // Act
        var response = await _client.GetAsync("/api/auth/me");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetMe_WhenValidTokenProvided_ReturnsOkWithUserProfile()
    {
        // Arrange
        var user = new User
        {
            Id = 42,
            Username = "lev_dev",
            Email = "lev@nextspoteeq.dev",
            Theme = "dark"
        };

        string token;
        using (var scope = _factory.Services.CreateScope())
        {
            var tokenService = scope.ServiceProvider.GetRequiredService<IJwtTokenService>();
            token = tokenService.CreateToken(user);
        }

        var expectedProfile = new UserProfileDto
        {
            Id = 42,
            Username = "lev_dev",
            Email = "lev@nextspoteeq.dev",
            Theme = "dark",
            CreatedAt = DateTimeOffset.UtcNow
        };

        _factory.SenderMock
            .Setup(s => s.Send(new GetCurrentUserQuery(42), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedProfile);

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/api/auth/me");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<UserProfileDto>();
        Assert.NotNull(payload);
        Assert.Equal(42, payload.Id);
        Assert.Equal("lev_dev", payload.Username);
    }

    [Fact]
    public async Task GetMe_WhenValidTokenButUserNotFound_ReturnsNotFound()
    {
        // Arrange
        var user = new User
        {
            Id = 404,
            Username = "ghost",
            Email = "ghost@nextspoteeq.dev",
            Theme = "dark"
        };

        string token;
        using (var scope = _factory.Services.CreateScope())
        {
            var tokenService = scope.ServiceProvider.GetRequiredService<IJwtTokenService>();
            token = tokenService.CreateToken(user);
        }

        _factory.SenderMock
            .Setup(s => s.Send(new GetCurrentUserQuery(404), It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserProfileDto?)null);

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/api/auth/me");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    #endregion
}
