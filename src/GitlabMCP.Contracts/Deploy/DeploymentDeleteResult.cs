namespace GitlabMCP.Contracts.Deploy;

public sealed record DeploymentDeleteResult(long DeploymentId, bool Deleted);