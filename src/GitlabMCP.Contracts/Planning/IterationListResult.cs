namespace GitlabMCP.Contracts.Planning;

public sealed record IterationListResult(IReadOnlyList<IterationSummary> Iterations, bool Truncated);