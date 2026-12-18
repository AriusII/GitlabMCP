namespace GitlabMCP.Contracts.Planning;

/// <summary>
///     A CI/CD resource group (deployment-concurrency mutex). <see cref="Key" /> is whatever name
///     the project's <c>.gitlab-ci.yml</c> gave the <c>resource_group</c> keyword — GitLab-authored text.
/// </summary>
public sealed record ResourceGroupSummary(
    long Id,
    string? Key,
    string? ProcessMode,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? UpdatedAt);