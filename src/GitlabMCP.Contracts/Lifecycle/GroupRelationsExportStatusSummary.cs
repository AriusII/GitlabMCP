namespace GitlabMCP.Contracts.Lifecycle;

public sealed record GroupRelationsExportStatusSummary(
    string? Relation,
    string? Status,
    string? Error,
    DateTimeOffset? UpdatedAt,
    bool? Batched,
    int? BatchesCount,
    int? TotalObjectsCount);