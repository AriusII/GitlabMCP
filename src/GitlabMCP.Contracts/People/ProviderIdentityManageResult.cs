namespace GitlabMCP.Contracts.People;

/// <summary>
///     Covers both branches <c>gitlab_manage_group_provider_identity</c> can take: <see cref="Identity" /> is
///     populated for "update" (GitLab returns the re-pointed identity) and null for "delete" (no body).
/// </summary>
public sealed record ProviderIdentityManageResult(string Kind, string Action, ProviderIdentitySummary? Identity);