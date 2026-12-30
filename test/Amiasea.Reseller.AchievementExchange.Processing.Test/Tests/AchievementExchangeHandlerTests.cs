using System.Diagnostics;
using System.Text.Json;
using Amiasea.Reseller.AchievementExchange.Contract.Message.Data;
using Amiasea.Reseller.AchievementExchange.Data.Entity;
using Amiasea.Reseller.AchievementExchange.Data.MessageHandler;
using Amiasea.Reseller.AchievementExchange.Processing.Test.Fixtures;
using Microsoft.EntityFrameworkCore;
using Moq;
using Wolverine;

namespace Amiasea.Reseller.AchievementExchange.Processing.Test.Tests;

[Collection(AchievementExchangeTestCollection.Name)]
public sealed class AchievementExchangeHandlerTests(AchievementExchangeTestFixture fixture)
{
    [Fact]
    public async Task RegistrationHandler_PersistsTptAchievement_CapturesTraceContext_AndPublishesNotification()
    {
        await fixture.ResetAsync();

        var published = new List<AchievementLoggedInfoMessage>();
        var bus = new Mock<IMessageBus>();
        bus.Setup(b => b.PublishAsync(
                It.IsAny<AchievementLoggedInfoMessage>(),
                It.IsAny<DeliveryOptions>()))
            .Returns((AchievementLoggedInfoMessage message, DeliveryOptions _) =>
            {
                published.Add(message);
                return new ValueTask();
            });

        var occurredAt = new DateTime(2026, 12, 29, 15, 30, 0, DateTimeKind.Utc);
        var itemsJson = """[{"partNumber":"KX-TDA100","condition":"Used"}]""";
        var request = new QualifiedListingAchievementRegistrationInfoMessage(
            ListingId: 101,
            CampaignId: 7,
            Reason: "Meets resale margin threshold.",
            SourceCapability: "SearchCampaign",
            OccurredAt: occurredAt,
            CorrelationId: "corr-101",
            ItemizedProductsJson: itemsJson);

        using var activitySource = new ActivitySource("Amiasea.Reseller.AchievementExchange.Test");
        using var listener = new ActivityListener
        {
            ShouldListenTo = source => source.Name == activitySource.Name,
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData
        };
        ActivitySource.AddActivityListener(listener);

        await using var db = fixture.CreateDbContext();
        var handler = new QualifiedListingAchievementRegistrationHandler(db, bus.Object);

        string expectedTraceId;
        string expectedSpanId;
        Contract.Record.QualifiedListingAchievementRecord result;
        using (var activity = activitySource.StartActivity("emit-achievement"))
        {
            Assert.NotNull(activity);
            expectedTraceId = activity.TraceId.ToString();
            expectedSpanId = activity.SpanId.ToString();

            result = await handler.HandleAsync(request, CancellationToken.None);
        }

        Assert.True(result.Id > 0);
        Assert.Equal("SearchCampaign", result.SourceCapability);
        Assert.Equal(101, result.ListingId);
        Assert.Equal(7, result.CampaignId);
        Assert.Equal("Meets resale margin threshold.", result.Reason);
        Assert.Equal("corr-101", result.CorrelationId);
        Assert.Equal(expectedTraceId, result.TraceId);
        Assert.Equal(expectedSpanId, result.SpanId);
        Assert.Equal(itemsJson, result.ItemizedProductsJson);

        var persisted = await db.Achievements
            .OfType<QualifiedListingAchievement>()
            .SingleAsync(x => x.Id == result.Id);
        Assert.Equal(101, persisted.ListingId);
        Assert.Equal(expectedTraceId, persisted.TraceId);

        var notification = Assert.Single(published);
        Assert.Equal(result.Id, notification.AchievementId);
        Assert.Equal(nameof(QualifiedListingAchievement), notification.AchievementType);
        Assert.Equal("SearchCampaign", notification.SourceCapability);
        Assert.Equal("corr-101", notification.CorrelationId);
        Assert.Equal(expectedTraceId, notification.TraceId);
        Assert.Equal(expectedSpanId, notification.SpanId);
    }

    [Fact]
    public async Task LedgerHandler_ReturnsQualifiedListingAchievements_OrderedDescending()
    {
        await fixture.ResetAsync();

        var older = new DateTime(2026, 12, 29, 10, 0, 0, DateTimeKind.Utc);
        var newer = new DateTime(2026, 12, 29, 11, 0, 0, DateTimeKind.Utc);

        await using (var seedDb = fixture.CreateDbContext())
        {
            seedDb.Achievements.AddRange(
                new QualifiedListingAchievement
                {
                    SourceCapability = "SearchCampaign",
                    OccurredAt = older,
                    CorrelationId = "corr-old",
                    ListingId = 1,
                    CampaignId = 10,
                    Reason = "Older listing"
                },
                new QualifiedListingAchievement
                {
                    SourceCapability = "SearchCampaign",
                    OccurredAt = newer,
                    CorrelationId = "corr-new",
                    ListingId = 2,
                    CampaignId = 10,
                    Reason = "Newer listing"
                });
            await seedDb.SaveChangesAsync();
        }

        await using var db = fixture.CreateDbContext();
        var handler = new AchievementLedgerHandler(db);

        var records = await handler.HandleAsync(new AchievementLedgerQuery(), CancellationToken.None);

        Assert.Equal(2, records.Count);
        Assert.Equal(2, records[0].ListingId);
        Assert.Equal(1, records[1].ListingId);
    }

    [Fact]
    public async Task EventHandler_ReturnsEventsWithPayload_DeterministicallyOrderedByTimestampAndId()
    {
        await fixture.ResetAsync();

        var sameTimestamp = new DateTime(2026, 12, 29, 12, 0, 0, DateTimeKind.Utc);
        int firstId;
        int secondId;

        await using (var seedDb = fixture.CreateDbContext())
        {
            var first = new QualifiedListingAchievement
            {
                SourceCapability = "SearchCampaign",
                OccurredAt = sameTimestamp,
                CorrelationId = "corr-1",
                ListingId = 11,
                CampaignId = 3,
                Reason = "First",
                ItemizedProductsJson = """[{"partNumber":"KX-DT343","condition":"Used"}]"""
            };
            var second = new QualifiedListingAchievement
            {
                SourceCapability = "SearchCampaign",
                OccurredAt = sameTimestamp,
                CorrelationId = "corr-2",
                ListingId = 12,
                CampaignId = 3,
                Reason = "Second"
            };
            seedDb.Achievements.AddRange(first, second);
            await seedDb.SaveChangesAsync();
            firstId = first.Id;
            secondId = second.Id;
        }

        await using var db = fixture.CreateDbContext();
        var handler = new AchievementEventHandler(db);

        var events = await handler.HandleAsync(new AchievementEventQuery(), CancellationToken.None);

        Assert.Equal(2, events.Count);
        Assert.Equal(secondId, events[0].Id);
        Assert.Equal(firstId, events[1].Id);
        Assert.Equal(nameof(QualifiedListingAchievement), events[1].AchievementType);
        Assert.NotNull(events[1].PayloadJson);

        using var payload = JsonDocument.Parse(events[1].PayloadJson!);
        Assert.Equal(11, payload.RootElement.GetProperty("ListingId").GetInt32());
        Assert.Equal(3, payload.RootElement.GetProperty("CampaignId").GetInt32());
        Assert.Equal("First", payload.RootElement.GetProperty("Reason").GetString());
    }
}
