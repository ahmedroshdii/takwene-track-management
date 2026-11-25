namespace TrackManagement.Domain.Entities;

/// <summary>Digital Service Provider, e.g. Spotify, Apple Music, YouTube.</summary>
public class Dsp
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
