using TrackManagement.Domain.Enums;

namespace TrackManagement.Domain.Exceptions;

public class CannotChangeTrackStatusException : TrackManagementException
{
    public CannotChangeTrackStatusException(TrackStatus status, TrackStatus newStatus)
        : base($"Cannot change track status from '{status}' to '{newStatus}'.")
    {
    }
}
