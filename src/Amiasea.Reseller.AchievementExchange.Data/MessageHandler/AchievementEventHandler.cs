using System.Text.Json;
using Amiasea.Reseller.AchievementExchange.Contract.Message.Data;
using Amiasea.Reseller.AchievementExchange.Contract.Record;
using Amiasea.Reseller.AchievementExchange.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace Amiasea.Reseller.AchievementExchange.Data.MessageHandler;

public sealed class AchievementEventHandler(AchievementExchangeDbContext dbContext)
{
    public async Task<IReadOnlyList<AchievementEventRecord>> HandleAsync(
        AchievementEventQuery query,
        CancellationToken cancellationToken)
    {
        var achievements = await dbContext.Achievements
            .AsNoTracking()
            .OrderByDescending(x => x.OccurredAt)
            .ThenByDescending(x => x.Id)
            .ToListAsync(cancellationToken);

        return achievements.Select(x => new AchievementEventRecord(
            x.Id,
            x is QualifiedListingAchievement ? nameof(QualifiedListingAchievement) : x.GetType().Name,
            x.SourceCapability,
            x.OccurredAt,
            x.CorrelationId,
            x.TraceId,
            x.SpanId,
            x is QualifiedListingAchievement qualified
                ? JsonSerializer.Serialize(new
                {
                    qualified.ListingId,
                    qualified.CampaignId,
                    qualified.Reason,
                    qualified.ItemizedProductsJson
                })
                : null)).ToList();
    }
}
