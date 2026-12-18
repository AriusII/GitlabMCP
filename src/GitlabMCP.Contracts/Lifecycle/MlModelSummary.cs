namespace GitlabMCP.Contracts.Lifecycle;

public sealed record MlModelSummary(
    string? Name,
    string? Description,
    long? CreatedAtUnixMs,
    long? UpdatedAtUnixMs,
    IReadOnlyList<MlExperimentTag> Tags);