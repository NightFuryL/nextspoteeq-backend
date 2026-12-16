namespace NextSpoteeq.Data.Entities;

public sealed class User
{
    public long Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Theme { get; set; } = "dark";
    public int Volume { get; set; } = 75;
    public DateTimeOffset CreatedAt { get; set; }

    public ICollection<Playlist> Playlists { get; } = new List<Playlist>();
    public ICollection<LikedTrack> LikedTracks { get; } = new List<LikedTrack>();
}
