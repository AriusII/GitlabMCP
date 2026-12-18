namespace GitlabMCP.Contracts.Admin;

public sealed record InstanceFeatureSummary(
    string? Name,
    string? State,
    IReadOnlyList<FeatureGateSummary> Gates,
    string? DefinitionType,
    string? DefinitionGroup,
    string? DefinitionMilestone,
    bool? DefinitionDefaultEnabled);