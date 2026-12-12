namespace NextSpoteeq.Data.Entities;

public sealed class LikedTrack
{
    public long UserId { get; set; }
    public long TrackId { get; set; }
    public DateTimeOffset LikedAt { get; set; }

    public User User { get; set; } = null!;
    public Track Track { get; set; } = null!;
}
