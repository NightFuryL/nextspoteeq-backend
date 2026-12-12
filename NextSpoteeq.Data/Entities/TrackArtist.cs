namespace NextSpoteeq.Data.Entities;

public sealed class TrackArtist
{
    public long TrackId { get; set; }
    public long ArtistId { get; set; }
    public string Role { get; set; } = "main";

    public Track Track { get; set; } = null!;
    public Artist Artist { get; set; } = null!;
}
