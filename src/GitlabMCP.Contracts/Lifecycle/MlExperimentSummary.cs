namespace GitlabMCP.Contracts.Lifecycle;

public sealed record MlExperimentSummary(
    string? ExperimentId,
    string? Name,
    string? LifecycleStage,
    string? ArtifactLocation,
    IReadOnlyList<MlExperimentTag> Tags);