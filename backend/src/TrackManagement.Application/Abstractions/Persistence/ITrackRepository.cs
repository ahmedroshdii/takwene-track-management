using TrackManagement.Application.Tracks;
using TrackManagement.Domain.Entities;

namespace TrackManagement.Application.Abstractions.Persistence;

public interface ITrackRepository
{
    /// <summary>Read-only list (not tracked) with the artist loaded.</summary>
    Task<IReadOnlyList<Track>> ListAsync(TrackFilter filter, CancellationToken cancellationToken = default);

    /// <summary>Tracked track with its artist and distributions (and their DSPs) loaded.</summary>
    Task<Track?> GetWithDistributionsAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> IsrcExistsAsync(string isrc, CancellationToken cancellationToken = default);
    void Add(Track track);
}
