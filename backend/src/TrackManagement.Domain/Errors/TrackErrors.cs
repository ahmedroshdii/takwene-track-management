using TrackManagement.Domain.Common;
using TrackManagement.Domain.Enums;

namespace TrackManagement.Domain.Errors;

public static class TrackErrors
{
    public static Error NotFound(int id) =>
        Error.NotFound("Track.NotFound", $"Track with id '{id}' was not found.");

    public static Error DuplicateIsrc(string isrc) =>
        Error.Conflict("Track.DuplicateIsrc", $"A track with ISRC '{isrc}' already exists.");

    public static Error InvalidStatusTransition(TrackStatus from, TrackStatus to) =>
        Error.BusinessRule("Track.InvalidStatusTransition",
            $"Cannot change track status from '{from.ToString().ToLowerInvariant()}' to '{to.ToString().ToLowerInvariant()}'.");

    public static readonly Error NoDspsSelected =
        Error.Validation("Track.NoDspsSelected", "At least one DSP must be selected to distribute a track.");

    public static Error UnknownDsps(IEnumerable<int> ids) =>
        Error.Validation("Track.UnknownDsps", $"Unknown DSP id(s): {string.Join(", ", ids)}.");

    public static Error AlreadyDistributed(string dspName) =>
        Error.Conflict("Track.AlreadyDistributed", $"Track is already distributed (or pending) on '{dspName}'.");
}
