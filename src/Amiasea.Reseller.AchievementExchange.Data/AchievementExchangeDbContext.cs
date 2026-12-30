using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.Common.Data;
using Amiasea.Reseller.Common.Data.Entity;
using Amiasea.Reseller.AchievementExchange.Data.Configuration;
using Amiasea.Reseller.AchievementExchange.Data.Entity;

namespace Amiasea.Reseller.AchievementExchange.Data;

public class AchievementExchangeDbContext(DbContextOptions<AchievementExchangeDbContext> options)
    : DataDbContext(options)
{
    public DbSet<Achievement> Achievements => Set<Achievement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("Exchange");

        new AchievementConfiguration().Configure(modelBuilder);
    }
}
