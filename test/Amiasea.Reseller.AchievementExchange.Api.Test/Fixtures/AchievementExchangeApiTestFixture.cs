using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Amiasea.Reseller.AchievementExchange.Data;
using Amiasea.Reseller.AchievementExchange.GQL.Client.GraphQL;
using Amiasea.Reseller.Common.Test;

namespace Amiasea.Reseller.AchievementExchange.Api.Test.Fixtures;

public sealed class AchievementExchangeApiTestFixture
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

        return output;
    }

    protected override string GetConnectionString(TestInfrastructureOutput output) =>
        output.ConnectionString;

    protected override void ConfigureDbContext(
        DbContextOptionsBuilder<AchievementExchangeDbContext> options,
        string connectionString) =>
        options.UseSqlServer(connectionString);

    protected override AchievementExchangeDbContext CreateDbContext(
        DbContextOptions<AchievementExchangeDbContext> options) => new(options);

    public Uri AchievementExchangeGraphQlEndpoint
    {
        get
        {
            var baseEndpoint = Output.ApiGraphQlEndpoint
                ?? throw new InvalidOperationException("The API GraphQL endpoint was not provided by the workflow output.");
            return new Uri(new Uri(baseEndpoint), "/graphql/achievement-exchange");
        }
    }

    public IAchievementExchangeClient CreateClient()
    {
        var services = new ServiceCollection();
        services.AddHttpClient("AchievementExchangeClient", http =>
            http.BaseAddress = AchievementExchangeGraphQlEndpoint);
        services.AddAchievementExchangeClient();

        var provider = services.BuildServiceProvider();
        return provider.GetRequiredService<IAchievementExchangeClient>();
    }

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
