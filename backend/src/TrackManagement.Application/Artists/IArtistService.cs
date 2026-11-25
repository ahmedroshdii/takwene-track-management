using TrackManagement.Domain.Common;

namespace TrackManagement.Application.Artists;

public interface IArtistService
{
    Task<IReadOnlyList<ArtistResponse>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Result<ArtistResponse>> CreateAsync(CreateArtistRequest request, CancellationToken cancellationToken = default);
}
