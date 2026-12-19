namespace NextSpoteeq.Shared.DTOs.Playlist;

/// <summary>Request for updating a playlist.</summary>
public sealed record UpdatePlaylistRequest(string Title, bool IsPublic);
