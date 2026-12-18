namespace GitlabMCP.Contracts.Lifecycle;

public sealed record MlExperimentListResult(IReadOnlyList<MlExperimentSummary> Experiments, bool Truncated);