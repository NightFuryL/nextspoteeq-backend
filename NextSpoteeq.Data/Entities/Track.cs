namespace NextSpoteeq.Data.Entities;

public sealed class Track
{
    public long Id { get; set; }
    public long? AlbumId { get; set; }
    public int? GenreId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int DurationSeconds { get; set; }
    public int? TrackNumber { get; set; }
    public string AudioUrl { get; set; } = string.Empty;

    public Album? Album { get; set; }
    public Genre? Genre { get; set; }
    public ICollection<TrackArtist> TrackArtists { get; } = new List<TrackArtist>();
    public ICollection<PlaylistTrack> PlaylistTracks { get; } = new List<PlaylistTrack>();
    public ICollection<LikedTrack> LikedTracks { get; } = new List<LikedTrack>();
}
