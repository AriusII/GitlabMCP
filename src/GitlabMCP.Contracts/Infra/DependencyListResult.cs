namespace GitlabMCP.Contracts.Infra;

public sealed record DependencyListResult(IReadOnlyList<DependencySummary> Dependencies, bool Truncated);