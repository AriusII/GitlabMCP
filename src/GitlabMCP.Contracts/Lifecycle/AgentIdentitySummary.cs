namespace GitlabMCP.Contracts.Lifecycle;

public sealed record AgentIdentitySummary(
    long Id,
    string? AgentType,
    DateTimeOffset? RevokedAt,
    DateTimeOffset? CreatedAt);