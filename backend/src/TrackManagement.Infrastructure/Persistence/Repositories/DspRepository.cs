using Microsoft.EntityFrameworkCore;
using TrackManagement.Application.Abstractions.Persistence;
using TrackManagement.Domain.Entities;

namespace TrackManagement.Infrastructure.Persistence.Repositories;

public class DspRepository(AppDbContext db) : IDspRepository
{
    public async Task<IReadOnlyList<Dsp>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await db.Dsps.AsNoTracking().OrderBy(d => d.Name).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Dsp>> GetByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken = default) =>
        await db.Dsps.Where(d => ids.Contains(d.Id)).ToListAsync(cancellationToken);
}
