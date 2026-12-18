namespace GitlabMCP.Contracts.Lifecycle;

public sealed record AgentSessionSummary(
    long Id,
    string? AgentType,
    long? AgentIdentityId,
    long? UserId,
    string? SyncType,
    string? Status,
    string? Goal,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? UpdatedAt);