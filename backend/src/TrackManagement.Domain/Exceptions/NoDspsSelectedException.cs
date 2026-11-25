namespace TrackManagement.Domain.Exceptions;

public class NoDspsSelectedException : TrackManagementException
{
    public NoDspsSelectedException()
        : base("At least one DSP must be selected to distribute a track.")
    {
    }
}
