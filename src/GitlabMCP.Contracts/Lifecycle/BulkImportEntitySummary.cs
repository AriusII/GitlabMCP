namespace GitlabMCP.Contracts.Lifecycle;

public sealed record BulkImportEntitySummary(
    long Id,
    long? BulkImportId,
    string? EntityType,
    string? Status,
    string? SourceFullPath,
    string? DestinationFullPath,
    string? DestinationNamespace,
    string? DestinationSlug,
    int FailureCount,
    bool? HasFailures,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? UpdatedAt);