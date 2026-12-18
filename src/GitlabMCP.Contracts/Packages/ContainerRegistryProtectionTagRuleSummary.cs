namespace GitlabMCP.Contracts.Packages;

/// <summary>
///     A project's container repository *tag* protection rule (<c>GitLabContainerRegistryProtectionTagRule</c>,
///     introduced GitLab 18.7) — which container image tag name patterns only roles at or above the stated
///     levels may push or delete. Distinct from <see cref="ContainerRegistryProtectionRuleSummary" />, which
///     protects repository *path* patterns rather than tag patterns within a repository.
/// </summary>
public sealed record ContainerRegistryProtectionTagRuleSummary(
    long Id,
    long? ProjectId,
    string? TagNamePattern,
    string? MinimumAccessLevelForPush,
    string? MinimumAccessLevelForDelete);