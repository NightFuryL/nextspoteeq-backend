using MediatR;
using NextSpoteeq.Shared.DTOs.Playlist;

namespace NextSpoteeq.Server.Features.Playlist.Command.UpdatePlaylist;

public sealed record UpdatePlaylistCommand(
    long Id,
    long UserId,
    string Title,
    bool IsPublic) : IRequest<PlaylistDto>;
