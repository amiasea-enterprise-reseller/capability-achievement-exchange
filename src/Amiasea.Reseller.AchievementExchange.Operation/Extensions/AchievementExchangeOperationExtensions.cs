using Wolverine;
using Amiasea.Reseller.AchievementExchange.Data;

namespace Microsoft.Extensions.DependencyInjection;

public static class AchievementExchangeOperationExtensions
{
    public static WolverineOptions AddAchievementExchangeOperations(this WolverineOptions options)
    {
        options.AddAchievementExchangeData();

        return options;
    }
}
