using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.Common.Data.Entity;
using Amiasea.Reseller.AchievementExchange.Data.Entity;

namespace Amiasea.Reseller.AchievementExchange.Data.Configuration;

public class AchievementConfiguration
{
    public void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Achievement>(builder =>
        {
            builder.ToTable("Achievements", "Exchange");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id).ValueGeneratedOnAdd();

            builder.Property(x => x.SourceCapability)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.OccurredAt)
                .IsRequired();

            builder.Property(x => x.CorrelationId)
                .HasMaxLength(100);

            builder.Property(x => x.TraceId)
                .HasMaxLength(32);

            builder.Property(x => x.SpanId)
                .HasMaxLength(16);
        });

        modelBuilder.Entity<Achievement>().UseTptMappingStrategy();

        modelBuilder.Entity<QualifiedListingAchievement>(builder =>
        {
            builder.ToTable("QualifiedListingAchievements", "Exchange");

            builder.Property(x => x.ListingId)
                .IsRequired();

            builder.Property(x => x.CampaignId)
                .IsRequired();

            builder.Property(x => x.Reason)
                .HasMaxLength(2000);
        });
    }
}
