using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Amiasea.Reseller.AchievementExchange.Data;

namespace Amiasea.Reseller.AchievementExchange.Api.HealthChecks;

/// <summary>
/// Reports whether the Achievement Exchange API's database is reachable and
/// its schema has been migrated. The /health endpoint reflects this so the
/// Aspire test fixture waits for a viable database before running tests.
/// </summary>
public sealed class AchievementExchangeDependencyHealthCheck(
    IServiceScopeFactory scopeFactory,
    ILogger<AchievementExchangeDependencyHealthCheck> logger) : IHealthCheck
{
    private const int MaxAttempts = 3;
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(1);

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        if (!await ProbeDatabaseAsync(cancellationToken))
        {
            return HealthCheckResult.Unhealthy("Database is not reachable or not migrated.");
        }

        return HealthCheckResult.Healthy("Database is reachable and migrated.");
    }

    private async Task<bool> ProbeDatabaseAsync(CancellationToken cancellationToken)
    {
        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var db = scope.ServiceProvider.GetRequiredService<AchievementExchangeDbContext>();
                if (!await db.Database.CanConnectAsync(cancellationToken))
                {
                    return false;
                }

                // Ensure schema migrations have completed.
                _ = await db.Achievements.CountAsync(cancellationToken);
                return true;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning(ex, "Database health probe attempt {Attempt} failed.", attempt);
            }

            if (attempt < MaxAttempts)
            {
                await Task.Delay(RetryDelay, cancellationToken);
            }
        }

        return false;
    }
}