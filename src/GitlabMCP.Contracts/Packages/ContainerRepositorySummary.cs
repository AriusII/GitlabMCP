namespace GitlabMCP.Contracts.Packages;

/// <summary>
///     Container image repository projection (<c>GitLabRegistryRepository</c>). <see cref="Location" /> is the
///     registry pull address and <see cref="Path" /> the repository path — both GitLab-authored (they embed the
///     project/group path) — so every tool returning this wraps via <see cref="GitlabMCP.Contracts.GitLabContent" />.
/// </summary>
public sealed record ContainerRepositorySummary(
    long Id,
    string? Name,
    string? Path,
    long ProjectId,
    string? Location,
    DateTimeOffset CreatedAt,
    int? TagsCount,
    long? Size,
    string? Status);