using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NextSpoteeq.Server.Features.Favorites.Command.AddTrackToFavorites;
using NextSpoteeq.Shared.DTOs.Favorites;

namespace NextSpoteeq.Server.Controllers;

[ApiController]
[Route("api/favorites")]
[Authorize]
[Produces("application/json")]
public sealed class FavoritesController(ISender sender) : ControllerBase
{
    [HttpPost("{trackId:long}")]
    [ProducesResponseType(typeof(FavoriteTrackDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddTrack(
        long trackId,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await sender.Send(
            new AddTrackToFavoritesCommand(userId, trackId),
            cancellationToken);

        return Ok(result);
    }

    private bool TryGetUserId(out long userId)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        return long.TryParse(userIdClaim, out userId);
    }
}
