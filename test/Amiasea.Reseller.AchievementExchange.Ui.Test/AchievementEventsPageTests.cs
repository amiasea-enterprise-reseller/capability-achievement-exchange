using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;
using Amiasea.Reseller.AchievementExchange.Ui.Test.Fixtures;

namespace Amiasea.Reseller.AchievementExchange.Ui.Test;

[Collection(AchievementExchangeUiTestCollection.Name)]
public sealed class AchievementEventsPageTests : PageTest
{
    private const int AssertionTimeoutMs = 30_000;

    private readonly AchievementExchangeUiTestFixture _fixture;

    public AchievementEventsPageTests(AchievementExchangeUiTestFixture fixture)
    {
        _fixture = fixture;
    }

    public override async Task InitializeAsync()
    {
        await base.InitializeAsync();
        Page.SetDefaultTimeout(AssertionTimeoutMs);
    }

    private Task ExpectVisibleAsync(ILocator locator) =>
        Expect(locator).ToBeVisibleAsync(new() { Timeout = AssertionTimeoutMs });

    private Task ExpectNotVisibleAsync(ILocator locator) =>
        Expect(locator).Not.ToBeVisibleAsync(new() { Timeout = AssertionTimeoutMs });

    [Fact]
    public async Task EventsPage_RendersHeadingSummaryAndEmptyState()
    {
        await _fixture.ResetAsync();

        await Page.GotoAsync($"{_fixture.UiBaseUrl}/achievement-exchange");

        await ExpectVisibleAsync(
            Page.GetByRole(AriaRole.Heading, new() { Name = "Achievement Events" }));

        await ExpectVisibleAsync(Page.GetByText("0 of 0 event(s)", new() { Exact = true }));
        await ExpectVisibleAsync(Page.GetByText("No achievement events match the current filter.", new() { Exact = true }));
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

        await ExpectVisibleAsync(Page.GetByText("1 of 1 event(s)", new() { Exact = true }));
        await ExpectVisibleAsync(Page.GetByText("#7", new() { Exact = true }));
        await ExpectVisibleAsync(Page.GetByText("#42", new() { Exact = true }));
        await ExpectVisibleAsync(Page.GetByText("2 itemized product(s)"));
        await ExpectVisibleAsync(Page.GetByText("Estimated resale exceeds target margin.", new() { Exact = true }));
        await ExpectVisibleAsync(Page.GetByText("ui-corr-42", new() { Exact = true }));
        await ExpectVisibleAsync(Page.GetByText("0123456789abcdef0123456789abcdef", new() { Exact = true }));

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
        await ExpectVisibleAsync(Page.GetByText("2 of 2 event(s)", new() { Exact = true }));

        await Page.GetByLabel("Source capability").SelectOptionAsync("ManualImport");
        await ExpectVisibleAsync(Page.GetByText("1 of 2 event(s)", new() { Exact = true }));
        await ExpectVisibleAsync(Page.GetByText("Beta match", new() { Exact = true }));
        await ExpectNotVisibleAsync(Page.GetByText("Alpha match", new() { Exact = true }));

        await Page.GetByRole(AriaRole.Button, new() { Name = "Clear" }).ClickAsync();
        await ExpectVisibleAsync(Page.GetByText("2 of 2 event(s)", new() { Exact = true }));

        await Page.GetByLabel("Search").FillAsync("corr-alpha");
        await ExpectVisibleAsync(Page.GetByText("1 of 2 event(s)", new() { Exact = true }));
        await ExpectVisibleAsync(Page.GetByText("Alpha match", new() { Exact = true }));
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
        await ExpectVisibleAsync(nav);

        await nav.GetByRole(AriaRole.Link, new() { Name = "Qualified Listings" }).ClickAsync();
        await ExpectVisibleAsync(
            Page.GetByRole(AriaRole.Heading, new() { Name = "Qualified Listing Achievements" }));
        await ExpectVisibleAsync(Page.GetByText("Ledger row visible", new() { Exact = true }));
        await ExpectVisibleAsync(Page.GetByText("#55", new() { Exact = true }));

        await nav.GetByRole(AriaRole.Link, new() { Name = "Events" }).ClickAsync();
        await ExpectVisibleAsync(
            Page.GetByRole(AriaRole.Heading, new() { Name = "Achievement Events" }));
    }
}