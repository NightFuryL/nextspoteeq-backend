using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NextSpoteeq.Server.Features.Audio.Query.GetTrackStream;

namespace NextSpoteeq.Server.Controllers;

[ApiController]
public class TrackStreamController : ControllerBase
{
    private readonly ISender _sender;

    public TrackStreamController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("/api/track/{id:long}/stream")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status206PartialContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status416RangeNotSatisfiable)]
    public async Task<IActionResult> StreamTrack(long id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetTrackStreamQuery(id), cancellationToken);

        if (result is null)
        {
            return NotFound();
        }

        return PhysicalFile(
            physicalPath: result.PhysicalPath,
            contentType: result.ContentType,
            enableRangeProcessing: true);
    }
}
