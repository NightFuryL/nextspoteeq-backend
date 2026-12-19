using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NextSpoteeq.Server.Controllers;
using NextSpoteeq.Server.Features.Playlist.Command.CreatePlaylist;
using NextSpoteeq.Server.Features.Playlist.Command.DeletePlaylist;
using NextSpoteeq.Server.Features.Playlist.Command.UpdatePlaylist;
using NextSpoteeq.Shared.DTOs.Playlist;

namespace NextSpoteeq.Tests.Unit;

public sealed class PlaylistControllerTests
{
    private readonly Mock<ISender> _sender = new();
    private readonly PlaylistsController _controller;

    public PlaylistControllerTests()
    {
        _controller = new PlaylistsController(_sender.Object);
    }

    [Fact]
    public async Task Create_UsesAuthenticatedUserAndReturnsCreated()
    {
        SetUserClaim("42");
        var dto = new PlaylistDto(
            5,
            42,
            "Favorites",
            true,
            DateTimeOffset.UtcNow);
        _sender.Setup(sender => sender.Send(
                new CreatePlaylistCommand(42, "Favorites", true),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var result = await _controller.Create(
            new CreatePlaylistRequest("Favorites", true),
            CancellationToken.None);

        var created = Assert.IsType<CreatedResult>(result);
        Assert.Equal(StatusCodes.Status201Created, created.StatusCode);
        Assert.Equal(dto, Assert.IsType<PlaylistDto>(created.Value));
    }

    [Fact]
    public async Task Update_UsesAuthenticatedUserAndReturnsOk()
    {
        SetUserClaim("42");
        var dto = new PlaylistDto(
            5,
            42,
            "Road trip",
            false,
            DateTimeOffset.UtcNow);
        _sender.Setup(sender => sender.Send(
                new UpdatePlaylistCommand(5, 42, "Road trip", false),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var result = await _controller.Update(
            5,
            new UpdatePlaylistRequest("Road trip", false),
            CancellationToken.None);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task Delete_UsesAuthenticatedUserAndReturnsNoContent()
    {
        SetUserClaim("42");
        _sender.Setup(sender => sender.Send(
                new DeletePlaylistCommand(5, 42),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _controller.Delete(5, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Create_WithoutClaimReturnsUnauthorized()
    {
        SetUserClaim(null);

        var result = await _controller.Create(
            new CreatePlaylistRequest("Favorites", true),
            CancellationToken.None);

        Assert.IsType<UnauthorizedResult>(result);
        _sender.Verify(
            sender => sender.Send(
                It.IsAny<CreatePlaylistCommand>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    private void SetUserClaim(string? userId)
    {
        var claims = userId is null
            ? []
            : new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        var identity = userId is null
            ? new ClaimsIdentity()
            : new ClaimsIdentity(claims, "TestAuth");

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(identity)
            }
        };
    }
}
