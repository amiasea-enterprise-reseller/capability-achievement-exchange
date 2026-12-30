using System.Diagnostics;
using Amiasea.Reseller.AchievementExchange.Contract.Message.Data;
using Amiasea.Reseller.AchievementExchange.Contract.Record;
using Amiasea.Reseller.AchievementExchange.Data.Entity;
using Amiasea.Reseller.AchievementExchange.Data.Mappings;
using Wolverine;

namespace Amiasea.Reseller.AchievementExchange.Data.MessageHandler;

public sealed class QualifiedListingAchievementRegistrationHandler(
    AchievementExchangeDbContext dbContext,
    IMessageBus messageBus)
{
    public async Task<QualifiedListingAchievementRecord> HandleAsync(
        QualifiedListingAchievementRegistrationInfoMessage message,
        CancellationToken cancellationToken)
    {
        // Capture the emitter's trace context so later reconciliation can be
        // correlated back to it. Tracing ends when a consumer enters a new
        // domain's reconciliation.
        var activity = Activity.Current;

        var achievement = new QualifiedListingAchievement
        {
            SourceCapability = message.SourceCapability,
            OccurredAt = message.OccurredAt,
            CorrelationId = message.CorrelationId,
            TraceId = activity?.TraceId.ToString(),
            SpanId = activity?.SpanId.ToString(),
            ListingId = message.ListingId,
            CampaignId = message.CampaignId,
            Reason = message.Reason,
            ItemizedProductsJson = message.ItemizedProductsJson
        };

        dbContext.Achievements.Add(achievement);
        await dbContext.SaveChangesAsync(cancellationToken);

        await messageBus.PublishAsync(
            new AchievementLoggedInfoMessage(
                achievement.Id,
                nameof(QualifiedListingAchievement),
                achievement.SourceCapability,
                achievement.OccurredAt,
                achievement.CorrelationId,
                achievement.TraceId,
                achievement.SpanId));

        return AchievementMapper.ToRecord(achievement);
    }
}
