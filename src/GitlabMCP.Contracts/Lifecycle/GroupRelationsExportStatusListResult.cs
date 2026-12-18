namespace GitlabMCP.Contracts.Lifecycle;

public sealed record GroupRelationsExportStatusListResult(
    IReadOnlyList<GroupRelationsExportStatusSummary> Relations,
    bool Truncated);