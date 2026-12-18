namespace GitlabMCP.Contracts.Infra;

public sealed record ClusterAgentTokenListResult(IReadOnlyList<ClusterAgentTokenSummary> Tokens, bool Truncated);