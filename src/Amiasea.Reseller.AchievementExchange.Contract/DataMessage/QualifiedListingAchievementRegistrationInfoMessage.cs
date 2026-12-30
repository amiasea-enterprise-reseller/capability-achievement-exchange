namespace Amiasea.Reseller.AchievementExchange.Contract.Message.Data;

public sealed record QualifiedListingAchievementRegistrationInfoMessage(
    int ListingId,
    int CampaignId,
    string? Reason,
    string SourceCapability,
    DateTime OccurredAt,
    string? CorrelationId,
    string? ItemizedProductsJson);
