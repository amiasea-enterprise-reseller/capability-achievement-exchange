using Microsoft.Extensions.DependencyInjection;
using Wolverine;
using Amiasea.Reseller.AchievementExchange.Data;

namespace Amiasea.Reseller.AchievementExchange.Api.Extensions;

public sealed class AchievementExchangeWolverineExtension : IWolverineExtension
{
    public void Configure(WolverineOptions options)
    {
        options.AddAchievementExchangeOperations();

        options.CodeGeneration.AlwaysUseServiceLocationFor<AchievementExchangeDbContext>();

        options.Services.AddGraphQLServer("achievement-exchange")
            .AddOperationTypes();
    }
}
