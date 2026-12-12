namespace NextSpoteeq.Data.Entities;

public sealed class Artist
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public string? ImageUrl { get; set; }

    public ICollection<Album> Albums { get; } = new List<Album>();
    public ICollection<TrackArtist> TrackArtists { get; } = new List<TrackArtist>();
}
