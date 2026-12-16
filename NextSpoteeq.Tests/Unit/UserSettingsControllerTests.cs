using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NextSpoteeq.Server.Controllers;
using NextSpoteeq.Server.Features.UserSettings.Command.UpdateUserSettings;
using NextSpoteeq.Server.Features.UserSettings.Query.GetUserSettings;
using NextSpoteeq.Shared.DTOs.UserSettings;

namespace NextSpoteeq.Tests.Unit;

public class UserSettingsControllerTests
{
    private readonly Mock<ISender> _senderMock;
    private readonly UserSettingsController _controller;

    public UserSettingsControllerTests()
    {
        _senderMock = new Mock<ISender>();
        _controller = new UserSettingsController(_senderMock.Object);
    }

    #region GetUserSettings

    [Fact]
    public async Task GetUserSettings_WhenUserExists_ReturnsOkWithSettings()
    {
        // Arrange
        var expected = new UserSettingsDto { Theme = "dark", Volume = 75 };
        SetUserClaim("42");

        _senderMock
            .Setup(s => s.Send(new GetUserSettingsQuery(42), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.GetUserSettings(CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);
        var payload = Assert.IsType<UserSettingsDto>(okResult.Value);
        Assert.Equal("dark", payload.Theme);
        Assert.Equal(75, payload.Volume);
    }

    [Fact]
    public async Task GetUserSettings_WhenUserDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        SetUserClaim("999");

        _senderMock
            .Setup(s => s.Send(new GetUserSettingsQuery(999), It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserSettingsDto?)null);

        // Act
        var result = await _controller.GetUserSettings(CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task GetUserSettings_WhenUserIdClaimMissing_ReturnsUnauthorized()
    {
        // Arrange
        SetUserClaim(null);

        // Act
        var result = await _controller.GetUserSettings(CancellationToken.None);

        // Assert
        Assert.IsType<UnauthorizedResult>(result);
        _senderMock.Verify(
            s => s.Send(It.IsAny<GetUserSettingsQuery>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    #endregion

    #region UpdateUserSettings

    [Fact]
    public async Task UpdateUserSettings_WhenValidRequest_ReturnsOkWithUpdatedSettings()
    {
        // Arrange
        var request = new UpdateUserSettingsRequest("light", 50);
        var expected = new UserSettingsDto { Theme = "light", Volume = 50 };
        SetUserClaim("42");

        _senderMock
            .Setup(s => s.Send(
                new UpdateUserSettingsCommand(42, "light", 50),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.UpdateUserSettings(request, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);
        var payload = Assert.IsType<UserSettingsDto>(okResult.Value);
        Assert.Equal("light", payload.Theme);
        Assert.Equal(50, payload.Volume);
    }

    [Fact]
    public async Task UpdateUserSettings_WhenUserDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var request = new UpdateUserSettingsRequest("light", 50);
        SetUserClaim("999");

        _senderMock
            .Setup(s => s.Send(
                new UpdateUserSettingsCommand(999, "light", 50),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserSettingsDto?)null);

        // Act
        var result = await _controller.UpdateUserSettings(request, CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task UpdateUserSettings_WhenUserIdClaimMissing_ReturnsUnauthorized()
    {
        // Arrange
        var request = new UpdateUserSettingsRequest("light", 50);
        SetUserClaim(null);

        // Act
        var result = await _controller.UpdateUserSettings(request, CancellationToken.None);

        // Assert
        Assert.IsType<UnauthorizedResult>(result);
        _senderMock.Verify(
            s => s.Send(It.IsAny<UpdateUserSettingsCommand>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    #endregion

    private void SetUserClaim(string? userId)
    {
        var claims = userId is not null
            ? new[] { new Claim(ClaimTypes.NameIdentifier, userId) }
            : Array.Empty<Claim>();

        var identity = userId is not null
            ? new ClaimsIdentity(claims, "TestAuth")
            : new ClaimsIdentity();

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(identity)
            }
        };
    }
}
