using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NextSpoteeq.Server.Features.Catalog.Query.GetAllAlbums;
using NextSpoteeq.Server.Features.Catalog.Query.GetAllArtists;
using NextSpoteeq.Server.Features.Catalog.Query.GetAllTracks;
using NextSpoteeq.Shared.DTOs.Catalog;

namespace NextSpoteeq.Server.Controllers;

[ApiController]
[Route("api")]
[Produces("application/json")]
public sealed class CatalogController(ISender sender) : ControllerBase
{
    [HttpGet("tracks")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(List<TrackCatalogDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TrackCatalogDto>>> GetTracks(
        CancellationToken cancellationToken)
    {
        var tracks = await sender.Send(new GetAllTracksQuery(), cancellationToken);
        return Ok(tracks);
    }

    [HttpGet("albums")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(List<AlbumCatalogDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AlbumCatalogDto>>> GetAlbums(
        CancellationToken cancellationToken)
    {
        var albums = await sender.Send(new GetAllAlbumsQuery(), cancellationToken);
        return Ok(albums);
    }

    [HttpGet("artists")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(List<ArtistCatalogDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ArtistCatalogDto>>> GetArtists(
        CancellationToken cancellationToken)
    {
        var artists = await sender.Send(new GetAllArtistsQuery(), cancellationToken);
        return Ok(artists);
    }
}
