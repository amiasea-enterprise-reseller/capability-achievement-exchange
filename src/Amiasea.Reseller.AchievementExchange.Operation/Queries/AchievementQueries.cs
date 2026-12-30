using Amiasea.Reseller.AchievementExchange.Contract.Message.Data;
using Amiasea.Reseller.AchievementExchange.Contract.Record;
using HotChocolate.Types;
using Wolverine;

namespace Amiasea.Reseller.AchievementExchange.Operation.Queries;

[QueryType]
public static partial class AchievementQueries
{
    public static async Task<IReadOnlyList<QualifiedListingAchievementRecord>> GetAchievementsAsync(
        IMessageBus bus,
        CancellationToken cancellationToken)
    {
        return await bus.InvokeAsync<IReadOnlyList<QualifiedListingAchievementRecord>>(
            new AchievementLedgerQuery(),
            cancellationToken);
    }

    public static async Task<IReadOnlyList<AchievementEventRecord>> GetAchievementEventsAsync(
        IMessageBus bus,
        CancellationToken cancellationToken)
    {
        return await bus.InvokeAsync<IReadOnlyList<AchievementEventRecord>>(
            new AchievementEventQuery(),
            cancellationToken);
    }
}
