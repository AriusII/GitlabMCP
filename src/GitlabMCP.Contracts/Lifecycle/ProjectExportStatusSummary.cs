namespace GitlabMCP.Contracts.Lifecycle;

public sealed record ProjectExportStatusSummary(
    long Id,
    string? Name,
    string? PathWithNamespace,
    DateTimeOffset? CreatedAt,
    string? ExportStatus,
    string? ApiUrl,
    string? WebUrl);