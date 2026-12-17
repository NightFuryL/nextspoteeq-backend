namespace NextSpoteeq.Shared.DTOs.Podcast;

public record PodcastEpisodeDto
{
    public long Id { get; init; }

    public long PodcastId { get; init; }

    public string Title { get; init; } = string.Empty;

    public DateTimeOffset? PublishedAt { get; init; }

    public int DurationSeconds { get; init; }

    public string AudioUrl { get; init; } = string.Empty;
}
