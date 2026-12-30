using Amiasea.Reseller.AchievementExchange.Contract.Record;
using Amiasea.Reseller.AchievementExchange.Data.Entity;

namespace Amiasea.Reseller.AchievementExchange.Data.Mappings;

public static class AchievementMapper
{
    public static QualifiedListingAchievementRecord ToRecord(QualifiedListingAchievement achievement) =>
        new(
            achievement.Id,
            achievement.SourceCapability,
            achievement.OccurredAt,
            achievement.CorrelationId,
            achievement.TraceId,
            achievement.SpanId,
            achievement.ListingId,
            achievement.CampaignId,
            achievement.Reason,
            achievement.ItemizedProductsJson);
}
