namespace GitlabMCP.Contracts.Lifecycle;

public sealed record ExperimentSummary(
    string? Key,
    IReadOnlyList<string> Context,
    string? DefinitionType,
    string? DefinitionGroup,
    bool? DefaultEnabled,
    string? Milestone,
    string? CurrentState);