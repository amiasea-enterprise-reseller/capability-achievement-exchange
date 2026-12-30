namespace Amiasea.Reseller.AchievementExchange.Contract.Message.Data;

/// <summary>
/// Emitted by the achievement exchange after an achievement is persisted.
/// Interested capabilities react to this message to trigger their
/// reconciliation jobs.
/// </summary>
public sealed record AchievementLoggedInfoMessage(
    int AchievementId,
    string AchievementType,
    string SourceCapability,
    DateTime OccurredAt,
    string? CorrelationId,
    string? TraceId,
    string? SpanId);
