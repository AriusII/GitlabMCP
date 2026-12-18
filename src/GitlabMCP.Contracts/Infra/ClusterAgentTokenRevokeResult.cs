namespace GitlabMCP.Contracts.Infra;

public sealed record ClusterAgentTokenRevokeResult(long AgentId, long TokenId, bool Revoked);