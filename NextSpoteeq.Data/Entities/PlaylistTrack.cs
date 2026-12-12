namespace NextSpoteeq.Data.Entities;

public sealed class PlaylistTrack
{
    public long PlaylistId { get; set; }
    public long TrackId { get; set; }
    public int Position { get; set; }
    public DateTimeOffset AddedAt { get; set; }

    public Playlist Playlist { get; set; } = null!;
    public Track Track { get; set; } = null!;
}
