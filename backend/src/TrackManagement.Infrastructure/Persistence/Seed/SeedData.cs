using TrackManagement.Domain.Entities;
using TrackManagement.Domain.Enums;

namespace TrackManagement.Infrastructure.Persistence.Seed;

/// <summary>
/// Sample data applied through migrations (HasData). Artists are fictional.
/// Values must be static (no DateTime.Now) or every migration would detect a change.
/// </summary>
internal static class SeedData
{
    public static readonly Dsp[] Dsps =
    [
        new() { Id = 1, Name = "Spotify" },
        new() { Id = 2, Name = "Apple Music" },
        new() { Id = 3, Name = "YouTube" }
    ];

    public static readonly Artist[] Artists =
    [
        new() { Id = 1, Name = "Layla Haddad", Email = "layla.haddad@example.com", Country = "LB" },
        new() { Id = 2, Name = "Omar El-Masry", Email = "omar.elmasry@example.com", Country = "EG" },
        new() { Id = 3, Name = "Noura Al-Qahtani", Email = "noura.alqahtani@example.com", Country = "SA" },
        new() { Id = 4, Name = "Yassine Benali", Email = "yassine.benali@example.com", Country = "MA" }
    ];

    // Track.Status has a private setter, so tracks are seeded as anonymous objects.
    public static readonly object[] Tracks =
    [
        Track(1, "Beirut Nights", 1, "LBA1A2400001", new DateOnly(2024, 3, 15), "Arabic Pop", TrackStatus.Distributed),
        Track(2, "Ghorba", 1, "LBA1A2500002", new DateOnly(2025, 9, 1), "Indie", TrackStatus.Submitted),
        Track(3, "Cedar Echoes", 1, "LBA1A2600003", new DateOnly(2026, 2, 14), "Arabic Pop", TrackStatus.Draft),
        Track(4, "Wust El Balad", 2, "EGB2B2400001", new DateOnly(2024, 7, 20), "Mahraganat", TrackStatus.Distributed),
        Track(5, "Nile Groove", 2, "EGB2B2500002", new DateOnly(2025, 11, 10), "Shaabi", TrackStatus.Submitted),
        Track(6, "Cairo Traffic", 2, "EGB2B2600003", new DateOnly(2026, 3, 1), "Hip-Hop", TrackStatus.Draft),
        Track(7, "Sahra", 3, "SAC3C2400001", new DateOnly(2024, 12, 5), "Khaleeji", TrackStatus.Distributed),
        Track(8, "Riyadh Lights", 3, "SAC3C2500002", new DateOnly(2025, 10, 18), "Khaleeji", TrackStatus.Submitted),
        Track(9, "Atlas Road", 4, "MAD4D2500001", new DateOnly(2025, 5, 22), "Rai", TrackStatus.Distributed),
        Track(10, "Medina Blues", 4, "MAD4D2600002", new DateOnly(2026, 4, 30), "Rai", TrackStatus.Draft)
    ];

    public static readonly TrackDistribution[] TrackDistributions =
    [
        // Beirut Nights: live everywhere
        Distribution(1, 1, 1, Utc(2024, 3, 1), DistributionStatus.Live),
        Distribution(2, 1, 2, Utc(2024, 3, 1), DistributionStatus.Live),
        Distribution(3, 1, 3, Utc(2024, 3, 1), DistributionStatus.Live),

        // Ghorba: awaiting DSP review
        Distribution(4, 2, 1, Utc(2025, 8, 20), DistributionStatus.Pending),
        Distribution(5, 2, 2, Utc(2025, 8, 20), DistributionStatus.Pending),

        // Wust El Balad: rejected by Apple Music
        Distribution(6, 4, 1, Utc(2024, 7, 5), DistributionStatus.Live),
        Distribution(7, 4, 2, Utc(2024, 7, 5), DistributionStatus.Rejected),
        Distribution(8, 4, 3, Utc(2024, 7, 5), DistributionStatus.Live),

        // Nile Groove
        Distribution(9, 5, 3, Utc(2025, 10, 28), DistributionStatus.Pending),

        // Sahra
        Distribution(10, 7, 1, Utc(2024, 11, 20), DistributionStatus.Live),
        Distribution(11, 7, 2, Utc(2024, 11, 20), DistributionStatus.Live),

        // Riyadh Lights: rejected by YouTube, others pending
        Distribution(12, 8, 1, Utc(2025, 10, 5), DistributionStatus.Pending),
        Distribution(13, 8, 2, Utc(2025, 10, 5), DistributionStatus.Pending),
        Distribution(14, 8, 3, Utc(2025, 10, 5), DistributionStatus.Rejected),

        // Atlas Road: live on two, YouTube added later
        Distribution(15, 9, 1, Utc(2025, 5, 10), DistributionStatus.Live),
        Distribution(16, 9, 2, Utc(2025, 5, 10), DistributionStatus.Live),
        Distribution(17, 9, 3, Utc(2025, 6, 1), DistributionStatus.Pending)
    ];

    private static object Track(int id, string title, int artistId, string isrc, DateOnly releaseDate, string genre, TrackStatus status) =>
        new
        {
            Id = id,
            Title = title,
            ArtistId = artistId,
            Isrc = isrc,
            ReleaseDate = releaseDate,
            Genre = genre,
            Status = status
        };

    private static TrackDistribution Distribution(int id, int trackId, int dspId, DateTime submittedAt, DistributionStatus status) =>
        new() { Id = id, TrackId = trackId, DspId = dspId, SubmittedAt = submittedAt, Status = status };

    private static DateTime Utc(int year, int month, int day) => new(year, month, day, 10, 0, 0, DateTimeKind.Utc);
}
