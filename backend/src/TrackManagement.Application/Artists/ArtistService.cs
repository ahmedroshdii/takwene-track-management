using TrackManagement.Application.Abstractions.Persistence;
using TrackManagement.Domain.Common;
using TrackManagement.Domain.Entities;
using TrackManagement.Domain.Errors;

namespace TrackManagement.Application.Artists;

public sealed class ArtistService(IArtistRepository artists, IUnitOfWork unitOfWork) : IArtistService
{
    public async Task<IReadOnlyList<ArtistResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var all = await artists.GetAllAsync(cancellationToken);
        return all.Select(ToResponse).ToList();
    }

    public async Task<Result<ArtistResponse>> CreateAsync(CreateArtistRequest request, CancellationToken cancellationToken = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (await artists.EmailExistsAsync(email, cancellationToken))
            return ArtistErrors.DuplicateEmail(email);

        var artist = new Artist
        {
            Name = request.Name.Trim(),
            Email = email,
            Country = request.Country.Trim().ToUpperInvariant()
        };

        artists.Add(artist);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ToResponse(artist);
    }

    private static ArtistResponse ToResponse(Artist a) => new(a.Id, a.Name, a.Email, a.Country);
}
