using System.ComponentModel.DataAnnotations;

namespace TrackManagement.Application.Artists;

public sealed record CreateArtistRequest
{
    [Required, StringLength(200)]
    public string Name { get; init; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; init; } = string.Empty;

    [Required]
    [RegularExpression("^[A-Za-z]{2}$", ErrorMessage = "Country must be a 2-letter ISO 3166-1 code, e.g. 'EG'.")]
    public string Country { get; init; } = string.Empty;
}

public sealed record ArtistResponse(int Id, string Name, string Email, string Country);
