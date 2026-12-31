using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Microsoft.EntityFrameworkCore;
using Amiasea.Reseller.AchievementExchange.Data;
using Amiasea.Reseller.Common.Test;

namespace Amiasea.Reseller.AchievementExchange.Worker.Test.Fixtures;

public sealed class AchievementExchangeWorkerTestFixture
    : DatabaseTestFixture<Projects.Amiasea_Aspire_Capability_Architect_AppHost, TestInfrastructureOutput, AchievementExchangeDbContext>
{
    private const string WorkflowResourceName = "reseller-workflow";

    protected override string CapabilityFilterPattern => "^capability-achievement-exchange$";

    protected override string[] GetAppHostArgs(Microsoft.Extensions.Configuration.IConfiguration configuration)
    {
        return [
            .. base.GetAppHostArgs(configuration),
            "Testing:StartMessagingAndHub=false",
            "--Parameters:start-reseller-workflow=false"
        ];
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

        return await AspireWorkflowTestFixture.StartAsync<TestInfrastructureOutput>(
            app,
            WorkflowResourceName,
            cancellationToken,
            arguments);
    }

    protected override string GetConnectionString(TestInfrastructureOutput output) =>
        output.ConnectionString;

    protected override void ConfigureDbContext(
        DbContextOptionsBuilder<AchievementExchangeDbContext> options,
        string connectionString)
    {
        options.UseSqlServer(connectionString);
    }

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

    protected override async Task StopAsync(
        DistributedApplication app,
        CancellationToken cancellationToken) =>
        await AspireWorkflowTestFixture.StopAsync(app, WorkflowResourceName, cancellationToken);
}
