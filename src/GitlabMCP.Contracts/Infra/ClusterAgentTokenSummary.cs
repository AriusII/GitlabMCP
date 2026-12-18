namespace GitlabMCP.Contracts.Infra;

/// <summary>
///     Token metadata only — never the secret. See <see cref="ClusterAgentTokenCreated" /> for the one call that
///     carries it.
/// </summary>
public sealed record ClusterAgentTokenSummary(
    long Id,
    string? Name,
    string? Description,
    long? AgentId,
    string? Status,
    DateTimeOffset? CreatedAt,
    long? CreatedByUserId,
    DateTimeOffset? LastUsedAt);