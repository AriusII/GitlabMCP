namespace GitlabMCP.Contracts.Lifecycle;

public sealed record AgentSessionListResult(IReadOnlyList<AgentSessionSummary> Sessions, bool Truncated);