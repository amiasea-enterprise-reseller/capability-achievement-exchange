namespace Amiasea.Reseller.AchievementExchange.Contract.Record;

public sealed record QualifiedListingAchievementRecord(
    int Id,
    string SourceCapability,
    DateTime OccurredAt,
    string? CorrelationId,
    string? TraceId,
    string? SpanId,
    int ListingId,
    int CampaignId,
    string? Reason,
    string? ItemizedProductsJson);
