using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrackManagement.Domain.Entities;
using TrackManagement.Infrastructure.Persistence.Seed;

namespace TrackManagement.Infrastructure.Persistence.Configurations;

public class TrackDistributionConfiguration : IEntityTypeConfiguration<TrackDistribution>
{
    public void Configure(EntityTypeBuilder<TrackDistribution> builder)
    {
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Status).IsRequired().HasConversion<string>().HasMaxLength(20);

        // SQLite stores DateTime as text without a kind; mark values read back as UTC.
        builder.Property(d => d.SubmittedAt)
            .HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

        // Not unique: a rejected distribution can be resubmitted to the same DSP.
        builder.HasIndex(d => new { d.TrackId, d.DspId });

        builder.HasOne(d => d.Track)
            .WithMany(t => t.Distributions)
            .HasForeignKey(d => d.TrackId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(d => d.Dsp)
            .WithMany()
            .HasForeignKey(d => d.DspId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(SeedData.TrackDistributions);
    }
}
