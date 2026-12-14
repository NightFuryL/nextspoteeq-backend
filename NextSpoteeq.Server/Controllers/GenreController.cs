using MediatR;
using Microsoft.AspNetCore.Mvc;
using NextSpoteeq.Server.Features.Genre.Query.GetAllGenres;
using NextSpoteeq.Server.Features.Genre.Query.GetGenreById;
using NextSpoteeq.Shared.DTOs.Genre;

namespace NextSpoteeq.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class GenreController : ControllerBase
{
    private readonly ISender _sender;

    public GenreController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<GenreDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var genres = await _sender.Send(new GetAllGenresQuery(), cancellationToken);
        return Ok(genres);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(GenreDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var genre = await _sender.Send(new GetGenreByIdQuery(id), cancellationToken);
        return genre is not null ? Ok(genre) : NotFound();
    }
}
