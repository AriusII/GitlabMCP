namespace GitlabMCP.Contracts.Admin;

public sealed record BackgroundMigrationListResult(
    IReadOnlyList<BackgroundMigrationSummary> Migrations,
    bool Truncated);