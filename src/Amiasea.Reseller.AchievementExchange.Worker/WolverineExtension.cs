using Wolverine;
using Amiasea.Reseller.AchievementExchange.Data;

namespace Amiasea.Reseller.AchievementExchange.Worker;

public sealed class WolverineExtension : IWolverineExtension
{
    public void Configure(WolverineOptions options)
    {
        options.AddAchievementExchangeData();

        options.CodeGeneration.AlwaysUseServiceLocationFor<AchievementExchangeDbContext>();
    }
}
