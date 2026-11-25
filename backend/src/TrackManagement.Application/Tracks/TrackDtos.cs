using System.ComponentModel.DataAnnotations;
using TrackManagement.Domain.Enums;

namespace TrackManagement.Application.Tracks;

public sealed record TrackFilter(int? ArtistId, string? Genre, TrackStatus? Status);

public sealed record CreateTrackRequest
{
    [Required, StringLength(200)]
    public string Title { get; init; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "ArtistId is required.")]
    public int ArtistId { get; init; }

    /// <summary>12-character ISRC, hyphens optional: "EG-A1B-24-00001" or "EGA1B2400001".</summary>
    [Required]
    [RegularExpression("^[A-Za-z]{2}-?[A-Za-z0-9]{3}-?[0-9]{2}-?[0-9]{5}$",
        ErrorMessage = "ISRC must follow the format CC-XXX-YY-NNNNN, e.g. 'EG-A1B-24-00001'.")]
    public string Isrc { get; init; } = string.Empty;

    [Required]
    public DateOnly? ReleaseDate { get; init; }

    [Required, StringLength(50)]
    public string Genre { get; init; } = string.Empty;
}

public sealed record DistributeTrackRequest
{
    [Required, MinLength(1, ErrorMessage = "Select at least one DSP.")]
    public List<int> DspIds { get; init; } = [];
}

public sealed record UpdateTrackStatusRequest
{
    [Required]
    public TrackStatus? Status { get; init; }
}

public sealed record TrackResponse(
    int Id,
    string Title,
    int ArtistId,
    string ArtistName,
    string Isrc,
    DateOnly ReleaseDate,
    string Genre,
    TrackStatus Status);

public sealed record TrackDistributionResponse(
    int Id,
    int DspId,
    string DspName,
    DateTime SubmittedAt,
    DistributionStatus Status);

public sealed record TrackDetailsResponse(
    int Id,
    string Title,
    int ArtistId,
    string ArtistName,
    string Isrc,
    DateOnly ReleaseDate,
    string Genre,
    TrackStatus Status,
    IReadOnlyList<TrackDistributionResponse> Distributions);
