using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Amiasea.Reseller.AchievementExchange.Data;

public class AchievementExchangeDbContextFactory
    : IDesignTimeDbContextFactory<AchievementExchangeDbContext>
{
    public AchievementExchangeDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AchievementExchangeDbContext>()
            .UseSqlServer(options => {
                options.MigrationsAssembly(typeof(AchievementExchangeDbContextFactory).Assembly.GetName().Name);

                options.MigrationsHistoryTable("__EFMigrationsHistory", "Exchange");
            })
            .Options;

        return new AchievementExchangeDbContext(options);
    }
}
