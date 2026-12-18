namespace GitlabMCP.Contracts.Lifecycle;

public sealed record ProjectImportStatusSummary(
    long Id,
    string? Name,
    string? PathWithNamespace,
    DateTimeOffset? CreatedAt,
    string? ImportStatus,
    string? ImportType,
    string? ImportError,
    int FailedRelationsCount);