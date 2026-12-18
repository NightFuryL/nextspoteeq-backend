namespace NextSpoteeq.Shared.DTOs.Favorites;

/// <summary>Indicates whether a track is in the authenticated user's favorites.</summary>
public sealed record FavoriteTrackDto(long TrackId, bool IsFavorite);
