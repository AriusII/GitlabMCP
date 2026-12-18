namespace GitlabMCP.Contracts.Infra;

public sealed record ClusterAgentListResult(IReadOnlyList<ClusterAgentSummary> Agents, bool Truncated);