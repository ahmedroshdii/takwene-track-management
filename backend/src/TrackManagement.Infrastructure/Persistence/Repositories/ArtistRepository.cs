using Microsoft.EntityFrameworkCore;
using TrackManagement.Application.Abstractions.Persistence;
using TrackManagement.Domain.Entities;

namespace TrackManagement.Infrastructure.Persistence.Repositories;

public class ArtistRepository(AppDbContext db) : IArtistRepository
{
    public async Task<IReadOnlyList<Artist>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await db.Artists.AsNoTracking().OrderBy(a => a.Name).ToListAsync(cancellationToken);

    public Task<Artist?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        db.Artists.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

    public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default) =>
        db.Artists.AnyAsync(a => a.Email == email, cancellationToken);

    public void Add(Artist artist) => db.Artists.Add(artist);
}
