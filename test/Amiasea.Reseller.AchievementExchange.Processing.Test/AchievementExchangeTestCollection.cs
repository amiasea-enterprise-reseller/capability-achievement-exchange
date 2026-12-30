using Amiasea.Reseller.AchievementExchange.Processing.Test.Fixtures;

namespace Amiasea.Reseller.AchievementExchange.Processing.Test;

[CollectionDefinition(Name)]
public sealed class AchievementExchangeTestCollection : ICollectionFixture<AchievementExchangeTestFixture>
{
    public const string Name = "AchievementExchangeProcessing";
}
