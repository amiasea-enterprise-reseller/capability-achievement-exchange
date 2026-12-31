using Microsoft.Extensions.DependencyInjection;
using Wolverine;
using Amiasea.Reseller.AchievementExchange.Data;
using Amiasea.Reseller.AchievementExchange.Api.HealthChecks;
using Amiasea.Reseller.Common.ServiceDefaults;

namespace Amiasea.Reseller.AchievementExchange.Api.Extensions;

public sealed class AchievementExchangeWolverineExtension : IWolverineExtension
{
    public void Configure(WolverineOptions options)
    {
        options.AddAchievementExchangeOperations();

        options.CodeGeneration.AlwaysUseServiceLocationFor<AchievementExchangeDbContext>();

        options.Services.AddHealthChecks()
            .AddCheck<AchievementExchangeDependencyHealthCheck>("achievement-exchange-dependencies");

        options.Services.AddGraphQLServer("achievement-exchange")
            .AddOperationTypes();
    }
}
