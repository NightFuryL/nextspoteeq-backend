namespace NextSpoteeq.Data.Entities;

public sealed class Podcast
{
    public long Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string? Description { get; set; }

    public ICollection<PodcastEpisode> Episodes { get; } = new List<PodcastEpisode>();
}
