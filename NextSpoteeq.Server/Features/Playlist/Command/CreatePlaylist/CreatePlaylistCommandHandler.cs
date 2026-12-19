using MediatR;
using Microsoft.EntityFrameworkCore;
using NextSpoteeq.Data;
using NextSpoteeq.Shared.DTOs.Playlist;

namespace NextSpoteeq.Server.Features.Playlist.Command.CreatePlaylist;

public sealed class CreatePlaylistCommandHandler
    : IRequestHandler<CreatePlaylistCommand, PlaylistDto>
{
    private readonly NextSpoteeqDbContext _dbContext;

    public CreatePlaylistCommandHandler(NextSpoteeqDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PlaylistDto> Handle(
        CreatePlaylistCommand request,
        CancellationToken cancellationToken)
    {
        var userExists = await _dbContext.Users
            .AsNoTracking()
            .AnyAsync(user => user.Id == request.UserId, cancellationToken);

        if (!userExists)
        {
            throw new KeyNotFoundException("User not found.");
        }

        var playlist = new Data.Entities.Playlist
        {
            UserId = request.UserId,
            Title = request.Title.Trim(),
            IsPublic = request.IsPublic,
            CreatedAt = DateTimeOffset.UtcNow
        };

        _dbContext.Playlists.Add(playlist);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new PlaylistDto(
            playlist.Id,
            playlist.UserId,
            playlist.Title,
            playlist.IsPublic,
            playlist.CreatedAt);
    }
}
