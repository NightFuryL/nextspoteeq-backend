using MediatR;
using NextSpoteeq.Shared.DTOs.Playlist;

namespace NextSpoteeq.Server.Features.Playlist.Command.CreatePlaylist;

public sealed record CreatePlaylistCommand(
    long UserId,
    string Title,
    bool IsPublic) : IRequest<PlaylistDto>;
