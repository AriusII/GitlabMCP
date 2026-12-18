namespace GitlabMCP.Contracts.Admin;

/// <summary>
///     Identity of the CI job the calling job token belongs to. GitLab's own OpenAPI spec documents this
///     operation's response as the CI job entity rather than an agent list (see
///     <c>IPlatformIntegrationsClient.GetAllowedAgentsAsync</c>'s own remarks), so this projects only the
///     job's identifying fields rather than the full <c>GitLabJob</c> shape.
/// </summary>
public sealed record CiJobAllowedAgentsSummary(
    long Id,
    string? Name,
    string? Status,
    string? Stage,
    string? Ref,
    string? WebUrl);