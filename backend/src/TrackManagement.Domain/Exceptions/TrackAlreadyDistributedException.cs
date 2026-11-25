namespace TrackManagement.Domain.Exceptions;

public class TrackAlreadyDistributedException : TrackManagementException
{
    public TrackAlreadyDistributedException(string dspName)
        : base($"Track is already distributed (or pending) on '{dspName}'.")
    {
    }
}
