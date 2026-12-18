namespace GitlabMCP.Contracts.Infra;

public sealed record ClusterAgentDeleteResult(long AgentId, bool Deleted);