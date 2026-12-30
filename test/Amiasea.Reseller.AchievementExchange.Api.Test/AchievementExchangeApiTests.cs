using System.Text.Json;
using Amiasea.Reseller.AchievementExchange.Api.Test.Fixtures;
using Amiasea.Reseller.AchievementExchange.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace Amiasea.Reseller.AchievementExchange.Api.Test;

[Collection(AchievementExchangeApiTestCollection.Name)]
public sealed class AchievementExchangeApiTests(AchievementExchangeApiTestFixture fixture)
{
    [Fact]
    public async Task Queries_WhenEmpty_ReturnEmptyCollections()
    {
        await fixture.ResetAsync();
        var client = fixture.CreateClient();

        var ledgerResult = await client.GetAchievements.ExecuteAsync();
        Assert.True(ledgerResult.Errors is null or { Count: 0 });
        Assert.Empty(ledgerResult.Data!.Achievements);

        var eventsResult = await client.GetAchievementEvents.ExecuteAsync();
        Assert.True(eventsResult.Errors is null or { Count: 0 });
        Assert.Empty(eventsResult.Data!.AchievementEvents);
    }

    [Fact]
    public async Task RegisterQualifiedListingAchievement_PersistsAndAppearsInLedgerAndEventFeed()
    {
        await fixture.ResetAsync();
        var client = fixture.CreateClient();

        var occurredAt = new DateTimeOffset(2026, 12, 29, 14, 0, 0, TimeSpan.Zero);

        var mutationResult = await client.RegisterListingQualifiedAchievement.ExecuteAsync(
            listingId: 42,
            campaignId: 9,
            reason: "Strong resale spread.",
            sourceCapability: "SearchCampaign",
            occurredAt: occurredAt,
            correlationId: "api-corr-42");

        Assert.True(mutationResult.Errors is null or { Count: 0 });
        var created = mutationResult.Data!.RegisterQualifiedListingAchievement;
        Assert.True(created.Id > 0);
        Assert.Equal(42, created.ListingId);
        Assert.Equal(9, created.CampaignId);
        Assert.Equal("SearchCampaign", created.SourceCapability);
        Assert.Equal("api-corr-42", created.CorrelationId);

        await using (var db = fixture.CreateDbContext())
        {
            var persisted = await db.Achievements
                .OfType<QualifiedListingAchievement>()
                .SingleOrDefaultAsync(x => x.Id == created.Id);
            Assert.NotNull(persisted);
            Assert.Equal("Strong resale spread.", persisted.Reason);
        }

        var ledgerResult = await client.GetAchievements.ExecuteAsync();
        Assert.True(ledgerResult.Errors is null or { Count: 0 });
        var ledgerItem = Assert.Single(ledgerResult.Data!.Achievements);
        Assert.Equal(created.Id, ledgerItem.Id);
        Assert.Equal(42, ledgerItem.ListingId);
        Assert.Equal("Strong resale spread.", ledgerItem.Reason);

        var eventsResult = await client.GetAchievementEvents.ExecuteAsync();
        Assert.True(eventsResult.Errors is null or { Count: 0 });
        var evt = Assert.Single(eventsResult.Data!.AchievementEvents);
        Assert.Equal(created.Id, evt.Id);
        Assert.Equal("QualifiedListingAchievement", evt.AchievementType);
        Assert.Equal("SearchCampaign", evt.SourceCapability);
        Assert.Equal("api-corr-42", evt.CorrelationId);
        Assert.NotNull(evt.PayloadJson);

        using var payload = JsonDocument.Parse(evt.PayloadJson!);
        Assert.Equal(42, payload.RootElement.GetProperty("ListingId").GetInt32());
        Assert.Equal(9, payload.RootElement.GetProperty("CampaignId").GetInt32());
    }

    [Fact]
    public async Task GetAchievementEvents_ReturnsEventsOrderedDescending()
    {
        await fixture.ResetAsync();
        var client = fixture.CreateClient();

        await client.RegisterListingQualifiedAchievement.ExecuteAsync(
            listingId: 1,
            campaignId: 1,
            reason: "Earlier",
            sourceCapability: "SearchCampaign",
            occurredAt: new DateTimeOffset(2026, 12, 29, 9, 0, 0, TimeSpan.Zero),
            correlationId: "earlier");

        await client.RegisterListingQualifiedAchievement.ExecuteAsync(
            listingId: 2,
            campaignId: 1,
            reason: "Later",
            sourceCapability: "SearchCampaign",
            occurredAt: new DateTimeOffset(2026, 12, 29, 10, 0, 0, TimeSpan.Zero),
            correlationId: "later");

        var eventsResult = await client.GetAchievementEvents.ExecuteAsync();
        Assert.True(eventsResult.Errors is null or { Count: 0 });
        Assert.Equal(2, eventsResult.Data!.AchievementEvents.Count);
        Assert.Equal("later", eventsResult.Data.AchievementEvents[0].CorrelationId);
        Assert.Equal("earlier", eventsResult.Data.AchievementEvents[1].CorrelationId);
    }
}
