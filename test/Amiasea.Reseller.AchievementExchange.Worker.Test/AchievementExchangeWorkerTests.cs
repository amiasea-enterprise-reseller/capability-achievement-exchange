using System.Reflection;
using Amiasea.Reseller.AchievementExchange.Contract.Message.Data;
using Amiasea.Reseller.AchievementExchange.Contract.Record;
using Amiasea.Reseller.AchievementExchange.Worker.Test.Fixtures;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Wolverine;
using Wolverine.Attributes;

namespace Amiasea.Reseller.AchievementExchange.Worker.Test;

[Collection(AchievementExchangeWorkerTestCollection.Name)]
public sealed class AchievementExchangeWorkerTests(AchievementExchangeWorkerTestFixture fixture)
{
    [Fact]
    public void WorkerAssembly_RegistersWolverineModuleAttribute()
    {
        var attribute = typeof(WolverineExtension).Assembly
            .GetCustomAttributes<WolverineModuleAttribute>()
            .SingleOrDefault(a => a.GetType() == typeof(WolverineModuleAttribute<WolverineExtension>));

        Assert.NotNull(attribute);
    }

    [Fact]
    public async Task WolverineExtension_RegistersDataHandlersAndDbContext_EndToEnd()
    {
        await fixture.ResetAsync();

        var builder = Host.CreateApplicationBuilder();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:reseller"] = fixture.Output.ConnectionString
        });
        builder.UseWolverine(opts =>
        {
            new WolverineExtension().Configure(opts);
        });

        using var host = builder.Build();
        await host.StartAsync();

        try
        {
            await using var scope = host.Services.CreateAsyncScope();
            var bus = scope.ServiceProvider.GetRequiredService<IMessageBus>();

            var created = await bus.InvokeAsync<QualifiedListingAchievementRecord>(
                new QualifiedListingAchievementRegistrationInfoMessage(
                    ListingId: 77,
                    CampaignId: 12,
                    Reason: "Worker host round-trip",
                    SourceCapability: "SearchCampaign",
                    OccurredAt: new DateTime(2026, 12, 29, 16, 0, 0, DateTimeKind.Utc),
                    CorrelationId: "worker-corr-77",
                    ItemizedProductsJson: null));

            Assert.True(created.Id > 0);

            var ledger = await bus.InvokeAsync<IReadOnlyList<QualifiedListingAchievementRecord>>(
                new AchievementLedgerQuery());
            var ledgerEntry = Assert.Single(ledger);
            Assert.Equal(created.Id, ledgerEntry.Id);
            Assert.Equal(77, ledgerEntry.ListingId);

            var events = await bus.InvokeAsync<IReadOnlyList<AchievementEventRecord>>(
                new AchievementEventQuery());
            var evt = Assert.Single(events);
            Assert.Equal(created.Id, evt.Id);
            Assert.Equal("worker-corr-77", evt.CorrelationId);
        }
        finally
        {
            await host.StopAsync();
        }
    }
}
