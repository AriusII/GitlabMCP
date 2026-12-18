namespace GitlabMCP.Contracts.Deploy;

public sealed record DeployKeyListResult(IReadOnlyList<DeployKeySummary> DeployKeys, bool Truncated);