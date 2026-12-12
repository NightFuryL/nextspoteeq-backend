namespace NextSpoteeq.Data.Entities;

public sealed class Album
{
    public long Id { get; set; }
    public long ArtistId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateOnly? ReleaseDate { get; set; }
    public string? CoverUrl { get; set; }

    public Artist Artist { get; set; } = null!;
    public ICollection<Track> Tracks { get; } = new List<Track>();
}
