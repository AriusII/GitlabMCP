namespace GitlabMCP.Contracts.Lifecycle;

public sealed record BulkImportSummary(
    long Id,
    string? Status,
    string? SourceType,
    string? SourceUrl,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? UpdatedAt,
    bool? HasFailures);