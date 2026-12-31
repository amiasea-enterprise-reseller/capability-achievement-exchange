using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.AchievementExchange.Data;
using Amiasea.Reseller.AchievementExchange.Data.Entity;
using Amiasea.Reseller.Common.Test;

namespace Amiasea.Reseller.AchievementExchange.Ui.Test.Fixtures;

public sealed class AchievementExchangeUiTestFixture
    : DatabaseTestFixture<Projects.Amiasea_Aspire_Capability_Architect_AppHost, TestInfrastructureOutput, AchievementExchangeDbContext>
{
    private const string WorkflowResourceName = "reseller-workflow";

    protected override string CapabilityFilterPattern => "^capability-achievement-exchange$";

    protected override string[] GetAppHostArgs(Microsoft.Extensions.Configuration.IConfiguration configuration)
    {
        return [.. base.GetAppHostArgs(configuration), "--Parameters:start-reseller-workflow=false"];
    }

    protected override async Task<TestInfrastructureOutput> StartWithOutputAsync(
        DistributedApplication app,
        CancellationToken cancellationToken)
    {
        var arguments = new InteractionInputCollection([
            new InteractionInput
            {
                Name = "isolation-level-read-uncommitted",
                InputType = InputType.Boolean,
                Value = "true"
            }
        ]);

        var output = await AspireWorkflowTestFixture.StartAsync<TestInfrastructureOutput>(
            app,
            WorkflowResourceName,
            cancellationToken,
            arguments);

        await app.ResourceNotifications.WaitForResourceHealthyAsync(
            "api",
            WaitBehavior.WaitOnResourceUnavailable,
            cancellationToken);

        await app.ResourceNotifications.WaitForResourceAsync(
            "ui",
            KnownResourceStates.Running,
            cancellationToken);

        return output;
    }

    public string UiBaseUrl => Output.UiUrl
        ?? throw new InvalidOperationException("The UI URL was not provided by the workflow output.");

    protected override string GetConnectionString(TestInfrastructureOutput output) =>
        output.ConnectionString;

    protected override void ConfigureDbContext(
        DbContextOptionsBuilder<AchievementExchangeDbContext> options,
        string connectionString) =>
        options.UseSqlServer(connectionString);

    protected override AchievementExchangeDbContext CreateDbContext(
        DbContextOptions<AchievementExchangeDbContext> options) => new(options);

    public async Task ResetAsync()
    {
        await using var db = CreateDbContext();
        await db.Database.ExecuteSqlRawAsync(
            """
            DELETE FROM Exchange.QualifiedListingAchievements;
            DELETE FROM Exchange.Achievements;
            """);
    }

    public async Task<int> SeedQualifiedListingAchievementAsync(
        string sourceCapability,
        int campaignId,
        int listingId,
        string? reason,
        string? correlationId = null,
        string? traceId = null,
        string? spanId = null,
        string? itemizedProductsJson = null,
        DateTime? occurredAt = null)
    {
        await using var db = CreateDbContext();
        var achievement = new QualifiedListingAchievement
        {
            SourceCapability = sourceCapability,
            CampaignId = campaignId,
            ListingId = listingId,
            Reason = reason,
            CorrelationId = correlationId,
            TraceId = traceId,
            SpanId = spanId,
            ItemizedProductsJson = itemizedProductsJson,
            OccurredAt = occurredAt ?? DateTime.UtcNow
        };
        db.Achievements.Add(achievement);
        await db.SaveChangesAsync();
        return achievement.Id;
    }

    protected override async Task StopAsync(
        DistributedApplication app,
        CancellationToken cancellationToken) =>
        await AspireWorkflowTestFixture.StopAsync(app, WorkflowResourceName, cancellationToken);
}
