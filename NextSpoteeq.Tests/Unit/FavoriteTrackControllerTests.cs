using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NextSpoteeq.Server.Controllers;
using NextSpoteeq.Server.Features.Favorites.Command.AddTrackToFavorites;
using NextSpoteeq.Shared.DTOs.Favorites;

namespace NextSpoteeq.Tests.Unit;

public sealed class FavoriteTrackControllerTests
{
    private readonly Mock<ISender> _sender = new();
    private readonly FavoritesController _controller;

    public FavoriteTrackControllerTests()
    {
        _controller = new FavoritesController(_sender.Object);
    }

    [Fact]
    public async Task AddTrack_WithAuthenticatedUser_ReturnsOk()
    {
        SetUserClaim("42");
        _sender.Setup(sender => sender.Send(
                new AddTrackToFavoritesCommand(42, 100),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FavoriteTrackDto(100, true));

        var result = await _controller.AddTrack(
            100,
            CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        var dto = Assert.IsType<FavoriteTrackDto>(ok.Value);
        Assert.Equal(100, dto.TrackId);
        Assert.True(dto.IsFavorite);
    }

    [Fact]
    public async Task AddTrack_WithoutUserClaim_ReturnsUnauthorized()
    {
        SetUserClaim(null);

        var result = await _controller.AddTrack(
            100,
            CancellationToken.None);

        Assert.IsType<UnauthorizedResult>(result);
        _sender.Verify(
            sender => sender.Send(
                It.IsAny<AddTrackToFavoritesCommand>(),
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
