using MediatR;
using NextSpoteeq.Shared.DTOs.Genre;

namespace NextSpoteeq.Server.Features.Genre.Query.GetGenreById;

public record GetGenreByIdQuery(int Id) : IRequest<GenreDto?>;
