namespace NextSpoteeq.Shared.DTOs.Playlist;

/// <summary>Request for creating a playlist.</summary>
public sealed record CreatePlaylistRequest(string Title, bool IsPublic);
