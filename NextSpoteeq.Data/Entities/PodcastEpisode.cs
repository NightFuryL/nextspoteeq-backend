namespace NextSpoteeq.Data.Entities;

public sealed class PodcastEpisode
{
    public long Id { get; set; }
    public long PodcastId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTimeOffset? PublishedAt { get; set; }
    public int DurationSeconds { get; set; }
    public string AudioUrl { get; set; } = string.Empty;

    public Podcast Podcast { get; set; } = null!;
}
