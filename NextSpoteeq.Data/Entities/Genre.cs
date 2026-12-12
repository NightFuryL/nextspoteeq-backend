namespace NextSpoteeq.Data.Entities;

public sealed class Genre
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<Track> Tracks { get; } = new List<Track>();
}
