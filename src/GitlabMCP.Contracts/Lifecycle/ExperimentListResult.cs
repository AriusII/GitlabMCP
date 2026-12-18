namespace GitlabMCP.Contracts.Lifecycle;

public sealed record ExperimentListResult(IReadOnlyList<ExperimentSummary> Experiments, bool Truncated);