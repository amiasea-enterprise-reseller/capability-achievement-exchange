using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;
using Amiasea.Reseller.AchievementExchange.Ui.Test.Fixtures;

namespace Amiasea.Reseller.AchievementExchange.Ui.Test;

[Collection(AchievementExchangeUiTestCollection.Name)]
public sealed class AchievementEventsPageTests : PageTest
{
    private readonly AchievementExchangeUiTestFixture _fixture;

    public AchievementEventsPageTests(AchievementExchangeUiTestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task EventsPage_RendersHeadingSummaryAndEmptyState()
    {
        await _fixture.ResetAsync();

        await Page.GotoAsync($"{_fixture.UiBaseUrl}/achievement-exchange");

        await Expect(
            Page.GetByRole(AriaRole.Heading, new() { Name = "Achievement Events" }))
            .ToBeVisibleAsync();

        await Expect(Page.GetByText("0 of 0 event(s)")).ToBeVisibleAsync();
        await Expect(Page.GetByText("No achievement events match the current filter.")).ToBeVisibleAsync();
    }

    [Fact]
    public async Task EventsPage_DisplaysDomainDetailsTraceMetadataAndPrettyPayload()
    {
        await _fixture.ResetAsync();

        await _fixture.SeedQualifiedListingAchievementAsync(
            sourceCapability: "SearchCampaign",
            campaignId: 7,
            listingId: 42,
            reason: "Estimated resale exceeds target margin.",
            correlationId: "ui-corr-42",
            traceId: "0123456789abcdef0123456789abcdef",
            spanId: "0123456789abcdef",
            itemizedProductsJson: """[{"partNumber":"KX-TDA100","condition":"Used"},{"partNumber":"KX-DT343","condition":"Used"}]""",
            occurredAt: new DateTime(2026, 12, 29, 15, 0, 0, DateTimeKind.Utc));

        await Page.GotoAsync($"{_fixture.UiBaseUrl}/achievement-exchange");

        await Expect(Page.GetByText("1 of 1 event(s)")).ToBeVisibleAsync();
        await Expect(Page.GetByText("Campaign #7")).ToBeVisibleAsync();
        await Expect(Page.GetByText("Listing #42")).ToBeVisibleAsync();
        await Expect(Page.GetByText("2 itemized product(s)")).ToBeVisibleAsync();
        await Expect(Page.GetByText("Estimated resale exceeds target margin.")).ToBeVisibleAsync();
        await Expect(Page.GetByText("ui-corr-42")).ToBeVisibleAsync();
        await Expect(Page.GetByText("0123456789abcdef0123456789abcdef")).ToBeVisibleAsync();

        await Page.GetByText("Event payload").ClickAsync();
        await Expect(Page.Locator("pre code")).ToContainTextAsync("\"ListingId\": 42");
    }

    [Fact]
    public async Task EventsPage_FiltersBySourceAndSearch_AndClears()
    {
        await _fixture.ResetAsync();

        await _fixture.SeedQualifiedListingAchievementAsync(
            sourceCapability: "SearchCampaign",
            campaignId: 1,
            listingId: 10,
            reason: "Alpha match",
            correlationId: "corr-alpha",
            occurredAt: new DateTime(2026, 12, 29, 10, 0, 0, DateTimeKind.Utc));

        await _fixture.SeedQualifiedListingAchievementAsync(
            sourceCapability: "ManualImport",
            campaignId: 2,
            listingId: 20,
            reason: "Beta match",
            correlationId: "corr-beta",
            occurredAt: new DateTime(2026, 12, 29, 11, 0, 0, DateTimeKind.Utc));

        await Page.GotoAsync($"{_fixture.UiBaseUrl}/achievement-exchange");
        await Expect(Page.GetByText("2 of 2 event(s)")).ToBeVisibleAsync();

        await Page.GetByLabel("Source capability").SelectOptionAsync("ManualImport");
        await Expect(Page.GetByText("1 of 2 event(s)")).ToBeVisibleAsync();
        await Expect(Page.GetByText("Beta match")).ToBeVisibleAsync();
        await Expect(Page.GetByText("Alpha match")).Not.ToBeVisibleAsync();

        await Page.GetByRole(AriaRole.Button, new() { Name = "Clear" }).ClickAsync();
        await Expect(Page.GetByText("2 of 2 event(s)")).ToBeVisibleAsync();

        await Page.GetByLabel("Search").FillAsync("corr-alpha");
        await Expect(Page.GetByText("1 of 2 event(s)")).ToBeVisibleAsync();
        await Expect(Page.GetByText("Alpha match")).ToBeVisibleAsync();
    }

    [Fact]
    public async Task SubNav_NavigatesBetweenEventsAndQualifiedListings()
    {
        await _fixture.ResetAsync();

        await _fixture.SeedQualifiedListingAchievementAsync(
            sourceCapability: "SearchCampaign",
            campaignId: 5,
            listingId: 55,
            reason: "Ledger row visible",
            correlationId: "corr-ledger",
            occurredAt: new DateTime(2026, 12, 29, 12, 0, 0, DateTimeKind.Utc));

        await Page.GotoAsync($"{_fixture.UiBaseUrl}/achievement-exchange");

        var nav = Page.GetByRole(AriaRole.Navigation, new() { Name = "Achievement exchange" });
        await Expect(nav).ToBeVisibleAsync();

        await nav.GetByRole(AriaRole.Link, new() { Name = "Qualified Listings" }).ClickAsync();
        await Expect(
            Page.GetByRole(AriaRole.Heading, new() { Name = "Qualified Listing Achievements" }))
            .ToBeVisibleAsync();
        await Expect(Page.GetByText("Ledger row visible")).ToBeVisibleAsync();
        await Expect(Page.GetByText("#55")).ToBeVisibleAsync();

        await nav.GetByRole(AriaRole.Link, new() { Name = "Events" }).ClickAsync();
        await Expect(
            Page.GetByRole(AriaRole.Heading, new() { Name = "Achievement Events" }))
            .ToBeVisibleAsync();
    }
}
