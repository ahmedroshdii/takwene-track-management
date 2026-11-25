using TrackManagement.Domain.Common;

namespace TrackManagement.Domain.Errors;

public static class ArtistErrors
{
    /// <summary>Used when another request (e.g. create track) references a missing artist.</summary>
    public static Error DoesNotExist(int id) =>
        Error.Validation("Artist.DoesNotExist", $"Artist with id '{id}' does not exist.");

    public static Error DuplicateEmail(string email) =>
        Error.Conflict("Artist.DuplicateEmail", $"An artist with email '{email}' already exists.");
}
