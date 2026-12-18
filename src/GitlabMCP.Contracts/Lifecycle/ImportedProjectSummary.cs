namespace GitlabMCP.Contracts.Lifecycle;

public sealed record ImportedProjectSummary(
    long Id,
    string? Name,
    string? FullPath,
    string? FullName,
    bool? Forked);