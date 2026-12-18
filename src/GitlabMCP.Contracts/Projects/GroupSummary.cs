namespace GitlabMCP.Contracts.Projects;

public sealed record GroupSummary(
    long Id,
    string? Name,
    string? Path,
    string? Description,
    string? Visibility,
    string? WebUrl,
    string? FullPath,
    long? ParentId,
    DateTimeOffset? CreatedAt,
    bool? Archived);