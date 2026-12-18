namespace GitlabMCP.Contracts.Packages;

public sealed record ContainerRepositoryTagListResult(
    IReadOnlyList<ContainerRepositoryTagSummary> Tags,
    bool Truncated);