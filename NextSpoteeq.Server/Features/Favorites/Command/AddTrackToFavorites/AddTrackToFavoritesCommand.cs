using MediatR;
using NextSpoteeq.Shared.DTOs.Favorites;

namespace NextSpoteeq.Server.Features.Favorites.Command.AddTrackToFavorites;

public sealed record AddTrackToFavoritesCommand(
    long UserId,
    long TrackId) : IRequest<FavoriteTrackDto>;
