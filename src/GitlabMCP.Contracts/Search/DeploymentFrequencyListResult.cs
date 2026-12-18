namespace GitlabMCP.Contracts.Search;

public sealed record DeploymentFrequencyListResult(
    IReadOnlyList<DeploymentFrequencyPointSummary> Points,
    bool Truncated);