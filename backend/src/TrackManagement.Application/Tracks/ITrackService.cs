using TrackManagement.Domain.Common;

namespace TrackManagement.Application.Tracks;

public interface ITrackService
{
    Task<IReadOnlyList<TrackResponse>> GetAllAsync(TrackFilter filter, CancellationToken cancellationToken = default);
    Task<Result<TrackDetailsResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<TrackDetailsResponse>> CreateAsync(CreateTrackRequest request, CancellationToken cancellationToken = default);
    Task<Result<TrackDetailsResponse>> DistributeAsync(int id, DistributeTrackRequest request, CancellationToken cancellationToken = default);
    Task<Result<TrackDetailsResponse>> UpdateStatusAsync(int id, UpdateTrackStatusRequest request, CancellationToken cancellationToken = default);
}
