namespace NextSpoteeq.Data.Entities;

public sealed class Playlist
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsPublic { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    public User User { get; set; } = null!;
    public ICollection<PlaylistTrack> PlaylistTracks { get; } = new List<PlaylistTrack>();
}
