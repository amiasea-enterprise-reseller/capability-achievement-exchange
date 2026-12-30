namespace Amiasea.Reseller.AchievementExchange.Contract.Record;

public sealed record AchievementEventRecord(
    int Id,
    string AchievementType,
    string SourceCapability,
    DateTime OccurredAt,
    string? CorrelationId,
    string? TraceId,
    string? SpanId,
    string? PayloadJson);
