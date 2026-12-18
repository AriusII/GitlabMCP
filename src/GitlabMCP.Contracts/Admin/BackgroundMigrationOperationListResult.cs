namespace GitlabMCP.Contracts.Admin;

public sealed record BackgroundMigrationOperationListResult(
    IReadOnlyList<BackgroundMigrationOperationSummary> Operations,
    bool Truncated);