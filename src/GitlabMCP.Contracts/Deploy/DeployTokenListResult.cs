namespace GitlabMCP.Contracts.Deploy;

public sealed record DeployTokenListResult(IReadOnlyList<DeployTokenSummary> DeployTokens, bool Truncated);