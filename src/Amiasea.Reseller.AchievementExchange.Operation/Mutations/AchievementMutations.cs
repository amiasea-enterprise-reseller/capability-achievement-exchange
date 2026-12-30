using Amiasea.Reseller.AchievementExchange.Contract.Message.Data;
using Amiasea.Reseller.AchievementExchange.Contract.Record;
using HotChocolate.Types;
using Wolverine;

namespace Amiasea.Reseller.AchievementExchange.Operation.Mutations;

[MutationType]
public static partial class AchievementMutations
{
    public static async Task<QualifiedListingAchievementRecord> RegisterQualifiedListingAchievementAsync(
        int listingId,
        int campaignId,
        string? reason,
        string sourceCapability,
        DateTime occurredAt,
        string? correlationId,
        string? itemizedProductsJson,
        IMessageBus bus,
        CancellationToken cancellationToken)
    {
        return await bus.InvokeAsync<QualifiedListingAchievementRecord>(
            new QualifiedListingAchievementRegistrationInfoMessage(
                listingId,
                campaignId,
                reason,
                sourceCapability,
                occurredAt,
                correlationId,
                itemizedProductsJson),
            cancellationToken);
    }
}
