using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NextSpoteeq.Server.Features.Podcast.Query.GetPodcastById;
using NextSpoteeq.Server.Features.Podcast.Query.GetPodcastEpisodes;
using NextSpoteeq.Server.Features.Podcast.Query.GetPodcasts;
using NextSpoteeq.Shared.Common;
using NextSpoteeq.Shared.DTOs.Podcast;

namespace NextSpoteeq.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[AllowAnonymous]
public class PodcastController : ControllerBase
{
    private readonly ISender _sender;

    public PodcastController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PageResponse<PodcastDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? q = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var podcasts = await _sender.Send(new GetPodcastsQuery(q, pageNumber, pageSize), cancellationToken);
        return Ok(podcasts);
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(PodcastDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var podcast = await _sender.Send(new GetPodcastByIdQuery(id), cancellationToken);
        return podcast is not null ? Ok(podcast) : NotFound();
    }

    [HttpGet("{id:long}/episodes")]
    [ProducesResponseType(typeof(PageResponse<PodcastEpisodeDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetEpisodes(
        long id,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var episodes = await _sender.Send(
            new GetPodcastEpisodesQuery(id, pageNumber, pageSize),
            cancellationToken);

        return episodes is not null ? Ok(episodes) : NotFound();
    }
}
