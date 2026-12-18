namespace GitlabMCP.Contracts.Projects;

public sealed record NamespaceSummary(
    long Id,
    string? Name,
    string? Path,
    string? Kind,
    string? FullPath,
    long? ParentId,
    string? WebUrl,
    int? ProjectsCount,
    string? Plan);