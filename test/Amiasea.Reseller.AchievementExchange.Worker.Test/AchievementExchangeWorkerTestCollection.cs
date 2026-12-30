using Amiasea.Reseller.AchievementExchange.Worker.Test.Fixtures;

namespace Amiasea.Reseller.AchievementExchange.Worker.Test;

[CollectionDefinition(Name)]
public sealed class AchievementExchangeWorkerTestCollection : ICollectionFixture<AchievementExchangeWorkerTestFixture>
{
    public const string Name = "AchievementExchangeWorker";
}
