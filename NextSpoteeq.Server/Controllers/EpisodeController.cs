using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NextSpoteeq.Server.Features.Episode.Query.GetEpisodeById;
using NextSpoteeq.Server.Features.Episode.Query.GetEpisodeStream;
using NextSpoteeq.Shared.DTOs.Podcast;

namespace NextSpoteeq.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class EpisodeController : ControllerBase
{
    private readonly ISender _sender;

    public EpisodeController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("{id:long}")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(PodcastEpisodeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var episode = await _sender.Send(new GetEpisodeByIdQuery(id), cancellationToken);
        return episode is not null ? Ok(episode) : NotFound();
    }

    [HttpGet("{id:long}/stream")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status206PartialContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status416RangeNotSatisfiable)]
    public async Task<IActionResult> StreamEpisode(long id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetEpisodeStreamQuery(id), cancellationToken);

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
