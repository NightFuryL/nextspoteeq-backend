using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NextSpoteeq.Server.Features.UserSettings.Command.UpdateUserSettings;
using NextSpoteeq.Server.Features.UserSettings.Query.GetUserSettings;
using NextSpoteeq.Shared.DTOs.UserSettings;

namespace NextSpoteeq.Server.Controllers;

[ApiController]
[Route("api/user/settings")]
[Authorize]
[Produces("application/json")]
public class UserSettingsController : ControllerBase
{
    private readonly ISender _sender;

    public UserSettingsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(UserSettingsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetUserSettings(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var settings = await _sender.Send(new GetUserSettingsQuery(userId), cancellationToken);
        return settings is not null ? Ok(settings) : NotFound();
    }

    [HttpPut]
    [ProducesResponseType(typeof(UserSettingsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateUserSettings(
        [FromBody] UpdateUserSettingsRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var command = new UpdateUserSettingsCommand(userId, request.Theme, request.Volume);
        var updatedSettings = await _sender.Send(command, cancellationToken);
        return updatedSettings is not null ? Ok(updatedSettings) : NotFound();
    }

    private bool TryGetUserId(out long userId)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        return long.TryParse(userIdClaim, out userId);
    }
}

