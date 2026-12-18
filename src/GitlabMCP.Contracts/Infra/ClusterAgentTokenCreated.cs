namespace GitlabMCP.Contracts.Infra;

/// <summary>
///     The one deliberate exception to "never project a secret-bearing field" (CLAUDE.md rule 5): this is the
///     single response that carries the freshly minted agent token, exactly once, per
///     <c>IClusterAgentsClient.CreateTokenAsync</c>'s own contract. Never reuse this shape for a list or get.
/// </summary>
public sealed record ClusterAgentTokenCreated(
    long Id,
    string? Name,
    string? Description,
    long? AgentId,
    string? Status,
    DateTimeOffset? CreatedAt,
    long? CreatedByUserId,
    DateTimeOffset? LastUsedAt,
    string Token);