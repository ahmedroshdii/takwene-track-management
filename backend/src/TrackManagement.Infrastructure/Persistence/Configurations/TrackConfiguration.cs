using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrackManagement.Domain.Entities;
using TrackManagement.Infrastructure.Persistence.Seed;

namespace TrackManagement.Infrastructure.Persistence.Configurations;

public class TrackConfiguration : IEntityTypeConfiguration<Track>
{
    public void Configure(EntityTypeBuilder<Track> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Title).IsRequired().HasMaxLength(200);
        builder.Property(t => t.Isrc).IsRequired().HasMaxLength(12);
        builder.Property(t => t.Genre).IsRequired().HasMaxLength(50);

        // Stored as text ("Draft", "Submitted", ...) so the database is readable on its own.
        builder.Property(t => t.Status).IsRequired().HasConversion<string>().HasMaxLength(20);

        builder.HasIndex(t => t.Isrc).IsUnique();
        builder.HasIndex(t => t.Status);
        builder.HasIndex(t => t.Genre);

        builder.HasOne(t => t.Artist)
            .WithMany(a => a.Tracks)
            .HasForeignKey(t => t.ArtistId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(SeedData.Tracks);
    }
}
