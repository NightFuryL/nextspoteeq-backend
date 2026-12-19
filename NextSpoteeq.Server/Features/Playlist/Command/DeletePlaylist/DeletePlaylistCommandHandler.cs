using MediatR;
using Microsoft.EntityFrameworkCore;
using NextSpoteeq.Data;

namespace NextSpoteeq.Server.Features.Playlist.Command.DeletePlaylist;

public sealed class DeletePlaylistCommandHandler
    : IRequestHandler<DeletePlaylistCommand, bool>
{
    private readonly NextSpoteeqDbContext _dbContext;

    public DeletePlaylistCommandHandler(NextSpoteeqDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> Handle(
        DeletePlaylistCommand request,
        CancellationToken cancellationToken)
    {
        var playlist = await _dbContext.Playlists
            .Include(item => item.PlaylistTracks)
            .SingleOrDefaultAsync(
                item => item.Id == request.Id && item.UserId == request.UserId,
                cancellationToken);

        if (playlist is null)
        {
            throw new KeyNotFoundException("Playlist not found.");
        }

        _dbContext.Playlists.Remove(playlist);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
