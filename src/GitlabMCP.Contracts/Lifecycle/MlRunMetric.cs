namespace GitlabMCP.Contracts.Lifecycle;

public sealed record MlRunMetric(string? Key, double? Value, long? TimestampUnixMs, long? Step);