namespace GitlabMCP.Contracts.Deploy;

/// <summary>
///     One currently-live Pages deployment (a project can have several, e.g. per path prefix for
///     parallel deployments). <see cref="Url" /> is GitLab-served, so a record containing this wraps via
///     <see cref="GitLabContent" />.
/// </summary>
public sealed record PagesDeploymentSummary(
    DateTimeOffset? CreatedAt,
    string? Url,
    string? PathPrefix,
    string? RootDirectory);