using Amiasea.Reseller.Common.Data.Entity;

namespace Amiasea.Reseller.AchievementExchange.Data.Entity;

/// <summary>
/// Produced by SearchCampaign when a listing is qualified. Traces back to the
/// source listing through the base Source* fields. ItemizedProductsJson carries
/// the estimated products as a JSON document; actualization happens later in
/// the Intake capability.
/// </summary>
public sealed class QualifiedListingAchievement : Achievement
{
    public int ListingId { get; set; }
    public int CampaignId { get; set; }
    public string? Reason { get; set; }
    public string? ItemizedProductsJson { get; set; }
}
