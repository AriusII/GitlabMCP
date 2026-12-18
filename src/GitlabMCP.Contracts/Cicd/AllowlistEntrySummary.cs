namespace GitlabMCP.Contracts.Cicd;

/// <summary>
///     One entry on a project's CI/CD job token allowlist (domain "cicd") — either a project or a group,
///     unified into one shape by <c>gitlab_list_job_token_allowlist</c>'s <c>kind</c> switch.
///     <see cref="PathWithNamespace" /> is populated for a project entry and left null for a group entry.
/// </summary>
public sealed record AllowlistEntrySummary(
    long Id,
    string? Name,
    string? PathWithNamespace,
    string? WebUrl);