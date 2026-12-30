using System.Reflection;
using Amiasea.Blazor.Contract.Ui;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Amiasea.Reseller.AchievementExchange.Ui;

public sealed class AchievementExchangeUiModule : IUiModule
{
    public string DisplayName => "Achievement Exchange";
    public string BaseRoute => "/achievement-exchange";
    public string IconCss => "bi bi-diagram-3";
    public int Order => 2;
    public Assembly ComponentAssembly => typeof(AchievementExchangeUiModule).Assembly;

    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        var graphQlEndpoint = new Uri(
            configuration["AchievementExchange:GraphQlEndpoint"]
            ?? throw new InvalidOperationException("AchievementExchange:GraphQlEndpoint is not configured."));

        services
            .AddAchievementExchangeClient()
            .ConfigureHttpClient(client => client.BaseAddress = graphQlEndpoint);
    }
}
