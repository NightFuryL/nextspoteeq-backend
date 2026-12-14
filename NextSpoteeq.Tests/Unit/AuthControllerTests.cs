using System.Security.Claims;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NextSpoteeq.Server.Controllers;
using NextSpoteeq.Server.Features.Auth.Command.Login;
using NextSpoteeq.Server.Features.Auth.Command.Register;
using NextSpoteeq.Server.Features.Auth.Query.GetCurrentUser;
using NextSpoteeq.Shared.DTOs.Auth;

namespace NextSpoteeq.Tests.Unit;

public class AuthControllerTests
{
    private readonly Mock<ISender> _senderMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly AuthController _controller;

    public AuthControllerTests()
    {
        _senderMock = new Mock<ISender>();
        _mapperMock = new Mock<IMapper>();
        _controller = new AuthController(_senderMock.Object, _mapperMock.Object);
    }

    #region Register

    [Fact]
    public async Task Register_WhenValidRequest_ReturnsCreatedAtActionWithAuthResponse()
    {
        // Arrange
        var request = new RegisterRequest("lev_dev", "lev@nextspoteeq.dev", "Secret1");
        var command = new RegisterCommand("lev_dev", "lev@nextspoteeq.dev", "Secret1");
        var expectedResponse = new AuthResponse(
            "jwt-token",
            new UserProfileDto
            {
                Id = 1,
                Username = "lev_dev",
                Email = "lev@nextspoteeq.dev",
                Theme = "dark",
                CreatedAt = DateTimeOffset.UtcNow
            });

        _mapperMock
            .Setup(m => m.Map<RegisterCommand>(request))
            .Returns(command);
        _senderMock
            .Setup(s => s.Send(command, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Register(request, CancellationToken.None);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(StatusCodes.Status201Created, createdResult.StatusCode);
        Assert.Equal(nameof(AuthController.GetMe), createdResult.ActionName);
        var payload = Assert.IsType<AuthResponse>(createdResult.Value);
        Assert.Equal("jwt-token", payload.Token);
        Assert.Equal("lev_dev", payload.User.Username);
        _senderMock.Verify(s => s.Send(command, It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion

    #region Login

    [Fact]
    public async Task Login_WhenValidCredentials_ReturnsOkWithAuthResponse()
    {
        // Arrange
        var request = new LoginRequest("lev_dev", "Secret1");
        var command = new LoginCommand("lev_dev", "Secret1");
        var expectedResponse = new AuthResponse(
            "jwt-token",
            new UserProfileDto
            {
                Id = 1,
                Username = "lev_dev",
                Email = "lev@nextspoteeq.dev",
                Theme = "dark",
                CreatedAt = DateTimeOffset.UtcNow
            });

        _mapperMock
            .Setup(m => m.Map<LoginCommand>(request))
            .Returns(command);
        _senderMock
            .Setup(s => s.Send(command, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Login(request, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);
        var payload = Assert.IsType<AuthResponse>(okResult.Value);
        Assert.Equal("jwt-token", payload.Token);
        _senderMock.Verify(s => s.Send(command, It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion

    #region GetMe

    [Fact]
    public async Task GetMe_WhenUserExists_ReturnsOkWithUserProfile()
    {
        // Arrange
        var profile = new UserProfileDto
        {
            Id = 42,
            Username = "lev_dev",
            Email = "lev@nextspoteeq.dev",
            Theme = "dark",
            CreatedAt = DateTimeOffset.UtcNow
        };

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(
                [
                    new Claim(ClaimTypes.NameIdentifier, "42")
                ], "TestAuth"))
            }
        };

        _senderMock
            .Setup(s => s.Send(new GetCurrentUserQuery(42), It.IsAny<CancellationToken>()))
            .ReturnsAsync(profile);

        // Act
        var result = await _controller.GetMe(CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);
        var payload = Assert.IsType<UserProfileDto>(okResult.Value);
        Assert.Equal(42, payload.Id);
        Assert.Equal("lev_dev", payload.Username);
    }

    [Fact]
    public async Task GetMe_WhenUserDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(
                [
                    new Claim(ClaimTypes.NameIdentifier, "999")
                ], "TestAuth"))
            }
        };

        _senderMock
            .Setup(s => s.Send(new GetCurrentUserQuery(999), It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserProfileDto?)null);

        // Act
        var result = await _controller.GetMe(CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task GetMe_WhenUserIdClaimMissing_ReturnsUnauthorized()
    {
        // Arrange
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity())
            }
        };

        // Act
        var result = await _controller.GetMe(CancellationToken.None);

        // Assert
        Assert.IsType<UnauthorizedResult>(result);
        _senderMock.Verify(s => s.Send(It.IsAny<GetCurrentUserQuery>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    #endregion
}
