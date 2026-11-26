using TrackManagement.Domain.Entities;

namespace TrackManagement.Application.Abstractions.Persistence;

public interface IDspRepository
{
    Task<IReadOnlyList<Dsp>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Dsp>> GetByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken = default);
}
