using MediatR;

namespace NextSpoteeq.Server.Features.Playlist.Command.DeletePlaylist;

public sealed record DeletePlaylistCommand(
    long Id,
    long UserId) : IRequest<bool>;
