namespace GitlabMCP.Contracts.Lifecycle;

public sealed record MlRunSummary(
    string? RunId,
    string? RunName,
    string? ExperimentId,
    string? Status,
    string? LifecycleStage,
    string? ArtifactUri,
    long? StartTimeUnixMs,
    long? EndTimeUnixMs,
    IReadOnlyList<MlRunMetric> Metrics,
    IReadOnlyList<MlExperimentTag> Params,
    IReadOnlyList<MlExperimentTag> Tags);