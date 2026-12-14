using MediatR;
using Microsoft.AspNetCore.Mvc;
using NextSpoteeq.Server.Features.Home.Query.GetNewReleases;
using NextSpoteeq.Server.Features.Home.Query.GetRecommendations;
using NextSpoteeq.Shared.DTOs.Home;

namespace NextSpoteeq.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class HomeController : ControllerBase
{
    private readonly ISender _sender;

    public HomeController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("new-releases")]
    [ProducesResponseType(typeof(List<AlbumCardDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetNewReleases([FromQuery] int limit = 10, CancellationToken cancellationToken = default)
    {
        var albums = await _sender.Send(new GetNewReleasesQuery(limit), cancellationToken);
        return Ok(albums);
    }

    [HttpGet("recommendations")]
    [ProducesResponseType(typeof(List<RecommendedTrackDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRecommendations([FromQuery] int limit = 10, CancellationToken cancellationToken = default)
    {
        var tracks = await _sender.Send(new GetRecommendationsQuery(limit), cancellationToken);
        return Ok(tracks);
    }
}
