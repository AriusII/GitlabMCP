namespace GitlabMCP.Contracts.Admin;

public sealed record BackgroundMigrationSummary(
    string? Id,
    string? JobClassName,
    string? TableName,
    string? ColumnName,
    string? Status,
    double? Progress,
    DateTimeOffset? CreatedAt,
    string? EstimatedTimeRemaining);