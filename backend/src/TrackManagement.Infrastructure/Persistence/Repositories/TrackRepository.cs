using Microsoft.EntityFrameworkCore;
using TrackManagement.Application.Abstractions.Persistence;
using TrackManagement.Application.Tracks;
using TrackManagement.Domain.Entities;

namespace TrackManagement.Infrastructure.Persistence.Repositories;

public class TrackRepository(AppDbContext db) : ITrackRepository
{
    public async Task<IReadOnlyList<Track>> ListAsync(TrackFilter filter, CancellationToken cancellationToken = default)
    {
        var query = db.Tracks.AsNoTracking().Include(t => t.Artist).AsQueryable();

        if (filter.ArtistId is { } artistId)
            query = query.Where(t => t.ArtistId == artistId);

        if (!string.IsNullOrWhiteSpace(filter.Genre))
        {
            var genre = filter.Genre.Trim().ToLower();
            query = query.Where(t => t.Genre.ToLower() == genre);
        }

        if (filter.Status is { } status)
            query = query.Where(t => t.Status == status);

        return await query
            .OrderByDescending(t => t.ReleaseDate)
            .ThenBy(t => t.Title)
            .ToListAsync(cancellationToken);
    }

    public Task<Track?> GetWithDistributionsAsync(int id, CancellationToken cancellationToken = default) =>
        db.Tracks
            .Include(t => t.Artist)
            .Include(t => t.Distributions).ThenInclude(d => d.Dsp)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public Task<bool> IsrcExistsAsync(string isrc, CancellationToken cancellationToken = default) =>
        db.Tracks.AnyAsync(t => t.Isrc == isrc, cancellationToken);

    public void Add(Track track) => db.Tracks.Add(track);
}
