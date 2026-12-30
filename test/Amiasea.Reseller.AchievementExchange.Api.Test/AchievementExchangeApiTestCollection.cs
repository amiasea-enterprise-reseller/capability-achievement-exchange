using Amiasea.Reseller.AchievementExchange.Api.Test.Fixtures;

namespace Amiasea.Reseller.AchievementExchange.Api.Test;

[CollectionDefinition(Name)]
public sealed class AchievementExchangeApiTestCollection : ICollectionFixture<AchievementExchangeApiTestFixture>
{
    public const string Name = "AchievementExchangeApi";
}
