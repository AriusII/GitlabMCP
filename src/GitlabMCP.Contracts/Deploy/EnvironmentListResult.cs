namespace GitlabMCP.Contracts.Deploy;

public sealed record EnvironmentListResult(IReadOnlyList<EnvironmentSummary> Environments, bool Truncated);