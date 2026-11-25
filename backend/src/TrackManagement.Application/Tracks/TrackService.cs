using TrackManagement.Application.Abstractions.Persistence;
using TrackManagement.Domain.Common;
using TrackManagement.Domain.Entities;
using TrackManagement.Domain.Errors;

namespace TrackManagement.Application.Tracks;

public sealed class TrackService(
    ITrackRepository tracks,
    IArtistRepository artists,
    IDspRepository dsps,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : ITrackService
{
    public async Task<IReadOnlyList<TrackResponse>> GetAllAsync(TrackFilter filter, CancellationToken cancellationToken = default)
    {
        var result = await tracks.ListAsync(filter, cancellationToken);
        return result.Select(ToResponse).ToList();
    }

    public async Task<Result<TrackDetailsResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var track = await tracks.GetWithDistributionsAsync(id, cancellationToken);
        if (track is null)
            return TrackErrors.NotFound(id);

        return ToDetails(track);
    }

    public async Task<Result<TrackDetailsResponse>> CreateAsync(CreateTrackRequest request, CancellationToken cancellationToken = default)
    {
        var artist = await artists.GetByIdAsync(request.ArtistId, cancellationToken);
        if (artist is null)
            return ArtistErrors.DoesNotExist(request.ArtistId);

        var isrc = NormalizeIsrc(request.Isrc);

        if (await tracks.IsrcExistsAsync(isrc, cancellationToken))
            return TrackErrors.DuplicateIsrc(isrc);

        var track = new Track
        {
            Title = request.Title.Trim(),
            ArtistId = artist.Id,
            Artist = artist,
            Isrc = isrc,
            ReleaseDate = request.ReleaseDate!.Value,
            Genre = request.Genre.Trim()
        };

        tracks.Add(track);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDetails(track);
    }

    public async Task<Result<TrackDetailsResponse>> DistributeAsync(int id, DistributeTrackRequest request, CancellationToken cancellationToken = default)
    {
        var track = await tracks.GetWithDistributionsAsync(id, cancellationToken);
        if (track is null)
            return TrackErrors.NotFound(id);

        var requestedIds = request.DspIds.Distinct().ToList();
        var found = await dsps.GetByIdsAsync(requestedIds, cancellationToken);

        var unknownIds = requestedIds.Except(found.Select(d => d.Id)).ToList();
        if (unknownIds.Count > 0)
            return TrackErrors.UnknownDsps(unknownIds);

        var distributed = track.DistributeTo(found, timeProvider.GetUtcNow().UtcDateTime);
        if (distributed.IsFailure)
            return distributed.Error;

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDetails(track);
    }

    public async Task<Result<TrackDetailsResponse>> UpdateStatusAsync(int id, UpdateTrackStatusRequest request, CancellationToken cancellationToken = default)
    {
        var track = await tracks.GetWithDistributionsAsync(id, cancellationToken);
        if (track is null)
            return TrackErrors.NotFound(id);

        var changed = track.ChangeStatus(request.Status!.Value);
        if (changed.IsFailure)
            return changed.Error;

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDetails(track);
    }

    private static string NormalizeIsrc(string isrc) => isrc.Replace("-", string.Empty).Trim().ToUpperInvariant();

    private static TrackResponse ToResponse(Track t) =>
        new(t.Id, t.Title, t.ArtistId, t.Artist.Name, t.Isrc, t.ReleaseDate, t.Genre, t.Status);

    private static TrackDetailsResponse ToDetails(Track t) =>
        new(t.Id, t.Title, t.ArtistId, t.Artist.Name, t.Isrc, t.ReleaseDate, t.Genre, t.Status,
            t.Distributions
                .OrderBy(d => d.SubmittedAt)
                .Select(d => new TrackDistributionResponse(d.Id, d.DspId, d.Dsp.Name, d.SubmittedAt, d.Status))
                .ToList());
}
