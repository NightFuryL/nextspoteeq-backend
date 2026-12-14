using MediatR;
using NextSpoteeq.Shared.DTOs.Genre;

namespace NextSpoteeq.Server.Features.Genre.Query.GetAllGenres;

public record GetAllGenresQuery() : IRequest<List<GenreDto>>;
