using TrackManagement.Application.Abstractions.Persistence;

namespace TrackManagement.Application.Dsps;

public sealed record DspResponse(int Id, string Name);

public interface IDspService
{
    Task<IReadOnlyList<DspResponse>> GetAllAsync(CancellationToken cancellationToken = default);
}

public sealed class DspService(IDspRepository dsps) : IDspService
{
    public async Task<IReadOnlyList<DspResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var all = await dsps.GetAllAsync(cancellationToken);
        return all.Select(d => new DspResponse(d.Id, d.Name)).ToList();
    }
}
