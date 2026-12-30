using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Wolverine;

namespace Amiasea.Reseller.AchievementExchange.Data;

public static class AddAchievementExchangeDataExtensions
{
    public static WolverineOptions AddAchievementExchangeData(this WolverineOptions options)
    {
        options.Discovery.IncludeAssembly(typeof(AchievementExchangeDbContext).Assembly);

        options.Services.AddDbContext<AchievementExchangeDbContext>((sp, opts) =>
        {
            var config = sp.GetRequiredService<IConfiguration>();
            opts.UseSqlServer(config.GetConnectionString("reseller"));
        });

        return options;
    }
}
