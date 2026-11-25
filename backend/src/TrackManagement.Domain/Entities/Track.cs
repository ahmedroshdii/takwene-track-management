using TrackManagement.Domain.Common;
using TrackManagement.Domain.Enums;
using TrackManagement.Domain.Errors;

namespace TrackManagement.Domain.Entities;

public class Track
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int ArtistId { get; set; }
    public Artist Artist { get; set; } = null!;

    /// <summary>International Standard Recording Code, unique per track (e.g. "EGA012400001").</summary>
    public string Isrc { get; set; } = string.Empty;

    public DateOnly ReleaseDate { get; set; }
    public string Genre { get; set; } = string.Empty;
    public TrackStatus Status { get; private set; } = TrackStatus.Draft;

    public ICollection<TrackDistribution> Distributions { get; set; } = new List<TrackDistribution>();

    // Allowed lifecycle moves. Anything else is rejected.
    private static readonly Dictionary<TrackStatus, TrackStatus[]> AllowedTransitions = new()
    {
        [TrackStatus.Draft] = [TrackStatus.Submitted],
        [TrackStatus.Submitted] = [TrackStatus.Draft, TrackStatus.Distributed],
        [TrackStatus.Distributed] = []
    };

    public Result ChangeStatus(TrackStatus newStatus)
    {
        if (newStatus == Status)
            return Result.Success();

        if (!AllowedTransitions[Status].Contains(newStatus))
            return TrackErrors.InvalidStatusTransition(Status, newStatus);

        Status = newStatus;
        return Result.Success();
    }

    /// <summary>
    /// Submits the track to the given DSPs. A DSP that already has a pending or live
    /// distribution is rejected; a previously rejected DSP may be resubmitted.
    /// A draft track moves to Submitted.
    /// </summary>
    public Result<IReadOnlyList<TrackDistribution>> DistributeTo(IEnumerable<Dsp> dsps, DateTime submittedAtUtc)
    {
        var targets = dsps.DistinctBy(d => d.Id).ToList();

        if (targets.Count == 0)
            return TrackErrors.NoDspsSelected;

        // Validate everything first so a failure leaves the track untouched.
        var conflict = targets.FirstOrDefault(dsp => Distributions.Any(d =>
            d.DspId == dsp.Id && d.Status != DistributionStatus.Rejected));

        if (conflict is not null)
            return TrackErrors.AlreadyDistributed(conflict.Name);

        var created = targets
            .Select(dsp => new TrackDistribution
            {
                TrackId = Id,
                DspId = dsp.Id,
                Dsp = dsp,
                SubmittedAt = submittedAtUtc,
                Status = DistributionStatus.Pending
            })
            .ToList();

        foreach (var distribution in created)
            Distributions.Add(distribution);

        if (Status == TrackStatus.Draft)
            Status = TrackStatus.Submitted;

        // Explicit: implicit conversions from interface types (IReadOnlyList) are not allowed in C#.
        return Result<IReadOnlyList<TrackDistribution>>.Success(created);
    }
}
