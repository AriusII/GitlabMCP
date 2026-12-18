namespace GitlabMCP.Contracts.Admin;

public sealed record BackgroundMigrationOperationSummary(
    string? Id,
    int? Partition,
    string? JobClassName,
    string? TableName,
    string? ColumnName,
    string? Status,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? StartedAt,
    DateTimeOffset? FinishedAt,
    DateTimeOffset? OnHoldUntil);