using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NextSpoteeq.Server.Features.Playlist.Command.CreatePlaylist;
using NextSpoteeq.Server.Features.Playlist.Command.DeletePlaylist;
using NextSpoteeq.Server.Features.Playlist.Command.UpdatePlaylist;
using NextSpoteeq.Shared.DTOs.Playlist;

namespace NextSpoteeq.Server.Controllers;

[ApiController]
[Route("api/playlists")]
[Authorize]
[Produces("application/json")]
public sealed class PlaylistsController(ISender sender) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(PlaylistDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create(
        [FromBody] CreatePlaylistRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var playlist = await sender.Send(
            new CreatePlaylistCommand(userId, request.Title, request.IsPublic),
            cancellationToken);

        return Created($"/api/playlists/{playlist.Id}", playlist);
    }

    [HttpPut("{id:long}")]
    [ProducesResponseType(typeof(PlaylistDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        long id,
        [FromBody] UpdatePlaylistRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var playlist = await sender.Send(
            new UpdatePlaylistCommand(id, userId, request.Title, request.IsPublic),
            cancellationToken);

        return Ok(playlist);
    }

    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        long id,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        await sender.Send(
            new DeletePlaylistCommand(id, userId),
            cancellationToken);

        return NoContent();
    }

    private bool TryGetUserId(out long userId)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        return long.TryParse(userIdClaim, out userId);
    }
}
