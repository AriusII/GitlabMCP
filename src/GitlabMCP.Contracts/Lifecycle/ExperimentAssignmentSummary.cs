namespace GitlabMCP.Contracts.Lifecycle;

public sealed record ExperimentAssignmentSummary(string? Experiment, string? Variant, string? ContextKey, bool? Cached);