using Amiasea.Reseller.AchievementExchange.Contract.Message.Data;
using Amiasea.Reseller.AchievementExchange.Contract.Record;
using Amiasea.Reseller.AchievementExchange.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace Amiasea.Reseller.AchievementExchange.Data.MessageHandler;

public sealed class AchievementLedgerHandler(AchievementExchangeDbContext dbContext)
{
    public async Task<IReadOnlyList<QualifiedListingAchievementRecord>> HandleAsync(
        AchievementLedgerQuery query,
        CancellationToken cancellationToken)
    {
        return await dbContext.Achievements
            .AsNoTracking()
            .OfType<QualifiedListingAchievement>()
            .OrderByDescending(x => x.OccurredAt)
            .ThenByDescending(x => x.Id)
            .Select(x => new QualifiedListingAchievementRecord(
                x.Id,
                x.SourceCapability,
                x.OccurredAt,
                x.CorrelationId,
                x.TraceId,
                x.SpanId,
                x.ListingId,
                x.CampaignId,
                x.Reason,
                x.ItemizedProductsJson))
            .ToListAsync(cancellationToken);
    }
}
