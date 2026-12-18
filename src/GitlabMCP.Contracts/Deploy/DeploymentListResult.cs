namespace GitlabMCP.Contracts.Deploy;

public sealed record DeploymentListResult(IReadOnlyList<DeploymentSummary> Deployments, bool Truncated);