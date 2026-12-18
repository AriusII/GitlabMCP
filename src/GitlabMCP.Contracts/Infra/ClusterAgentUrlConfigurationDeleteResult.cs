namespace GitlabMCP.Contracts.Infra;

public sealed record ClusterAgentUrlConfigurationDeleteResult(long AgentId, long UrlConfigurationId, bool Deleted);