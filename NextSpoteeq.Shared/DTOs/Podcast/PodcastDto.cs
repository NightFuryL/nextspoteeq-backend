namespace NextSpoteeq.Shared.DTOs.Podcast;

public record PodcastDto
{
    public long Id { get; init; }

    public string Title { get; init; } = string.Empty;

    public string Author { get; init; } = string.Empty;

    public string? Description { get; init; }

    public int EpisodesCount { get; init; }
}
