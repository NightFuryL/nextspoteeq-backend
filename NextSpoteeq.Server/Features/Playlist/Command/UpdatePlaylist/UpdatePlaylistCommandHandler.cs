using MediatR;
using Microsoft.EntityFrameworkCore;
using NextSpoteeq.Data;
using NextSpoteeq.Shared.DTOs.Playlist;

namespace NextSpoteeq.Server.Features.Playlist.Command.UpdatePlaylist;

public sealed class UpdatePlaylistCommandHandler
    : IRequestHandler<UpdatePlaylistCommand, PlaylistDto>
{
    private readonly NextSpoteeqDbContext _dbContext;

    public UpdatePlaylistCommandHandler(NextSpoteeqDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PlaylistDto> Handle(
        UpdatePlaylistCommand request,
        CancellationToken cancellationToken)
    {
        var playlist = await _dbContext.Playlists
            .SingleOrDefaultAsync(
                item => item.Id == request.Id && item.UserId == request.UserId,
                cancellationToken);

        if (playlist is null)
        {
            throw new KeyNotFoundException("Playlist not found.");
        }

        playlist.Title = request.Title.Trim();
        playlist.IsPublic = request.IsPublic;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new PlaylistDto(
            playlist.Id,
            playlist.UserId,
            playlist.Title,
            playlist.IsPublic,
            playlist.CreatedAt);
    }
}
