namespace GitlabMCP.Contracts.Deploy;

public sealed record DeploymentMergeRequestListResult(
    IReadOnlyList<DeploymentMergeRequestSummary> MergeRequests,
    bool Truncated);