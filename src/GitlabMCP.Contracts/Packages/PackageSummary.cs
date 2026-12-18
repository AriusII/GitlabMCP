namespace GitlabMCP.Contracts.Packages;

/// <summary>
///     Cross-format package projection (<c>GitLabPackage</c>) — the "what have we published" summary view
///     shared by <c>gitlab_list_packages</c>-shaped tools at both project and group scope. Every string here
///     (name, version, project path) is GitLab-authored — every tool returning it wraps via
///     <see cref="GitlabMCP.Contracts.GitLabContent" />.
/// </summary>
public sealed record PackageSummary(
    long Id,
    string? Name,
    string? Version,
    string? PackageType,
    string? Status,
    DateTimeOffset? CreatedAt,
    long? ProjectId,
    string? ProjectPath);