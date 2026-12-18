namespace GitlabMCP.Contracts.Packages;

public sealed record ContainerRepositoryListResult(
    IReadOnlyList<ContainerRepositorySummary> Repositories,
    bool Truncated);