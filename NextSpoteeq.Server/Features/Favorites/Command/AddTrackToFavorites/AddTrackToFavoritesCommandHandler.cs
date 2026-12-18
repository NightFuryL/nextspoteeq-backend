using MediatR;
using Microsoft.EntityFrameworkCore;
using NextSpoteeq.Data;
using NextSpoteeq.Data.Entities;
using NextSpoteeq.Shared.DTOs.Favorites;

namespace NextSpoteeq.Server.Features.Favorites.Command.AddTrackToFavorites;

public sealed class AddTrackToFavoritesCommandHandler
    : IRequestHandler<AddTrackToFavoritesCommand, FavoriteTrackDto>
{
    private readonly NextSpoteeqDbContext _dbContext;

    public AddTrackToFavoritesCommandHandler(NextSpoteeqDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<FavoriteTrackDto> Handle(
        AddTrackToFavoritesCommand request,
        CancellationToken cancellationToken)
    {
        var userExists = await _dbContext.Users
            .AsNoTracking()
            .AnyAsync(user => user.Id == request.UserId, cancellationToken);

        if (!userExists)
        {
            throw new KeyNotFoundException("User not found.");
        }

        var trackExists = await _dbContext.Tracks
            .AsNoTracking()
            .AnyAsync(track => track.Id == request.TrackId, cancellationToken);

        if (!trackExists)
        {
            throw new KeyNotFoundException("Track not found.");
        }

        var existing = await _dbContext.LikedTracks
            .AsNoTracking()
            .AnyAsync(
                likedTrack =>
                    likedTrack.UserId == request.UserId &&
                    likedTrack.TrackId == request.TrackId,
                cancellationToken);

        if (existing)
        {
            return new FavoriteTrackDto(request.TrackId, true);
        }

        _dbContext.LikedTracks.Add(new LikedTrack
        {
            UserId = request.UserId,
            TrackId = request.TrackId,
            LikedAt = DateTimeOffset.UtcNow
        });

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            var relationExists = await _dbContext.LikedTracks
                .AsNoTracking()
                .AnyAsync(
                    likedTrack =>
                        likedTrack.UserId == request.UserId &&
                        likedTrack.TrackId == request.TrackId,
                    cancellationToken);

            if (!relationExists)
            {
                throw;
            }
        }

        return new FavoriteTrackDto(request.TrackId, true);
    }
}
