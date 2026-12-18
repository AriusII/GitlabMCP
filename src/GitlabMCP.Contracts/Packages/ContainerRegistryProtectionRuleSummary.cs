namespace GitlabMCP.Contracts.Packages;

/// <summary>
///     A project's container repository protection rule (<c>GitLabContainerRegistryProtectionRule</c>) — which
///     image repository path pattern only roles at or above the stated levels may push to or delete from.
/// </summary>
public sealed record ContainerRegistryProtectionRuleSummary(
    long Id,
    long? ProjectId,
    string? RepositoryPathPattern,
    string? MinimumAccessLevelForPush,
    string? MinimumAccessLevelForDelete);